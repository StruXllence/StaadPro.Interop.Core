using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class EntityCreationTests
    {
        [Test]
        public void NodeCreationQualifiesTheInventoryAndPassesGlobalCoordinates()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var node = new Node(50, 1, 2, 3);

            Assert.That(wrapper.Geometry.CreateNode(node), Is.SameAs(wrapper.Geometry));
            Assert.That(native.CreatedEntityArguments, Is.EqualTo(new object[] { 50, 1d, 2d, 3d }));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateNode(node));
            Assert.That(native.Calls.Count(c => c == "CreateNode"), Is.EqualTo(1));
        }

        [Test]
        public void MissingReadBackAndInvalidCoordinatesAreRejected()
        {
            var native = new GeometrySelectedEntityNative { RejectSingleCreation = true };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.CreateNode(new Node(51, 0, double.NaN, 0)));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateNode(new Node(51, 0, 1, 2)));
            Assert.That(native.Calls.Count(c => c == "CreateNode"), Is.EqualTo(1));
        }

        [Test]
        public void BeamCreationChecksCrossFamilyCollisionsAndVerifiesOrderedIncidence()
        {
            var native = new GeometrySelectedEntityNative { ModelSolidIds = [51], ReverseNewBeamIncidence = true };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateBeam(new Beam(51, NodeId(11), NodeId(12))));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateBeam(new Beam(52, NodeId(11), NodeId(99))));
            Assert.That(native.Calls, Has.No.Member("CreateBeam"));

            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateBeam(new Beam(52, NodeId(12), NodeId(11))));
            Assert.That(native.CreatedEntityArguments, Is.EqualTo(new object[] { 52, 12, 11 }));
            native.ReverseNewBeamIncidence = false;
            Assert.That(wrapper.Geometry.CreateBeam(new Beam(53, NodeId(11), NodeId(12))), Is.SameAs(wrapper.Geometry));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PlateCreationUsesOrderedCornersAndTheTriangleSentinel(bool quadrilateral)
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var plate = new Plate(NodeId(11), NodeId(13), NodeId(12), quadrilateral ? NodeId(14) : null) { Id = 51 };

            Assert.That(wrapper.Geometry.CreatePlate(plate), Is.SameAs(wrapper.Geometry));
            Assert.That(native.CreatedEntityArguments, Is.EqualTo(new object[] { 51, 11, 13, 12, quadrilateral ? 14 : 11 }));
            Assert.That(native.Calls, Has.Member("GetPlateIncidence:51"));
        }

        [Test]
        public void AnnulusCapturesSuppliedOpeningBeforeGeneratingOnlyTheOuterRing()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var center = new Node(0, 2, 0);
            var result = wrapper.Geometry.CreateAnnularParametricSurface("Ring", center, 4, 4, Opening(), 60, AutoGenerate.Yes);

            Assert.That(result.SurfaceId, Is.Zero);
            Assert.That(result.PeripheralNodes.Select(n => n.Id), Is.EqualTo(new[] { 61, 62, 63, 64 }));
            Assert.That(result.OpeningNodes, Is.Empty);
            Assert.That(native.CreatedIds, Is.EqualTo(new[] { 61, 62, 63, 64 }));
            Assert.That(native.RegionArguments[2], Is.EqualTo(new[] { 1d, 0d, -1d }));
            Assert.That(native.RegionArguments[7], Is.EqualTo(1));
            Assert.That(native.DefinitionArguments[7], Is.EqualTo(1));

            IEnumerable<Node> Opening()
            {
                var point = new Node(1, 2, 0);
                yield return point;
                point.X = 900;
                yield return new Node(0, 2, 1);
                yield return new Node(-1, 2, 0);
            }
        }

        [Test]
        public void InvalidOpeningStopsBeforeAnyNodeCreation()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<ArgumentException>(() => wrapper.Geometry.CreateAnnularParametricSurface(
                "Ring", new Node(), 4, 4, new[] { new Node() }, 60));
            Assert.That(native.Calls, Is.Empty);
        }

        private static Node NodeId(int id) => new Node { Id = id };
    }
}
