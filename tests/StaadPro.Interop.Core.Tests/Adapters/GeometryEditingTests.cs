using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class GeometryEditingTests
    {

        [Test]
        public void TorqueTaskUsesTheOwnerThreadAndTheSynchronousEquilibriumCalculation()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups["_TORSION"] = (1, [11, 12]);
            native.SetNodeCoordinate(11, 0, 0, 0);
            native.SetNodeCoordinate(12, 2, 0, 0);
            native.Threads.Clear();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            int ownerThread = Environment.CurrentManagedThreadId;

            var task = geometry.DistributeTorqueAsync("_TORSION", 60, nThreads: 1);

            Assert.That(task.IsCompletedSuccessfully, Is.True);
            var forces = task.GetAwaiter().GetResult().ToDictionary(force => force.NodeId);
            Assert.That(forces[11].Fz, Is.EqualTo(30));
            Assert.That(forces[12].Fz, Is.EqualTo(-30));
            Assert.That(native.Threads, Is.Not.Empty.And.All.EqualTo(ownerThread));
        }

        [Test]
        public void TorqueTaskFaultsForInvalidInputWrongThreadAndStaleGeometry()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            var invalid = geometry.DistributeTorqueAsync("_TORSION", double.NaN, nThreads: 1);
            Assert.That(invalid.IsFaulted, Is.True);
            Assert.Throws<ArgumentOutOfRangeException>(() => invalid.GetAwaiter().GetResult());

            var wrongThread = System.Threading.Tasks.Task.Run(() => geometry.DistributeTorqueAsync("_TORSION", 60, nThreads: 1));
            Assert.Throws<InvalidOperationException>(() => wrongThread.GetAwaiter().GetResult());

            wrapper.RefreshComObjects();
            var stale = geometry.DistributeTorqueAsync("_TORSION", 60, nThreads: 1);
            Assert.That(stale.IsFaulted, Is.True);
            Assert.Throws<InvalidOperationException>(() => stale.GetAwaiter().GetResult());
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(96d)]
        [TestCase(-96d)]
        public void TorqueDistributionBalancesForcesAndRetainsTheSourceYAxisSign(double torque)
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups["_TORSION"] = (1, [11, 12, 13]);
            var positions = new Dictionary<int, (double X, double Z)>
            {
                [11] = (0, 0),
                [12] = (2, 0),
                [13] = (0, 5)
            };
            foreach (var point in positions)
                native.SetNodeCoordinate(point.Key, point.Value.X, 0, point.Value.Z);
            native.Calls.Clear();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var forces = wrapper.Geometry.DistributeTorque("torsion", torque, nThreads: 1);

            Assert.Multiple(() =>
            {
                Assert.That(forces.Select(force => force.NodeId), Is.EquivalentTo(positions.Keys));
                Assert.That(forces.Sum(force => force.Fx), Is.EqualTo(0).Within(1e-12));
                Assert.That(forces.Sum(force => force.Fz), Is.EqualTo(0).Within(1e-12));
                Assert.That(forces.Sum(force => positions[force.NodeId].Z * force.Fx - positions[force.NodeId].X * force.Fz),
                    Is.EqualTo(torque).Within(1e-12));
                Assert.That(native.Calls, Has.No.Member("SetNodeCoordinate"));
            });
        }

        [Test]
        public void TorqueDistributionRetainsTheLeverArmFarFromTheOrigin()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups["_TORSION"] = (1, [11, 12]);
            native.SetNodeCoordinate(11, 1e16, 0, 0);
            native.SetNodeCoordinate(12, 1e16 + 2, 0, 0);
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var values = wrapper.Geometry.DistributeTorque("_TORSION", 100, 1).ToDictionary(force => force.NodeId);

            Assert.That(values[11].Fz, Is.EqualTo(50d));
            Assert.That(values[12].Fz, Is.EqualTo(-50d));
        }

        [Test]
        public void TorqueDistributionRejectsIncompleteGroupsAndDegenerateNonzeroTorque()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups["_TORSION"] = (1, [11, 99]);
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.DistributeTorque("_TORSION", double.NaN, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.DistributeTorque("_TORSION", 1, 513));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => geometry.DistributeTorque("_TORSION", 1, 1));
            Assert.That(native.Calls.Any(call => call.StartsWith("GetNodeCoordinates:")), Is.False);

            native.Groups["_TORSION"] = (1, [11, 12]);
            native.SetNodeCoordinate(11, 1, 0, 1);
            native.SetNodeCoordinate(12, 1, 3, 1);
            Assert.Throws<InvalidOperationException>(() => geometry.DistributeTorque("_TORSION", 1, 1));
            Assert.That(geometry.DistributeTorque("_TORSION", 0, 1).Select(force => force.Fz), Is.EqualTo(new double[2]));
        }

        [Test]
        public void RootBoundBeamBatchPreservesInputOrderAndIntegerIncidence()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var start = new Node { Id = 12 };
            var end = new Node { Id = 11 };
            int enumerations = 0;
            IEnumerable<Beam> Beams()
            {
                enumerations++;
                yield return new Beam(105, start, end);
                yield return new Beam(103, end, start);
            }

            Assert.That(wrapper.Geometry.CreateMultipleBeamsExtended(wrapper.Root, Beams()), Is.SameAs(wrapper.Geometry));
            Assert.That(enumerations, Is.EqualTo(1));
            Assert.That(native.CreatedIds, Is.EqualTo(new[] { 105, 103 }));
            Assert.That(native.CreatedIncidences, Is.EqualTo(new[,] { { 12, 11 }, { 11, 12 } }));
            Assert.That(native.Calls.Count(call => call == "CreateMultipleBeams"), Is.EqualTo(1));
        }

        [Test]
        public void RootBoundBeamBatchRejectsForeignRootMissingEndpointsAndIncorrectReadBack()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            using var foreign = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative()));
            var beam = new Beam(102, new Node { Id = 11 }, new Node { Id = 12 });
            var beams = new[] { beam };
            var unexpected = beams.Select<Beam, Beam>(_ => throw new AssertionException("A foreign Root must be rejected before enumeration."));

            Assert.Throws<ArgumentException>(() => wrapper.Geometry.CreateMultipleBeamsExtended(foreign.Root, unexpected));
            Assert.That(wrapper.Geometry.CreateMultipleBeamsExtended(wrapper.Root, Array.Empty<Beam>()), Is.SameAs(wrapper.Geometry));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<ArgumentException>(() => wrapper.Geometry.CreateMultipleBeamsExtended(wrapper.Root, new[] { beam, beam }));
            var missing = new Beam(102, new Node { Id = 11 }, new Node { Id = 999 });
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateMultipleBeamsExtended(wrapper.Root, new[] { missing }));
            Assert.That(native.Calls, Has.No.Member("CreateMultipleBeams"));

            native.ReverseNewBeamIncidence = true;
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateMultipleBeamsExtended(wrapper.Root, beams));
            Assert.That(native.Calls.Count(call => call == "CreateMultipleBeams"), Is.EqualTo(1));
        }

        [Test]
        public void RootBoundBatchCapturesOnceInOrderAndVerifiesTheCreatedIds()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            int captures = 0;
            IEnumerable<Node> Nodes()
            {
                captures++;
                yield return new Node(107, 3, 2, 1);
                yield return new Node(103, 1, 2, 3);
            }

            Assert.That(wrapper.Geometry.CreateMultipleNodesExtended(wrapper.Root, Nodes()), Is.SameAs(wrapper.Geometry));
            Assert.That(captures, Is.EqualTo(1));
            Assert.That(native.CreatedIds, Is.EqualTo(new[] { 107, 103 }));
            Assert.That(native.CreatedCoordinates[0, 0], Is.EqualTo(3d));
            Assert.That(native.ModelNodeIds, Has.Member(107).And.Member(103));
        }

        [Test]
        public void RootBoundBatchRejectsForeignRootBeforeCaptureAndRequiresNativeReadBack()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            using var foreign = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative()));
            var empty = Array.Empty<Node>();
            var nodes = new[] { new Node(50, 0, 0, 0) };
            var unneeded = nodes.Select<Node, Node>(_ => throw new AssertionException("Foreign Root must be rejected before enumeration."));

            Assert.Throws<ArgumentException>(() => wrapper.Geometry.CreateMultipleNodesExtended(foreign.Root, unneeded));
            Assert.That(wrapper.Geometry.CreateMultipleNodesExtended(wrapper.Root, empty), Is.SameAs(wrapper.Geometry));
            Assert.That(native.Calls, Is.Empty);
            native.RejectGeneratedNodes = true;
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateMultipleNodesExtended(wrapper.Root, nodes));
            Assert.That(native.Calls.Count(call => call == "CreateMultipleNodes"), Is.EqualTo(1));
        }

        [Test]
        public void MergesByIdWithOneDispatchAndVerifiesTheResultingInventory()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var retained = new Node(12, 0, 0, 0);
            int enumerations = 0;
            IEnumerable<Node> Sequence()
            {
                enumerations++;
                yield return new Node(13, 0, 0, 0);
                yield return new Node(12, 1, 2, 3);
                yield return new Node(11, 0, 0, 0);
            }

            Assert.That(wrapper.Geometry.MergeNodesExtended(wrapper.Root, retained, Sequence()), Is.SameAs(wrapper.Geometry));
            Assert.Multiple(() =>
            {
                Assert.That(enumerations, Is.EqualTo(1));
                Assert.That(native.RetainedNodeId, Is.EqualTo(12));
                Assert.That(native.MergeNodeIds, Is.EqualTo(new[] { 13, 12, 11 }));
                Assert.That(native.ModelNodeIds, Is.EqualTo(new[] { 12, 14, 15 }));
                Assert.That(native.Calls.Count(call => call == "MergeNodes"), Is.EqualTo(1));
            });
        }

        [Test]
        public void RejectsUnqualifiedMergeInputsBeforeWritingAndChecksNativeAcknowledgement()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            using var other = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative()));
            var retained = new Node(11, 0, 0, 0);
            var merged = new Node(12, 0, 0, 0);

            Assert.That(wrapper.Geometry.MergeNodesExtended(wrapper.Root, retained, new[] { retained }), Is.SameAs(wrapper.Geometry));
            Assert.Throws<ArgumentException>(() => wrapper.Geometry.MergeNodesExtended(other.Root, retained, new[] { retained, merged }));
            Assert.Throws<ArgumentException>(() => wrapper.Geometry.MergeNodesExtended(wrapper.Root, retained, new[] { merged }));
            Assert.Throws<ArgumentException>(() => wrapper.Geometry.MergeNodesExtended(wrapper.Root, retained, new[] { retained, retained }));
            Assert.That(native.Calls, Is.Empty);

            var missing = new Node(99, 0, 0, 0);
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.MergeNodesExtended(wrapper.Root, retained, new[] { retained, missing }));
            Assert.That(native.Calls, Has.No.Member("MergeNodes"));

            native.MergeReply = 0;
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.MergeNodesExtended(wrapper.Root, retained, new[] { retained, merged }));
            native.MergeReply = 1;
            native.OmitMergeChanges = true;
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.MergeNodesExtended(wrapper.Root, retained, new[] { retained, merged }));
        }

        [Test]
        public void MovesOnlyAnExistingNodeAndChecksWrittenCoordinates()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.SetNodeCoordinate(11, 1, 2, double.NaN));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.SetNodeCoordinate(99, 1, 2, 3));
            Assert.That(native.Calls, Has.No.Member("SetNodeCoordinate"));

            Assert.That(wrapper.Geometry.SetNodeCoordinate(11, -2.25, 0, 3.75), Is.SameAs(wrapper.Geometry));
            var moved = wrapper.Geometry.GetNode(11);
            Assert.That(new[] { moved.X, moved.Y, moved.Z }, Is.EqualTo(new[] { -2.25, 0d, 3.75 }));
            native.RejectNodeMove = true;
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.SetNodeCoordinate(11, 1, 2, 3));
        }

        [Test]
        public void BothGroupCreatorsCheckNamesAndFullMembershipByFamily()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var nodes = Group("WorkingNodes", EntityType.Nodes, 11, 12);
            var beams = Group("_Beams", EntityType.Beams, 42);
            var plates = Group("_Plates", EntityType.Plates, 7, 8);
            Assert.That(wrapper.Geometry.CreateGroupFrom(nodes).CreateGroupFrom(new[] { beams, plates }), Is.SameAs(wrapper.Geometry));

            Assert.That(native.Groups["_WORKINGNODES"].Ids, Is.EquivalentTo(new[] { 11, 12 }));
            Assert.That(native.Groups["_BEAMS"].Type, Is.EqualTo(2));
            Assert.That(native.Groups["_PLATES"].Ids, Is.EquivalentTo(new[] { 7, 8 }));
            Assert.That(wrapper.Geometry.GetGroupNames(GroupType.Nodes), Is.EqualTo(new[] { "_WORKINGNODES" }));
        }

        [Test]
        public void RejectsNameCollisionsAndMissingIdsBeforeAnyGroupWrite()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups["_EXISTING"] = (2, new[] { 42 });
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var group = Group("_Nodes", EntityType.Nodes, 11);
            Assert.That(wrapper.Geometry.CreateGroupFrom(Array.Empty<EntityGroup>()), Is.SameAs(wrapper.Geometry));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<ArgumentException>(() => wrapper.Geometry.CreateGroupFrom(new[] { group, Group("NODES", EntityType.Beams, 42) }));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateGroupFrom(Group("existing", EntityType.Nodes, 11)));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateGroupFrom(new[] { group, Group("_Missing", EntityType.Plates, 42) }));
            Assert.That(native.Calls, Has.No.Member("CreateGroupEx"));
        }

        [Test]
        public void NativeRejectionAndInconsistentGroupReadBackAreReported()
        {
            var native = new GeometrySelectedEntityNative { CreateGroupStatus = -7001 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var group = Group("_Nodes", EntityType.Nodes, 11, 12);
            var rejected = Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateGroupFrom(group));
            Assert.That(rejected.Message, Does.Contain("-7001"));

            native.CreateGroupStatus = 0;
            native.CorruptGroupMembership = true;
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateGroupFrom(group));
            Assert.That(native.Groups.ContainsKey("_NODES"), Is.True);
        }

        [Test]
        public void NamesPreserveNativeOrderAndRejectUnwrittenEntries()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_SECOND", (6, new[] { 42 }));
            native.Groups.Add("_FIRST", (6, new[] { 43 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.GetGroupNames((GroupType)0));
            Assert.That(wrapper.Geometry.GetGroupNames(GroupType.Solids), Is.Empty);
            Assert.That(wrapper.Geometry.GetGroupNames(GroupType.Floor), Is.EqualTo(new[] { "_SECOND", "_FIRST" }));
            native.OmitGroupNames = true;
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.GetGroupNames(GroupType.Floor));
        }

        [Test]
        public void LastNumbersKeepNativeIdentityAndDocumentedSentinels()
        {
            var native = new GeometrySelectedEntityNative { LastNodeId = 97, LastBeamId = (long)202, LastPlateId = (short)14 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(wrapper.Geometry.GetLastNodeNo(), Is.EqualTo(97));
            Assert.That(wrapper.Geometry.GetLastBeamNo(), Is.EqualTo(202));
            Assert.That(wrapper.Geometry.GetLastPlateNo(), Is.EqualTo(14));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetLastNodeNo", "GetLastBeamNo", "GetLastPlateNo" }));

            native.LastNodeId = 0;
            native.LastPlateId = -1;
            Assert.That(wrapper.Geometry.GetLastNodeNo(), Is.Zero);
            Assert.That(wrapper.Geometry.GetLastPlateNo(), Is.EqualTo(-1));
        }

        [Test]
        public void LastNumberRejectsNonIntegerAndUndocumentedStatus()
        {
            var native = new GeometrySelectedEntityNative { LastNodeId = true, LastBeamId = -2, LastPlateId = (long)int.MaxValue + 1 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.GetLastNodeNo());
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.GetLastBeamNo());
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.GetLastPlateNo());
        }

        [Test]
        public void AllGroupNamesUseTheThreeAnalyticalFamiliesInOrder()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_BEAM", (2, new[] { 42 }));
            native.Groups.Add("_FLOOR", (6, new[] { 42 }));
            native.Groups.Add("_PLATE", (3, new[] { 7 }));
            native.Groups.Add("_NODES_B", (1, new[] { 11 }));
            native.Groups.Add("_NODES_A", (1, new[] { 12 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var names = wrapper.Geometry.GetAllGroupNames();
            native.Groups.Clear();
            Assert.That(names, Is.EqualTo(new[] { "_NODES_B", "_NODES_A", "_BEAM", "_PLATE" }));
        }

        [Test]
        public void AllGroupNamesRejectFailureInAnyIncludedFamily()
        {
            var native = new GeometrySelectedEntityNative { FailedGroupFamily = 3 };
            native.Groups.Add("_NODES", (1, new[] { 11 }));
            native.Groups.Add("_PLATE", (3, new[] { 7 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.GetAllGroupNames());
        }

        [Test]
        public void ReadsGroupSnapshotsInNativeAndRequestedOrder()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_A", (1, new[] { 13, 11 }));
            native.Groups.Add("_B", (1, new[] { 11, 12 }));
            native.Groups.Add("_EMPTY", (1, Array.Empty<int>()));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            var single = geometry.GetIdsOfEntitiesInGroup("_A");
            var combined = geometry.GetIdsOfEntitiesInGroups(new[] { "_B", "_EMPTY", "_A", "_B" }, 2);
            native.Groups.Clear();
            Assert.That(single, Is.EqualTo(new[] { 13, 11 }));
            Assert.That(combined, Is.EqualTo(new[] { 11, 12, 13, 11, 11, 12 }));
        }

        [Test]
        public void ValidatesGroupRequestsBeforeReadingAndRejectsMalformedOutputs()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_A", (1, new[] { 11, 12 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.Throws<ArgumentException>(() => geometry.GetIdsOfEntitiesInGroups(new[] { "_A", "" }, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetIdsOfEntitiesInGroups(new[] { "_A" }, 513));
            Assert.That(geometry.GetIdsOfEntitiesInGroups(Array.Empty<string>(), 1), Is.Empty);
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => geometry.GetIdsOfEntitiesInGroup("_MISSING"));
            native.GroupMemberStatus = -107;
            Assert.Throws<InvalidOperationException>(() => geometry.GetIdsOfEntitiesInGroup("_A"));
            native.GroupMemberStatus = null;
            native.Groups["_A"] = (1, new[] { 11, 11 });
            Assert.Throws<InvalidOperationException>(() => geometry.GetIdsOfEntitiesInGroup("_A"));
        }

        [Test]
        public void HydratesOnlyTypedMembersAndKeepsSuppliedReferences()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_GROUP", (1, new[] { 13, 11 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var node = new Node { Id = 13 };
            var supplied = new HashSet<Node> { node, new Node { Id = 12 } };
            var fromSupplied = geometry.GetEntitiesInGroup("_GROUP", supplied, 1);
            Assert.That(fromSupplied, Has.Count.EqualTo(1));
            Assert.That(fromSupplied, Has.Member(node));
            Assert.That(fromSupplied.Comparer, Is.SameAs(supplied.Comparer));
            Assert.That(fromSupplied.TryGetValue(node, out var resolved) && ReferenceEquals(resolved, node), Is.True);
            Assert.That(native.Calls, Has.No.Member("GetNodeCount"));

            var loaded = geometry.GetEntitiesInGroup<Node>("group", 1);
            Assert.That(loaded, Has.Count.EqualTo(2));
            Assert.That(loaded, Has.Some.Matches<Node>(item => item.Id == 13 && item.X == 13));
            Assert.That(native.Calls, Has.No.Member("GetNodeCoordinates:12"));
            Assert.Throws<InvalidOperationException>(() => geometry.GetEntitiesInGroup<Beam>("_GROUP", 1));
        }

        [Test]
        public void UnionsNamedGroupsAndHydratesRepeatedIdsOnlyOnce()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_FIRST", (1, new[] { 11, 12 }));
            native.Groups.Add("_SECOND", (1, new[] { 12, 13 }));
            native.Groups.Add("_PLATES", (3, new[] { 7 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Geometry.GetEntitiesInGroups<Node>(new[] { "_FIRST", "_PLATES" }, 1));
            Assert.That(native.Calls, Has.No.Member("GetGroupEntities"));
            var nodes = wrapper.Geometry.GetEntitiesInGroups<Node>(new[] { "first", "_SECOND", "_FIRST" }, 2);
            Assert.That(nodes.Select(node => node.Id), Is.EquivalentTo(new[] { 11, 12, 13 }));
            Assert.That(native.Calls.Count(call => call == "GetNodeCoordinates:12"), Is.EqualTo(1));
            Assert.That(native.Calls.Count(call => call == "GetGroupEntities"), Is.EqualTo(2));
        }

        [Test]
        public void FamilyGroupsShareHydratedNodesAndKeepTheirEmptyGroups()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_FIRST", (1, new[] { 11, 12 }));
            native.Groups.Add("_SECOND", (1, new[] { 12, 13 }));
            native.Groups.Add("_EMPTY", (1, Array.Empty<int>()));
            native.Groups.Add("_BEAMS", (2, new[] { 42 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var groups = wrapper.Geometry.GetEntityGroups<Node>(1).ToDictionary(g => g.GroupName);
            Assert.That(groups.Keys, Is.EquivalentTo(new[] { "_FIRST", "_SECOND", "_EMPTY" }));
            Assert.That(groups["_EMPTY"].Entities, Is.Empty);
            Assert.That(groups["_FIRST"].Entities.Single(node => node.Id == 12),
                Is.SameAs(groups["_SECOND"].Entities.Single(node => node.Id == 12)));
            Assert.That(groups["_FIRST"].EntityType, Is.EqualTo(EntityType.Nodes));
            Assert.That(native.Calls.Count(call => call == "GetNodeCoordinates:12"), Is.EqualTo(1));
        }

        [Test]
        public void SuppliedFamilyGroupsUseProvidedReferencesAndNativeMembershipOnly()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_HIT", (1, new[] { 12, 13 }));
            native.Groups.Add("_EMPTY", (1, new[] { 15 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var node = new Node { Id = 13 };
            var supply = new HashSet<Node>(ReferenceEqualityComparer.Instance) { node };

            var groups = wrapper.Geometry.GetEntityGroups(supply, 1).ToDictionary(g => g.GroupName);
            Assert.That(groups["_HIT"].Entities.Single(), Is.SameAs(node));
            Assert.That(groups["_HIT"].Entities.Comparer, Is.SameAs(supply.Comparer));
            Assert.That(groups["_EMPTY"].Entities, Is.Empty);
            Assert.That(native.Calls, Has.No.Member("GetNodeCount"));
            Assert.That(native.Calls, Has.No.Member("GetNodeCoordinates:13"));
        }

        [Test]
        public void SubstringGroupsUseOrdinalNameMatchingAndReturnOnlyIds()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_DECK_PRIMARY", (3, new[] { 7 }));
            native.Groups.Add("_deck_second", (3, new[] { 8 }));
            native.Groups.Add("_DECK_OTHER_FAMILY", (2, new[] { 42 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var group = wrapper.Geometry.GetEntityGroups<Plate>("DECK", 1).Single();
            Assert.That(group.GroupName, Is.EqualTo("_DECK_PRIMARY"));
            Assert.That(group.Entities, Is.EquivalentTo(new[] { 7 }));
            Assert.That(group.EntityType, Is.EqualTo(EntityType.Plates));
            Assert.That(native.Calls, Has.No.Member("GetPlateIncidence:7"));
            Assert.That(native.Calls.Count(call => call == "GetGroupEntities"), Is.EqualTo(1));
        }

        [Test]
        public void PrefixFiltersBeforeReadingMembershipAndIncludesEmptyGroups()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_FRAME_A", (1, new[] { 11, 12 }));
            native.Groups.Add("_FRAME_B", (1, new[] { 12 }));
            native.Groups.Add("_FRAME_EMPTY", (1, Array.Empty<int>()));
            native.Groups.Add("_frame_lower", (1, new[] { 13 }));
            native.Groups.Add("_BASE_FRAME", (1, new[] { 13 }));
            native.Groups.Add("_FRAME_BEAMS", (2, new[] { 42 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var groups = wrapper.Geometry.GetEntityGroupsStartingWith<Node>("_FRAME", 1).ToDictionary(group => group.GroupName);
            Assert.That(groups.Keys, Is.EquivalentTo(new[] { "_FRAME_A", "_FRAME_B", "_FRAME_EMPTY" }));
            Assert.That(groups["_FRAME_EMPTY"].Entities, Is.Empty);
            Assert.That(groups["_FRAME_A"].Entities.Single(node => node.Id == 12), Is.SameAs(groups["_FRAME_B"].Entities.Single()));
            Assert.That(native.Calls.Count(call => call == "GetGroupEntities"), Is.EqualTo(2));
            Assert.That(native.Calls, Has.No.Member("GetNodeCoordinates:13"));
            Assert.That(wrapper.Geometry.GetEntityGroupsStartingWith<Node>("", 1), Has.Count.EqualTo(5));
            Assert.Throws<ArgumentNullException>(() => wrapper.Geometry.GetEntityGroupsStartingWith<Node>(null, 1));
        }

        [Test]
        public void GroupTasksKeepReferenceAndHydrationSemanticsOnTheOwningThread()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_FIRST", (1, new[] { 11, 12 }));
            native.Groups.Add("_SECOND", (1, new[] { 12, 13 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var node = new Node { Id = 12 };
            var supplied = new HashSet<Node>(ReferenceEqualityComparer.Instance) { node };

            var suppliedTask = wrapper.Geometry.GetEntitiesInGroupAsync("_FIRST", supplied, 1);
            Assert.That(suppliedTask.IsCompletedSuccessfully, Is.True);
            Assert.That(suppliedTask.Result.Single(), Is.SameAs(node));
            Assert.That(suppliedTask.Result.Comparer, Is.SameAs(supplied.Comparer));
            Assert.That(native.Calls, Has.No.Member("GetNodeCount"));

            var first = wrapper.Geometry.GetEntitiesInGroupAsync<Node>("_FIRST", 1);
            Assert.That(first.IsCompletedSuccessfully, Is.True);
            Assert.That(first.Result.Select(item => item.Id), Is.EquivalentTo(new[] { 11, 12 }));
            native.Calls.Clear();
            var union = wrapper.Geometry.GetEntitiesInGroupsAsync<Node>(new[] { "_FIRST", "_SECOND", "_FIRST" }, 1);
            Assert.That(union.IsCompletedSuccessfully, Is.True);
            Assert.That(union.Result.Select(item => item.Id), Is.EquivalentTo(new[] { 11, 12, 13 }));
            Assert.That(native.Calls.Count(call => call == "GetNodeCoordinates:12"), Is.EqualTo(1));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void GroupTaskFaultsRetainNativeErrorsAndDoNotQueueWorkerCalls()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_FIRST", (1, new[] { 11 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var invalid = wrapper.Geometry.GetEntitiesInGroupsAsync<Node>(null, 1);
            Assert.That(invalid.IsFaulted, Is.True);
            Assert.Throws<ArgumentNullException>(() => invalid.GetAwaiter().GetResult());
            Assert.That(native.Calls, Is.Empty);

            var error = new System.Runtime.InteropServices.COMException("Disconnected", unchecked((int)0x80010108));
            native.OnCall = _ => throw error;
            var disconnected = wrapper.Geometry.GetEntitiesInGroupAsync<Node>("_FIRST", 1);
            Assert.That(disconnected.IsFaulted, Is.True);
            Assert.That(Assert.Throws<System.Runtime.InteropServices.COMException>(() => disconnected.GetAwaiter().GetResult()), Is.SameAs(error));
        }


        [Test]
        public void FamilyTasksPreserveResultShapesAndRunOnTheOwningThread()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_DECK_A", (3, new[] { 7, 8 }));
            native.Groups.Add("_BASE", (3, new[] { 8 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var suppliedPlate = new Plate { Id = 8 };
            var supplied = new HashSet<Plate>(ReferenceEqualityComparer.Instance) { suppliedPlate };

            var mapped = wrapper.Geometry.GetEntityGroupsAsync(supplied, 1);
            var ids = wrapper.Geometry.GetEntityGroupsAsync<Plate>("DECK", 1);
            Assert.That(mapped.IsCompletedSuccessfully && ids.IsCompletedSuccessfully, Is.True);
            Assert.That(mapped.Result, Has.Count.EqualTo(2));
            Assert.That(mapped.Result.All(g => ReferenceEquals(g.Entities.Single(), suppliedPlate)), Is.True);
            Assert.That(mapped.Result.All(g => ReferenceEquals(g.Entities.Comparer, supplied.Comparer)), Is.True);
            Assert.That(ids.Result.Single().Entities, Is.EquivalentTo(new[] { 7, 8 }));
            Assert.That(native.Calls, Has.No.Member("GetPlateIncidence:8"));

            var hydrated = wrapper.Geometry.GetEntityGroupsAsync<Plate>(1);
            Assert.That(hydrated.IsCompletedSuccessfully, Is.True);
            Assert.That(hydrated.Result, Has.Count.EqualTo(2));
            Assert.That(native.Calls.Count(call => call == "GetPlateIncidence:8"), Is.EqualTo(1));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void FamilyTasksFaultForInvalidArgumentsAndNativeStatus()
        {
            var native = new GeometrySelectedEntityNative { FailedGroupFamily = 3 };
            native.Groups.Add("_DECK", (3, new[] { 7 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var invalid = wrapper.Geometry.GetEntityGroupsAsync<Plate>(groupNameContaining: null, nThreads: 1);
            Assert.That(invalid.IsFaulted, Is.True);
            Assert.Throws<ArgumentNullException>(() => invalid.GetAwaiter().GetResult());
            Assert.That(native.Calls, Is.Empty);

            var failed = wrapper.Geometry.GetEntityGroupsAsync<Plate>(1);
            Assert.That(failed.IsFaulted, Is.True);
            Assert.Throws<InvalidOperationException>(() => failed.GetAwaiter().GetResult());
        }

        [Test]
        public void PlateGroupNodesUseFirstSeenCornerOrderAndLoadSharedNodesOnce()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_DECK", (3, new[] { 8, 7 }));
            native.PlateIncidence[8] = [13, 12, 14, 0];
            native.PlateIncidence[7] = [12, 11, 14, 12];
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var nodes = wrapper.Geometry.GetUniqueNodesFromPlateGroup("deck", 1);

            Assert.That(nodes.Select(node => node.Id), Is.EqualTo(new[] { 13, 12, 14, 11 }));
            Assert.That(native.Calls.Count(call => call == "GetNodeCoordinates:12"), Is.EqualTo(1));
            Assert.That(nodes.Single(node => node.Id == 11).X, Is.EqualTo(11));

            native.Calls.Clear();
            native.PlateIncidence[7] = [12, 11, 14];
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.GetUniqueNodesFromPlateGroup("_DECK", 1));
            Assert.That(native.Calls, Has.No.Member("GetNodeCoordinates:13"));
        }

        [Test]
        public void UngroupedReadsExcludeOnlyTheirOwnFamilyBeforeHydration()
        {
            var native = new GeometrySelectedEntityNative();
            native.Groups.Add("_BEAM_GROUP", (2, new[] { 42 }));
            native.Groups.Add("_BEAM_OVERLAP", (2, new[] { 42 }));
            native.Groups.Add("_FLOOR", (6, new[] { 43 }));
            native.Groups.Add("_PLATE_GROUP", (3, new[] { 8 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(wrapper.Geometry.GetBeamsWithNoGroupAssignment(1).Select(beam => beam.Id),
                Is.EquivalentTo(new[] { 43, 44 }));
            Assert.That(wrapper.Geometry.GetPlatesWithNoGroupAssignment(1).Select(plate => plate.Id),
                Is.EquivalentTo(new[] { 7, 9 }));
            Assert.That(native.Calls, Has.No.Member("GetMemberIncidence:42"));
            Assert.That(native.Calls, Has.No.Member("GetPlateIncidence:8"));
        }

        [Test]
        public void UngroupedReadsRejectMalformedMembershipBeforeHydration()
        {
            var native = new GeometrySelectedEntityNative { GroupMemberStatus = -107 };
            native.Groups.Add("_DECK", (3, new[] { 8 }));
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.GetBeamsWithNoGroupAssignment(0));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.GetPlatesWithNoGroupAssignment(1));
            Assert.That(native.Calls.Any(call => call.StartsWith("GetPlateIncidence:", StringComparison.Ordinal)), Is.False);
        }

        [Test]
        public void ClearsNodeAndMemberSelectionsAcrossNativeReturnShapes()
        {
            var native = new GeometrySelectedEntityNative { SelectedNodeIds = [11, 12] };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.That(geometry.ClearNodeSelection(), Is.SameAs(geometry));
            Assert.That(native.SelectedNodeIds, Is.Empty);
            Assert.That(native.SelectedBeamIds, Is.EqualTo(new[] { 42, 43 }));
            Assert.That(geometry.ClearMemberSelection(), Is.SameAs(geometry));
            Assert.That(native.SelectedBeamIds, Is.Empty);
            Assert.That(native.Calls, Is.EqualTo(new[] {
                "ClearNodeSelection", "GetNoOfSelectedNodes", "ClearMemberSelection", "GetNoOfSelectedBeams"
            }));
        }

        [Test]
        public void ClearsOnlyOnceWhenTheRemainingCountIsPositiveOrMalformed()
        {
            var native = new GeometrySelectedEntityNative { SelectedNodeIds = [11], LeaveSelectionUnchanged = true };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.ClearNodeSelection());
            Assert.That(native.Calls, Is.EqualTo(new[] { "ClearNodeSelection", "GetNoOfSelectedNodes" }));

            native.Calls.Clear();
            native.CountReplies.Enqueue(false);
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.ClearMemberSelection());
            Assert.That(native.Calls, Is.EqualTo(new[] { "ClearMemberSelection", "GetNoOfSelectedBeams" }));
        }

        [Test]
        public void ClearsEachAdditionalFamilyWithItsOwnNativeCount()
        {
            var native = new GeometrySelectedEntityNative
            {
                SelectedSolidsIds = [16], SelectedPhysicalMembersIds = [32], SelectedSurfacesIds = [7]
            };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.That(geometry.ClearPlateSelection().ClearSolidSelection()
                .ClearPhysicalMemberSelection().ClearSurfaceSelection(), Is.SameAs(geometry));
            Assert.That(native.SelectedPlateIds, Is.Empty);
            Assert.That(native.SelectedSolidsIds, Is.Empty);
            Assert.That(native.SelectedPhysicalMembersIds, Is.Empty);
            Assert.That(native.SelectedSurfacesIds, Is.Empty);
            Assert.That(native.SelectedBeamIds, Has.Length.EqualTo(2));
            Assert.That(native.Calls, Is.EqualTo(new[]
            {
                "ClearPlateSelection", "GetNoOfSelectedPlates", "ClearSolidSelection", "GetNoOfSelectedSolids",
                "ClearPhysicalMemberSelection", "GetNoOfSelectedPhysicalMembers", "ClearSurfaceSelection", "GetNoOfSelectedSurfaces"
            }));
        }

        [Test]
        public void AdditionalClearRoutesReportNativeFailureAndMalformedVerificationCounts()
        {
            var native = new GeometrySelectedEntityNative { SelectedSurfacesIds = [7], LeaveSelectionUnchanged = true };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.Throws<InvalidOperationException>(() => geometry.ClearSurfaceSelection());
            Assert.That(native.Calls, Is.EqualTo(new[] { "ClearSurfaceSelection", "GetNoOfSelectedSurfaces" }));

            native.CountReplies.Enqueue(0.5);
            Assert.Throws<InvalidOperationException>(() => geometry.ClearPhysicalMemberSelection());
            Assert.That(native.Calls.Count(call => call == "ClearPhysicalMemberSelection"), Is.EqualTo(1));

            var failure = new System.Runtime.InteropServices.COMException("Native selection failure");
            native.OnCall = call =>
            {
                if (call == "ClearPlateSelection")
                    throw failure;
            };
            var error = Assert.Throws<InvalidOperationException>(() => geometry.ClearPlateSelection());
            Assert.That(error.InnerException, Is.SameAs(failure));
            Assert.That(native.Calls, Has.No.Member("GetNoOfSelectedPlates"));
        }

        [TestCase(0, "GetNoOfSelectedNodes")]
        [TestCase(4, "GetNoOfSelectedSurfaces")]
        [TestCase(5, "GetNoOfSelectedPhysicalMembers")]
        public void SelectionObservationStopsAtTheFirstPositiveCount(int preceding, string last)
        {
            var native = new GeometrySelectedEntityNative();
            for (int i = 0; i < preceding; i++)
                native.CountReplies.Enqueue(0);
            native.CountReplies.Enqueue(2);
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(wrapper.Geometry.AnyItemsSelected(), Is.True);
            Assert.That(native.Calls.Count, Is.EqualTo(preceding + 1));
            Assert.That(native.Calls.Last(), Is.EqualTo(last));
        }

        [Test]
        public void SelectionObservationRejectsMalformedCounts()
        {
            var native = new GeometrySelectedEntityNative();
            for (int i = 0; i < 6; i++)
                native.CountReplies.Enqueue(0);
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(wrapper.Geometry.AnyItemsSelected(), Is.False);
            native.CountReplies.Enqueue(-1);
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.AnyItemsSelected());
        }

        [Test]
        public void BatchSelectionValidatesInputAndReadBackWithoutClearingSelection()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.That(geometry.SelectMultipleNodes(Array.Empty<int>()), Is.True);
            Assert.Throws<ArgumentNullException>(() => geometry.SelectMultipleBeams((IEnumerable<int>)null));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.SelectMultiplePlates(new[] { 0 }));
            Assert.That(native.Calls, Is.Empty);

            Assert.That(geometry.SelectMultipleNodes(new[] { 15, 15, 14 }), Is.True);
            Assert.That(native.LastSelectionPacket, Is.EqualTo(new[] { 15, 14 }));
            Assert.That(geometry.SelectMultipleBeams(new[] { 44 }), Is.True);
            Assert.That(geometry.SelectMultiplePlates(new[] { 9 }), Is.True);
            Assert.That(native.Calls.Any(call => call.StartsWith("Clear", StringComparison.Ordinal)), Is.False);

            native.SelectionReply = 0;
            Assert.That(geometry.SelectMultiplePlates(new[] { 8 }), Is.False);
            Assert.That(native.Calls.Last(), Is.EqualTo("SelectMultiplePlates"));
            native.SelectionReply = "true";
            Assert.Throws<InvalidOperationException>(() => geometry.SelectMultipleNodes(new[] { 11 }));
            native.SelectionReply = -1;
            native.ApplySelection = false;
            Assert.Throws<InvalidOperationException>(() => geometry.SelectMultipleNodes(new[] { 99 }));
        }


        [Test]
        public void SelectsSolidsAndPhysicalMembersUsingFamilySpecificReadBack()
        {
            var native = new GeometrySelectedEntityNative { SelectedPhysicalMembersIds = [25] };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.That(geometry.SelectMultipleSolids(Array.Empty<int>()), Is.EqualTo(1));
            Assert.That(geometry.SelectMultiplePhysicalMembers(Array.Empty<int>()), Is.SameAs(geometry));
            Assert.That(native.Calls, Is.Empty);

            Assert.That(geometry.SelectMultipleSolids(new[] { 17, 17, 18 }), Is.EqualTo(1));
            Assert.That(geometry.SelectMultiplePhysicalMembers(new[] { 19, 19 }), Is.SameAs(geometry));
            Assert.That(native.SelectedSolidsIds, Is.EqualTo(new[] { 17, 18 }));
            Assert.That(native.SelectedPhysicalMembersIds, Is.EqualTo(new[] { 25, 19 }));
            Assert.That(native.Calls, Has.Member("GetSelectedSolids").And.Member("GetSelectedPhysicalMembers"));
        }

        [Test]
        public void ChecksSolidStatusAndRequiresPhysicalSelectionReadBack()
        {
            var native = new GeometrySelectedEntityNative { SolidSelectionStatus = 0, LeaveSelectionUnchanged = true };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.That(geometry.SelectMultipleSolids(new[] { 17 }), Is.Zero);
            Assert.That(native.Calls, Is.EqualTo(new[] { "SelectMultipleSolids" }));
            native.SolidSelectionStatus = true;
            Assert.Throws<InvalidOperationException>(() => geometry.SelectMultipleSolids(new[] { 17 }));
            native.SolidSelectionStatus = 1;
            Assert.Throws<InvalidOperationException>(() => geometry.SelectMultipleSolids(new[] { 17 }));
            Assert.Throws<InvalidOperationException>(() => geometry.SelectMultiplePhysicalMembers(new[] { 19 }));
        }

        [Test]
        public void SelectsTypedNodesAndBeamsAfterValidatingTheEntireSequence()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var error = Assert.Throws<ArgumentException>(() => geometry.SelectMultipleNodes(new[] { new Node { Id = 14 }, null }));
            Assert.That(error.ParamName, Is.EqualTo("nodes"));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.SelectMultipleBeams(new[] { new Beam() }));
            Assert.That(native.Calls, Is.Empty);
            Assert.That(geometry.SelectMultipleNodes(new[] { new Node { Id = 14 }, new Node { Id = 14 } }), Is.True);
            Assert.That(geometry.SelectMultipleBeams(new[] { new Beam { Id = 44 } }), Is.True);
            Assert.That(native.SelectedNodeIds, Is.EqualTo(new[] { 14 }));
            Assert.That(native.SelectedBeamIds, Does.Contain(44));
        }

        [Test]
        public void SelectsTypedPlatesThroughTheCheckedIdCommand()
        {
            var native = new GeometrySelectedEntityNative { SelectedPlateIds = [9] };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.That(geometry.SelectMultiplePlates(Array.Empty<Plate>()), Is.True);
            Assert.That(Assert.Throws<ArgumentException>(() => geometry.SelectMultiplePlates(new Plate[] { null })).ParamName, Is.EqualTo("plates"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => geometry.SelectMultiplePlates(new[] { new Plate() })).ParamName, Is.EqualTo("plates"));
            Assert.That(native.Calls, Is.Empty);
            var plate = new Plate { Id = 17 };
            Assert.That(geometry.SelectMultiplePlates(new[] { plate, plate }), Is.True);
            Assert.That(native.SelectedPlateIds, Is.EqualTo(new[] { 9, 17 }));
            Assert.That(native.Calls, Has.Member("GetSelectedPlates"));
        }

        [Test]
        public void TypedPhysicalSelectionCapturesIdsAndReportsThePublicParameter()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.That(Assert.Throws<ArgumentNullException>(() => geometry.SelectMultiplePhysicalMembers((Member[])null)).ParamName,
                Is.EqualTo("members"));
            Assert.That(Assert.Throws<ArgumentException>(() => geometry.SelectMultiplePhysicalMembers(new Member[] { null })).ParamName,
                Is.EqualTo("members"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                geometry.SelectMultiplePhysicalMembers(new[] { new Member(0, null, null) })).ParamName, Is.EqualTo("members"));
            Assert.That(native.Calls, Is.Empty);
            Assert.That(geometry.SelectMultiplePhysicalMembers(new[] { new Member(39, null, null), new Member(39, null, null) }), Is.SameAs(geometry));
            Assert.That(native.SelectedPhysicalMembersIds.Count(id => id == 39), Is.EqualTo(1));
        }

        [TestCase("Beams", "Beam", 43, 42, 44)]
        [TestCase("Plates", "Plate", 8, 7, 9)]
        [TestCase("Solids", "Solid", 91, 96, 94)]
        [TestCase("Nodes", "Node", 13, 11, 19)]
        public void DeletesOnlyItsFamilyInInventoryOrderAndChecksTheRemainingCount(string family, string entity, int a, int b, int c)
        {
            var native = new GeometrySelectedEntityNative { ModelSolidIds = [91, 96, 94], ModelNodeIds = [13, 11, 19] };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.That(Delete(1), Is.SameAs(geometry));
            Assert.That(native.Calls.Where(call => call.StartsWith("Delete", StringComparison.Ordinal)),
                Is.EqualTo(new[] { $"Delete{entity}:{a}", $"Delete{entity}:{b}", $"Delete{entity}:{c}" }));
            Assert.That(native.Calls.Last(), Does.EndWith("Count"));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));

            native.Calls.Clear();
            Assert.That(Delete(512), Is.SameAs(geometry));
            Assert.That(native.Calls, Has.Count.EqualTo(1));

            IOSGeometry Delete(int threads) => family switch
            {
                "Beams" => geometry.DeleteAllBeams(threads),
                "Plates" => geometry.DeleteAllPlates(threads),
                "Nodes" => geometry.DeleteAllNodes(threads),
                _ => geometry.DeleteAllSolids(threads)
            };
        }

        [Test]
        public void RejectsInvalidDeletionInputsAndIncompleteNativeDeletion()
        {
            var native = new GeometrySelectedEntityNative { SkipDeleteId = 7 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.DeleteAllPlates(0));
            Assert.That(native.Calls, Is.Empty);

            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.DeleteAllPlates(1));
            Assert.That(native.ModelPlateIds, Is.EqualTo(new[] { 7 }));

            native.Calls.Clear();
            native.ModelSolidIds = new[] { 0 };
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.DeleteAllSolids(1));
            Assert.That(native.Calls.Any(call => call.StartsWith("Delete", StringComparison.Ordinal)), Is.False);
        }

        [Test]
        public void NodeDeletionReportsAnIncompleteNativeDeleteWithoutRefreshingOrRetrying()
        {
            var native = new GeometrySelectedEntityNative { ModelNodeIds = [1, 2], SkipDeleteId = 2 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.DeleteAllNodes(513));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => geometry.DeleteAllNodes(1));
            Assert.That(native.ModelNodeIds, Is.EqualTo(new[] { 2 }));
            Assert.That(native.Calls.Where(call => call.StartsWith("Delete", StringComparison.Ordinal)),
                Is.EqualTo(new[] { "DeleteNode:1", "DeleteNode:2" }));
        }

        [Test]
        public void DeletionStopsWhenNativeDispatchThrows()
        {
            var error = new System.Runtime.InteropServices.COMException("Disconnected");
            var native = new GeometrySelectedEntityNative
            {
                OnCall = call => { if (call == "DeleteBeam:42") throw error; }
            };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.That(Assert.Throws<System.Runtime.InteropServices.COMException>(() => wrapper.Geometry.DeleteAllBeams(1)), Is.SameAs(error));
            Assert.That(native.Calls, Has.No.Member("DeleteBeam:44"));
            Assert.That(native.ModelBeamIds, Is.EqualTo(new[] { 42, 44 }));
        }


        [Test]
        public void ExistingGeometryDeletesElementsBeforeNodesAndVerifiesEveryFamily()
        {
            var native = new GeometrySelectedEntityNative
            {
                ModelNodeIds = [11], ModelBeamIds = [42], ModelPlateIds = [7], ModelSolidIds = [91]
            };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => geometry.DeleteExistingGeometry(0)).ParamName, Is.EqualTo("nThreads"));
            Assert.That(native.Calls, Is.Empty);

            Assert.That(geometry.DeleteExistingGeometry(), Is.SameAs(geometry));
            Assert.That(native.Calls.Where(call => call.StartsWith("Delete", StringComparison.Ordinal)),
                Is.EqualTo(new[] { "DeleteSolid:91", "DeletePlate:7", "DeleteBeam:42", "DeleteNode:11" }));
            Assert.That(native.Calls.TakeLast(4), Is.EqualTo(new[] { "GetSolidCount", "GetPlateCount", "GetMemberCount", "GetNodeCount" }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void ExistingGeometryStopsBeforeDeletingNodesIfAnElementCannotBeRemoved()
        {
            var native = new GeometrySelectedEntityNative { ModelSolidIds = [91], ModelPlateIds = [7], SkipDeleteId = 7 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.DeleteExistingGeometry());
            Assert.That(native.ModelSolidIds, Is.Empty);
            Assert.That(native.ModelPlateIds, Is.EqualTo(new[] { 7 }));
            Assert.That(native.Calls.Where(call => call.StartsWith("Delete", StringComparison.Ordinal)),
                Is.EqualTo(new[] { "DeleteSolid:91", "DeletePlate:7" }));
        }

        private static EntityGroup Group(string name, EntityType type, params int[] ids)
        {
            var group = new EntityGroup { GroupName = name, EntityType = type };
            group.Entities.UnionWith(ids);
            return group;
        }
    }
}
