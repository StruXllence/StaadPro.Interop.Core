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

        [TestCase(61)]
        [TestCase(0)]
        [TestCase(-2004)]
        public void AddNodePreservesQualifiedNativeOutcomes(int nativeReply)
        {
            var native = new GeometrySelectedEntityNative { AddedNodeReply = nativeReply };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var supplied = new Node(500, 2.0, 3.0, 4.0);
            Assert.That(wrapper.Geometry.AddNode(supplied), Is.EqualTo(nativeReply));
            Assert.That(supplied.Id, Is.EqualTo(500));
            Assert.That(native.CreatedEntityArguments, Is.EqualTo(new object[] { 2.0, 3.0, 4.0 }));
            Assert.That(native.Calls.Contains("GetNodeCount"), Is.EqualTo(nativeReply > 0));
        }

        [Test]
        public void AddNodeRejectsMalformedOrMissingReadBack()
        {
            var native = new GeometrySelectedEntityNative { AddedNodeReply = true, RejectSingleCreation = true };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.AddNode(new Node(double.PositiveInfinity, 0, 0)));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.AddNode(new Node()));
            native.AddedNodeReply = 61;
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.AddNode(new Node()));
        }

        [Test]
        public void BulkNodesUseOneCoordinateMatrixAndRejectInvalidInputsBeforeWriting()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.CreateMultipleNodes([], 0));
            Assert.Throws<ArgumentException>(() => wrapper.Geometry.CreateMultipleNodes([new Node(50, 1, 2, 3), new Node(50, 4, 5, 6)], 4));
            Assert.That(wrapper.Geometry.CreateMultipleNodes([], 512), Is.SameAs(wrapper.Geometry));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateMultipleNodes([new Node(11, 1, 2, 3)], 1));
            Assert.That(native.Calls, Has.No.Member("CreateMultipleNodes"));

            Assert.That(wrapper.Geometry.CreateMultipleNodes([new Node(50, 1, 2, 3), new Node(51, 4, 5, 6)], 4), Is.SameAs(wrapper.Geometry));
            Assert.That(native.CreatedIds, Is.EqualTo(new[] { 50, 51 }));
            Assert.That(native.CreatedCoordinates, Is.EqualTo(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } }));
            Assert.That(native.Calls.Count(x => x == "CreateMultipleNodes"), Is.EqualTo(1));
        }

        [Test]
        public void EnumerableNodeCreationSnapshotsRepeatedReferencesAndPreservesOrder()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var reused = new Node(51, -3, 0, 2);

            IEnumerable<Node> GetNodes()
            {
                yield return reused;
                reused.Id = 50;
                reused.X = 4;
                yield return reused;
            }

            Assert.That(wrapper.Geometry.CreateMultipleNodes(GetNodes()), Is.SameAs(wrapper.Geometry));
            Assert.That(native.CreatedIds, Is.EqualTo(new[] { 51, 50 }));
            Assert.That(native.CreatedCoordinates, Is.EqualTo(new double[,] { { -3, 0, 2 }, { 4, 0, 2 } }));
            Assert.That(native.Calls.Count(call => call == "CreateMultipleNodes"), Is.EqualTo(1));
        }

        [Test]
        public void EnumerableNodeCreationRejectsAnInvalidTailBeforeNativeCalls()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var valid = new Node(51, 0, 0, 0);

            Assert.Throws<ArgumentNullException>(() => geometry.CreateMultipleNodes(null));
            Assert.Throws<ArgumentNullException>(() => geometry.CreateMultipleNodes(new[] { valid, null }));
            Assert.Throws<ArgumentException>(() => geometry.CreateMultipleNodes(new[] { valid, valid }));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.CreateMultipleNodes(new[] { valid, new Node(52, 0, double.NaN, 0) }));
            Assert.That(geometry.CreateMultipleNodes(Array.Empty<Node>()), Is.SameAs(geometry));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void BulkBeamsQualifyTheCompleteInputAndOrderedNativeIncidence()
        {
            var native = new GeometrySelectedEntityNative { ModelSolidIds = [51] };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var beam = new Beam(50, NodeId(12), NodeId(11));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateMultipleBeams([beam, new(51, NodeId(13), NodeId(14))], 1));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateMultipleBeams([beam, new(52, NodeId(13), NodeId(99))], 1));
            Assert.That(native.Calls, Has.No.Member("CreateMultipleBeams"));

            Assert.That(wrapper.Geometry.CreateMultipleBeams([beam, new(52, NodeId(13), NodeId(14))], 1), Is.SameAs(wrapper.Geometry));
            Assert.That(native.CreatedIds, Is.EqualTo(new[] { 50, 52 }));
            Assert.That(native.CreatedIncidences, Is.EqualTo(new int[,] { { 12, 11 }, { 13, 14 } }));
            native.ReverseNewBeamIncidence = true;
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateMultipleBeams([new(53, NodeId(12), NodeId(14))], 3));
        }

        [TestCase(1)]
        [TestCase(2)]
        public void BulkPlatesPreserveTriangleAndQuadrilateralIncidenceAndDetectPartialCreation(int createdCount)
        {
            var native = new GeometrySelectedEntityNative { ElementBatchLimit = createdCount };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            HashSet<Plate> plates =
            [
                new(NodeId(11), NodeId(13), NodeId(12)) { Id = 50 },
                new(NodeId(11), NodeId(12), NodeId(14), NodeId(15)) { Id = 51 }
            ];

            if (createdCount == 1)
                Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateMultiplePlates(plates, 2));
            else
                Assert.That(wrapper.Geometry.CreateMultiplePlates(plates, 2), Is.SameAs(wrapper.Geometry));
            Assert.That(native.CreatedIncidences, Is.EqualTo(new int[,] { { 11, 13, 12, 11 }, { 11, 12, 14, 15 } }));
            Assert.That(native.PlateIncidence[50][3], Is.Zero);
            Assert.That(native.Calls.Count(x => x == "CreateMultiplePlates"), Is.EqualTo(1));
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
