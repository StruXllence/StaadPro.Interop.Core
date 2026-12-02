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
    public sealed class GeometryPhysicalMemberTests
    {
        [Test]
        public void PerDirectionContinuationIdentifiesTwoCrossingRunsWithSharedNode()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var middle = new Node(1, 0, 0, 0);
            var left = new Node(2, -1, 0, 0);
            var right = new Node(3, 1, 0, 0);
            var down = new Node(4, 0, -1, 0);
            var up = new Node(5, 0, 1, 0);
            var first = new Beam(7, left, middle);
            var second = new Beam(8, middle, right);
            var third = new Beam(9, down, middle);
            var fourth = new Beam(10, up, middle);
            var result = wrapper.Geometry.IdentifyPhysicalMembers(new[] { first, third, second, fourth, first, null });

            Assert.That(result.Members.Select(member => member.Id), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(result.Members[0].Beams, Is.EquivalentTo(new[] { first, second }));
            Assert.That(result.Members[1].Beams, Is.EquivalentTo(new[] { third, fourth }));
            Assert.That(result.Members[0].StartNode, Is.SameAs(left));
            Assert.That(result.Members[0].EndNode, Is.SameAs(right));
            Assert.That(result.Members[0].Nodes, Does.Contain(middle));
            Assert.That(result.Members[1].Nodes, Does.Contain(middle));
            Assert.That(result.DiscardedBeams, Is.Empty);
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void AmbiguousOppositePartnersAndOverlappingSegmentsRemainSingleMembers()
        {
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative()));
            var joint = new Node(1, 0, 0, 0);
            var left = new Beam(1, new Node(2, -2, 0, 0), joint);
            var right = new Beam(2, joint, new Node(3, 1, 0, 0));
            var overlap = new Beam(3, joint, new Node(4, 2, 0, 0));
            var groups = wrapper.Geometry.IdentifyPhysicalMembers(new[] { right, left, overlap });
            Assert.That(groups.Members.Select(member => member.Beams.Single().Id), Is.EqualTo(new[] { 2, 1, 3 }));
        }

        [Test]
        public void MemberIdentificationRejectsConflictingSharedNodeCoordinatesAndInvalidTolerance()
        {
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative()));
            var a = new Beam(1, new Node(1, 0, 0, 0), new Node(2, 1, 0, 0));
            var b = new Beam(2, new Node(2, 2, 0, 0), new Node(3, 3, 0, 0));
            Assert.Throws<ArgumentException>(() => wrapper.Geometry.IdentifyPhysicalMembers(new[] { a, b }));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.IdentifyPhysicalMembers(new[] { a }, double.NaN));
            Assert.Throws<ArgumentException>(() => wrapper.Geometry.IdentifyPhysicalMembers(new[] { new Beam(3, a.StartNode, a.StartNode) }));
        }

        [Test]
        public void PlanAnglesFoldOppositeBearingsAndCompareAcrossTheSeam()
        {
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative()));
            var origin = new Node(1, 0, 0, 0);
            var ninety = new Member(2, origin, new Node(2, 0, 0, 1));
            var zero = new Member(3, origin, new Node(3, 1, 0, 0));
            var reverse = new Member(4, origin, new Node(4, -1, 0, 0));
            var nearSeam = new Member(5, origin, new Node(5, 1, 0, -0.00001));
            var vertical = new Member(6, origin, new Node(6, 0, 1, 0));
            var groups = wrapper.Geometry.GroupPhysicalMembersByPlanAngle(new[] { ninety, zero, reverse, nearSeam, vertical }).ToArray();
            Assert.That(groups.Select(group => group.PlanAngleInDegrees), Is.EqualTo(new[] { 0d, 90d }));
            Assert.That(groups[0].Members, Is.EqualTo(new[] { zero, reverse, nearSeam, vertical }));
            Assert.That(groups[1].Members.Single(), Is.SameAs(ninety));
        }

        [TestCase(false, GlobalVerticalAxis.Y)]
        [TestCase(true, GlobalVerticalAxis.Z)]
        [TestCase(0, GlobalVerticalAxis.Y)]
        [TestCase(1, GlobalVerticalAxis.Z)]
        [TestCase(-1, GlobalVerticalAxis.Z)]
        public void OrientationUsesCurrentGeometryBindingOnItsOwningThread(object flag, GlobalVerticalAxis expected)
        {
            var native = new GeometrySelectedEntityNative { ZUpReply = flag, SurfaceCountReply = 12L };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.That(wrapper.Geometry.IsZUp(), Is.EqualTo(expected == GlobalVerticalAxis.Z));
            Assert.That(wrapper.Geometry.GetGlobalVerticalAxis(), Is.EqualTo(expected));
            Assert.That(wrapper.Geometry.GetParametricSurfaceCount(), Is.EqualTo(12));
            Assert.That(native.Calls, Is.EqualTo(new[] { "IsZUp", "IsZUp", "GetParametricSurfaceCount" }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [TestCase(null, -1)]
        [TestCase(2, "12")]
        [TestCase("false", 2147483648L)]
        public void BadNativeOrientationAndCountsFailExplicitly(object flag, object count)
        {
            var native = new GeometrySelectedEntityNative { ZUpReply = flag, SurfaceCountReply = count };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.GetGlobalVerticalAxis());
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.GetParametricSurfaceCount());
            native.SurfaceCountReply = 0;
            Assert.That(wrapper.Geometry.GetParametricSurfaceCount(), Is.Zero);
        }
    }
}
