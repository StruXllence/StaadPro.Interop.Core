using System;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class GeometryConnectivityTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void LiveBeamQueryReadsOnlyMatchingEndpointsAndKeepsNativeOrder(bool withHint)
        {
            var native = new GeometrySelectedEntityNative
            {
                ModelBeamIds = [44, 43, 42],
                IncompleteNodeId = 15
            };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var node = new Node(12, 999, 999, 999);
            var geometry = wrapper.Geometry;
            var beams = (withHint ? geometry.GetBeamsConnectedAtNode(node, 3) : geometry.GetBeamsConnectedAtNode(node)).ToArray();

            Assert.That(beams.Select(beam => beam.Id), Is.EqualTo(new[] { 43, 42 }));
            Assert.That(beams[0].StartNode, Is.SameAs(beams[1].EndNode));
            Assert.That(beams[0].StartNode.X, Is.EqualTo(12));
            Assert.That(native.Calls, Is.EqualTo(new[]
            {
                "GetMemberCount", "GetBeamList", "GetMemberCount",
                "GetMemberIncidence:44", "GetMemberIncidence:43", "GetMemberIncidence:42",
                "GetNodeCoordinates:12", "GetNodeCoordinates:13", "GetNodeCoordinates:11"
            }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void BadIncidenceFailsBeforeAnyCoordinateReadAndBadArgumentsAvoidDispatch()
        {
            var native = new GeometrySelectedEntityNative();
            native.IncidenceStatus[42] = 5;
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.Throws<ArgumentNullException>(() => geometry.GetBeamsConnectedAtNode(null));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetBeamsConnectedAtNode(new Node { Id = 12 }, 513));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetBeamsConnectedAtNode(new Node()));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => geometry.GetBeamsConnectedAtNode(new Node { Id = 12 }));
            Assert.That(native.Calls.Last(), Is.EqualTo("GetMemberIncidence:42"));
        }

        [Test]
        public void BeamGroupingWalksAChainAndKeepsAnEntireBranchTogether()
        {
            var core = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(core));
            var middle = new Beam(2, NodeAt(2), NodeAt(3));
            var end = new Beam(3, NodeAt(3), NodeAt(4));
            var start = new Beam(1, NodeAt(1), NodeAt(2, 9));
            var sibling = new Beam(5, NodeAt(2), NodeAt(5));
            var isolated = new Beam(6, NodeAt(6), NodeAt(7));
            var duplicate = new Beam(2, NodeAt(6), NodeAt(1));

            var geometry = wrapper.Geometry;
            var chain = geometry.SegregateBeamsByConnectivity(new[] { middle, isolated, null, end, start, duplicate }).ToArray();
            Assert.That(chain, Has.Length.EqualTo(2));
            Assert.That(chain[0].ToArray(), Is.EqualTo(new[] { end, middle, start }));
            Assert.That(chain[1].Single(), Is.SameAs(isolated));

            var branch = geometry.SegregateBeamsByConnectivity(new[] { middle, end, start, sibling }).Single();
            Assert.That(branch, Is.EquivalentTo(new[] { middle, end, start, sibling }));
            Assert.That(core.Calls, Is.Empty);
        }

        [Test]
        public void PhysicalMembersUseOnlyTheRequestedNodeScopeAndCoordinateTolerance()
        {
            var core = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(core));
            var longMember = new Member(1, NodeAt(10), NodeAt(12));
            longMember.Nodes.Add(NodeAt(11));
            var shortMember = new Member(2, NodeAt(11, 5e-7), NodeAt(13));
            var displaced = new Member(3, NodeAt(11, 2e-6), NodeAt(14));
            var geometry = wrapper.Geometry;

            Assert.That(geometry.SegregateMembersByConnectivity(new[] { longMember, shortMember, displaced }).Count(), Is.EqualTo(3));
            var groups = geometry.SegregateMembersByConnectivity(new[] { longMember, shortMember, displaced },
                MemberConnectivityScope.AnyNode).ToArray();
            Assert.That(groups, Has.Length.EqualTo(2));
            Assert.That(groups[0], Is.EqualTo(new[] { longMember, shortMember }));
            Assert.That(groups[1].Single(), Is.SameAs(displaced));
            Assert.That(core.Calls, Is.Empty);
        }

        [Test]
        public void SharedPlateEdgeMustBeConsecutiveInBothLoopsAndIsDirectionIndependent()
        {
            var core = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(core));
            var first = new Plate(NodeAt(1), NodeAt(2), NodeAt(3), NodeAt(4)) { Id = 1 };
            var reverseEdge = new Plate(NodeAt(2), NodeAt(1), NodeAt(5), NodeAt(2)) { Id = 2 };
            var diagonal = new Plate(NodeAt(1), NodeAt(6), NodeAt(2), NodeAt(7)) { Id = 3 };
            var corner = new Plate(NodeAt(7), NodeAt(8), NodeAt(9)) { Id = 4 };
            var geometry = wrapper.Geometry;
            var plates = new[] { first, reverseEdge, diagonal, corner };

            var byEdge = geometry.SegregatePlatesByConnectivity(plates).ToArray();
            Assert.That(byEdge, Has.Length.EqualTo(3));
            Assert.That(byEdge[0], Is.EqualTo(new[] { first, reverseEdge }));
            Assert.That(byEdge[1].Single(), Is.SameAs(diagonal));
            Assert.That(geometry.SegregatePlatesByConnectivity(plates, PlateConnectivityScope.AnyCorner).Single(), Is.EqualTo(plates));
            Assert.That(core.Calls, Is.Empty);
        }

        [Test]
        public void GroupingRejectsUndefinedScopesAndDoesNotConnectMissingNodes()
        {
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(new GeometryInventoryNative()));
            var geometry = wrapper.Geometry;
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.SegregateMembersByConnectivity(Array.Empty<Member>(), (MemberConnectivityScope)99));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.SegregatePlatesByConnectivity(Array.Empty<Plate>(), (PlateConnectivityScope)99));
            Assert.That(geometry.SegregateBeamsByConnectivity(new[] { new Beam(1, new Node(), null), new Beam(2, new Node(), null) }).Count(), Is.EqualTo(2));
        }

        private static Node NodeAt(int id, double x = 0) => new Node(id, x, 0, 0);
    }
}
