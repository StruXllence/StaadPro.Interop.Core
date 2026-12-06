using System;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class GeometryEditingTests
    {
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

        private static EntityGroup Group(string name, EntityType type, params int[] ids)
        {
            var group = new EntityGroup { GroupName = name, EntityType = type };
            group.Entities.UnionWith(ids);
            return group;
        }
    }
}
