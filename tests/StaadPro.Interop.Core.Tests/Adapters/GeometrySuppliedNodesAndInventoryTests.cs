using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class GeometrySuppliedNodesAndInventoryTests
    {
        [Test]
        public void ModelWideSetsDispatchOnlyToTheRequestedFamily()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.That(geometry.GetAllEntitiesIds<Node>(), Is.EquivalentTo(native.ModelNodeIds));
            Assert.That(geometry.GetAllEntitiesIds<Beam>(), Is.EquivalentTo(native.ModelBeamIds));
            Assert.That(geometry.GetAllEntitiesIds<Plate>(), Is.EquivalentTo(native.ModelPlateIds));
            Assert.Throws<NotSupportedException>(() => geometry.GetAllEntitiesIds<Member>());
            Assert.That(native.Calls, Is.EqualTo(new[]
            {
                "GetNodeCount", "GetNodeList", "GetNodeCount",
                "GetMemberCount", "GetBeamList", "GetMemberCount",
                "GetPlateCount", "GetPlateList", "GetPlateCount"
            }));
        }

        [TestCase(true, "GetMemberCount", "GetBeamList")]
        [TestCase(false, "GetNodeCount", "GetNodeList")]
        public void ArrayTasksPreserveNativeOrderAndCopyAReplacementArray(bool beams, string count, string list)
        {
            var payload = Array.CreateInstance(typeof(int), [3], [-2]);
            payload.SetValue(29, -2);
            payload.SetValue(3, -1);
            payload.SetValue(17, 0);
            var native = new GeometryInventoryNative { Ids = payload, ReplaceBuffer = true };
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));

            var task = ReadList(wrapper.Geometry, beams);
            payload.SetValue(54, -2);

            Assert.That(task.IsCompletedSuccessfully, Is.True);
            Assert.That(task.GetAwaiter().GetResult(), Is.EqualTo(new[] { 29, 3, 17 }));
            Assert.That(native.Calls, Is.EqualTo(new[] { count, list, count }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ArrayTaskHandlesAnEmptyInventoryAndRejectsAChangedCount(bool beams)
        {
            var native = new GeometryInventoryNative { Ids = Array.Empty<int>() };
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));

            Assert.That(ReadList(wrapper.Geometry, beams).GetAwaiter().GetResult(), Is.Empty);
            Assert.That(native.Calls, Has.Count.EqualTo(1));

            native.Ids = new[] { 3, 17 };
            native.Counts.Enqueue(2);
            native.Counts.Enqueue(1);
            var changed = ReadList(wrapper.Geometry, beams);
            Assert.That(changed.IsFaulted, Is.True);
            Assert.Throws<InvalidOperationException>(() => changed.GetAwaiter().GetResult());
        }

        [Test]
        public void ArrayTaskPreservesTransportErrorsAndRejectsCrossThreadUse()
        {
            var error = new COMException("Inventory call failed.", unchecked((int)0x80010108));
            var native = new GeometryInventoryNative { OnCall = _ => throw error };
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var geometry = wrapper.Geometry;

            var task = geometry.GetAllBeamsListAsync();
            Assert.That(task.IsFaulted, Is.True);
            Assert.That(Assert.Throws<COMException>(() => task.GetAwaiter().GetResult()), Is.SameAs(error));
            native.Calls.Clear();
            native.OnCall = null;

            var otherThread = Task.Run(() =>
                Assert.Throws<InvalidOperationException>(() => geometry.GetAllNodesListAsync().GetAwaiter().GetResult()));
            Assert.That(otherThread.GetAwaiter().GetResult(), Is.Not.Null);
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void ExplicitNodeLookupPreservesExactCallerIdsWithoutNativeReads()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var signed = new Node(-7, 10, 0, 0);
            var zero = new Node(0, 20, 0, 0);

            var result = wrapper.Geometry.GetEntities<Node>(entitiesIds: [-7, 0, -7, 89, 99],
                allNodes: [signed, new Node(-7, 99, 0, 0), zero], nThreads: 1);

            Assert.That(result.SetEquals(new[] { signed, zero, null }), Is.True);
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void ModelWideNodeLookupUsesInventoryThenMatchesSuppliedReferences()
        {
            var native = new GeometrySelectedEntityNative { ModelNodeIds = [12, 17, 60] };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var known = new Node(17, 40, 0, 0);

            var result = wrapper.Geometry.GetAllEntities<Node>(allNodes: [known], nThreads: 512);

            Assert.That(result.SetEquals(new[] { known, null }), Is.True);
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetNodeCount", "GetNodeList", "GetNodeCount" }));
        }

        [Test]
        public void SuppliedBeamsRetainIncidenceOrderAndReadBothSequencesOnce()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var shared = new Node(12, 100, 20, 30);
            var end = new Node(13, 150, 20, 30);
            int idEnumerations = 0;
            int nodeEnumerations = 0;

            var result = wrapper.Geometry.GetEntities<Beam>(Ids(), Nodes(), 4);
            var byId = result.Where(beam => beam != null).ToDictionary(beam => beam.Id);

            Assert.That(idEnumerations, Is.EqualTo(1));
            Assert.That(nodeEnumerations, Is.EqualTo(1));
            Assert.That(result.Contains(null), Is.True);
            Assert.That(byId[42].StartNode, Is.Null);
            Assert.That(byId[42].EndNode, Is.SameAs(shared));
            Assert.That(byId[43].StartNode, Is.SameAs(shared));
            Assert.That(byId[43].EndNode, Is.SameAs(end));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetMemberIncidence:43", "GetMemberIncidence:42" }));

            IEnumerable<int> Ids()
            {
                idEnumerations++;
                yield return 43;
                yield return 0;
                yield return 42;
                yield return 43;
            }

            IEnumerable<Node> Nodes()
            {
                nodeEnumerations++;
                yield return shared;
                yield return new Node(12, 111, 0, 0);
                yield return end;
                // Node 11 is missing on purpose.
            }
        }

        [Test]
        public void SuppliedPlateInventoryKeepsAllPlatesAndNullCornerSlots()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var first = new Node(11, 140, 0, 0);
            var known = new Node(12, 130, 0, 0);

            var plates = wrapper.Geometry.GetAllEntities<Plate>([known, first], 1).ToDictionary(plate => plate.Id);

            Assert.That(plates.Keys, Is.EquivalentTo(native.ModelPlateIds));
            Assert.That(plates[7].A, Is.SameAs(first));
            Assert.That(plates[7].D, Is.SameAs(first));
            Assert.That(plates[8].A, Is.SameAs(known));
            Assert.That(plates[8].D, Is.Null);
            Assert.That(plates[9].B, Is.Null);
            Assert.That(native.Calls, Is.EqualTo(new[]
            {
                "GetPlateCount", "GetPlateList", "GetPlateCount",
                "GetPlateIncidence:8", "GetPlateIncidence:7", "GetPlateIncidence:9"
            }));
        }

        [Test]
        public void EmptyRequestsAndAbsentBeamSkipSuppliedNodes()
        {
            var native = new GeometrySelectedEntityNative { ModelNodeIds = [] };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var forbidden = new[] { 1 }.Select<int, Node>(_ => throw new AssertionException("Unexpected node enumeration."));

            Assert.That(geometry.GetEntities<Beam>([0, 0], forbidden, 1).Single(), Is.Null);
            Assert.That(geometry.GetEntities<Node>([], forbidden, 1), Is.Empty);
            Assert.That(geometry.GetEntities<Plate>([], forbidden, 1), Is.Empty);
            Assert.That(native.Calls, Is.Empty);
            Assert.That(geometry.GetAllEntities<Node>(forbidden, 1), Is.Empty);
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetNodeCount" }));
        }

        [Test]
        public void InvalidSuppliedRequestsFailBeforeNativeDispatch()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.That(Assert.Throws<ArgumentNullException>(() => geometry.GetAllEntities<Beam>(null, 1)).ParamName,
                Is.EqualTo("allNodes"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => geometry.GetEntities<Node>(null, [], 1)).ParamName,
                Is.EqualTo("entitiesIds"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetEntities<Beam>([42, -1], [], 1)).ParamName,
                Is.EqualTo("entitiesIds"));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetEntities<Plate>([7, 0], [], 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetEntities<Node>([11], [], 513));
            Assert.That(Assert.Throws<ArgumentException>(() => geometry.GetEntities<Node>([11], [null], 1)).ParamName,
                Is.EqualTo("allNodes"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void StaleBindingRejectsSuppliedLookupWithoutEnumeratingInputs()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var oldGeometry = wrapper.Geometry;
            wrapper.RefreshComObjects();
            var forbidden = new[] { 1 }.Select<int, Node>(_ => throw new AssertionException("Unexpected node enumeration."));

            Assert.Throws<InvalidOperationException>(() => oldGeometry.GetEntities<Node>([11], forbidden, 1));
            Assert.That(oldGeometry.GetAllNodesListAsync().IsFaulted, Is.True);
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void PlateAndSolidTasksUseTheRequestedInventoryAndReturnCopiedNativeOrder(bool plates)
        {
            var payload = Array.CreateInstance(typeof(int), [3], [-2]);
            payload.SetValue(29, -2);
            payload.SetValue(3, -1);
            payload.SetValue(17, 0);
            var native = new GeometryInventoryNative { Ids = payload, ReplaceBuffer = true };
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var geometry = wrapper.Geometry;
            var task = plates ? geometry.GetAllPlatesListAsync() : geometry.GetAllSolidsListAsync();

            payload.SetValue(54, -2);
            Assert.That(task.IsCompletedSuccessfully, Is.True);
            Assert.That(task.Result, Is.EqualTo(new[] { 29, 3, 17 }));
            string entity = plates ? "Plate" : "Solid";
            Assert.That(native.Calls, Is.EqualTo(new[] { $"Get{entity}Count", $"Get{entity}List", $"Get{entity}Count" }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));

            native.Ids = new[] { 3, 3 };
            var invalid = plates ? geometry.GetAllPlatesListAsync() : geometry.GetAllSolidsListAsync();
            Assert.That(invalid.IsFaulted, Is.True);
            Assert.Throws<InvalidOperationException>(() => invalid.GetAwaiter().GetResult());
        }

        [TestCase(true, false)]
        [TestCase(false, false)]
        [TestCase(true, true)]
        [TestCase(false, true)]
        public void LiveConnectivityReadsOnlyMatchingNodeCoordinatesInPlateOrder(bool useNode, bool asTask)
        {
            var native = new GeometrySelectedEntityNative { IncompleteNodeId = 14 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var node = new Node(11, 999, 999, 999);
            IEnumerable<Plate> result;
            if (asTask)
            {
                var task = useNode ? geometry.GetPlatesConnectedAtNodeAsync(node) : geometry.GetPlatesConnectedAtNodeAsync(11);
                Assert.That(task.IsCompletedSuccessfully, Is.True);
                result = task.GetAwaiter().GetResult();
            }
            else
            {
                result = useNode ? geometry.GetPlatesConnectedAtNode(node) : geometry.GetPlatesConnectedAtNode(11);
            }

            var plates = result.ToArray();
            Assert.That(native.Threads.All(thread => thread == Environment.CurrentManagedThreadId), Is.True);

            Assert.That(plates.Select(plate => plate.Id), Is.EqualTo(new[] { 7, 9 }));
            Assert.That(plates[0].A, Is.SameAs(plates[1].A));
            Assert.That(plates[0].D, Is.SameAs(plates[0].A));
            Assert.That(plates[1].D, Is.Null);
            Assert.That(plates[0].A.X, Is.EqualTo(11));
            Assert.That(native.Calls, Is.EqualTo(new[]
            {
                "GetPlateCount", "GetPlateList", "GetPlateCount",
                "GetPlateIncidence:8", "GetPlateIncidence:7", "GetPlateIncidence:9",
                "GetNodeCoordinates:11", "GetNodeCoordinates:12", "GetNodeCoordinates:13", "GetNodeCoordinates:15"
            }));
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public void CachedConnectivityPreservesDuplicateReferencesAndUsesNoNativeCalls(bool useNode, bool asTask)
        {
            var native = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var plate = new Plate(null, null, null, new Node { Id = 11 }) { Id = 7 };
            var unrelated = new Plate(new Node { Id = 13 }, null, null) { Id = 8 };
            var geometry = wrapper.Geometry;
            var node = new Node { Id = 11 };
            int enumerations = 0;
            IEnumerable<Plate> result;
            if (asTask)
            {
                var task = useNode
                    ? geometry.GetPlatesConnectedAtNodeAsync(node, Supplied())
                    : geometry.GetPlatesConnectedAtNodeAsync(11, Supplied());
                Assert.That(task.IsCompletedSuccessfully, Is.True);
                result = task.GetAwaiter().GetResult();
            }
            else
            {
                result = useNode
                    ? geometry.GetPlatesConnectedAtNode(node, Supplied())
                    : geometry.GetPlatesConnectedAtNode(11, Supplied());
            }

            Assert.That(enumerations, Is.EqualTo(1));
            var matches = result.ToArray();
            Assert.That(matches, Has.Length.EqualTo(2));
            Assert.That(matches[0], Is.SameAs(plate));
            Assert.That(matches[1], Is.SameAs(plate));
            Assert.That(enumerations, Is.EqualTo(1));
            Assert.That(native.Calls, Is.Empty);

            IEnumerable<Plate> Supplied()
            {
                enumerations++;
                yield return unrelated;
                yield return plate;
                yield return null;
                yield return plate;
            }
        }

        [Test]
        public void LiveConnectivityQualifiesAllIncidenceBeforeHydratingAnyMatch()
        {
            var native = new GeometrySelectedEntityNative();
            native.IncidenceStatus[9] = 1;
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.Throws<ArgumentNullException>(() => geometry.GetPlatesConnectedAtNode((Node)null));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetPlatesConnectedAtNode(0));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => geometry.GetPlatesConnectedAtNode(11));
            Assert.That(native.Calls.Last(), Is.EqualTo("GetPlateIncidence:9"));
            Assert.That(native.Calls.Any(call => call.StartsWith("GetNodeCoordinates", StringComparison.Ordinal)), Is.False);
        }

        [Test]
        public void TaskValidationFaultsWithoutEnumeratingOrReadingNativeGeometry()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var node = new Node { Id = 11 };
            var wrongId = geometry.GetPlatesConnectedAtNodeAsync(0);
            var missingNode = geometry.GetPlatesConnectedAtNodeAsync((Node)null);
            var missingPlates = geometry.GetPlatesConnectedAtNodeAsync(node, null);
            var wrongDetachedId = geometry.GetPlatesConnectedAtNodeAsync(0, FailingCollection());

            Assert.That(wrongId.IsFaulted && missingNode.IsFaulted && missingPlates.IsFaulted && wrongDetachedId.IsFaulted, Is.True);
            Assert.Throws<ArgumentOutOfRangeException>(() => wrongId.GetAwaiter().GetResult());
            Assert.Throws<ArgumentNullException>(() => missingNode.GetAwaiter().GetResult());
            Assert.Throws<ArgumentNullException>(() => missingPlates.GetAwaiter().GetResult());
            Assert.Throws<ArgumentOutOfRangeException>(() => wrongDetachedId.GetAwaiter().GetResult());
            Assert.Throws<ArgumentNullException>(() => geometry.GetPlatesConnectedAtNode((Node)null, Array.Empty<Plate>()));
            Assert.That(native.Calls, Is.Empty);

            static IEnumerable<Plate> FailingCollection()
            {
                yield return null;
                throw new AssertionException("Validation must finish before enumeration.");
            }
        }

        [Test]
        public void LiveTaskFaultPreservesOriginalTransportErrorAndReturnsNoPartialData()
        {
            var error = new COMException("OpenSTAAD disconnected.", unchecked((int)0x80010108));
            var native = new GeometrySelectedEntityNative
            {
                OnCall = call =>
                {
                    if (call == "GetPlateIncidence:9")
                        throw error;
                }
            };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var task = wrapper.Geometry.GetPlatesConnectedAtNodeAsync(11);

            Assert.That(task.IsFaulted, Is.True);
            Assert.That(Assert.Throws<COMException>(() => task.GetAwaiter().GetResult()), Is.SameAs(error));
            Assert.That(native.Calls.Last(), Is.EqualTo("GetPlateIncidence:9"));
            Assert.That(native.Calls.Any(call => call.StartsWith("GetNodeCoordinates", StringComparison.Ordinal)), Is.False);
        }

        [Test]
        public void SuppliedCollectionTaskPreservesEnumerationFailureAndMakesNoNativeReads()
        {
            var error = new InvalidOperationException("Collection failed.");
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var tasks = new[]
            {
                wrapper.Geometry.GetPlatesConnectedAtNodeAsync(11, Supplied()),
                wrapper.Geometry.GetPlatesConnectedAtNodeAsync(new Node { Id = 11 }, Supplied())
            };

            foreach (var task in tasks)
            {
                Assert.That(task.IsFaulted, Is.True);
                Assert.That(Assert.Throws<InvalidOperationException>(() => task.GetAwaiter().GetResult()), Is.SameAs(error));
            }
            Assert.That(native.Calls, Is.Empty);

            IEnumerable<Plate> Supplied()
            {
                yield return new Plate(new Node { Id = 11 }, null, null);
                throw error;
            }
        }

        [Test]
        public void WorkerThreadCanFilterSuppliedPlatesButCannotReadTheLiveBinding()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var node = new Node { Id = 11 };
            var supplied = new[] { new Plate(node, null, null) };
            var worker = Task.Run(() => (geometry.GetPlatesConnectedAtNodeAsync(11),
                geometry.GetPlatesConnectedAtNodeAsync(node, supplied))).GetAwaiter().GetResult();

            Assert.That(worker.Item1.IsFaulted, Is.True);
            Assert.Throws<InvalidOperationException>(() => worker.Item1.GetAwaiter().GetResult());
            Assert.That(worker.Item2.IsCompletedSuccessfully, Is.True);
            Assert.That(worker.Item2.GetAwaiter().GetResult().Single(), Is.SameAs(supplied[0]));
            Assert.That(native.Calls, Is.Empty);
        }

        private static Task<int[]> ReadList(IOSGeometry geometry, bool beams) => beams
            ? geometry.GetAllBeamsListAsync()
            : geometry.GetAllNodesListAsync();
    }
}
