using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture]
    public sealed class PolygonMeshTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void MeshCoversAConcaveContourAndPreservesItsWindingAndNodeReferences(bool reverse)
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var outline = new[]
            {
                new Node(1, 0, 0, 0), new Node(2, 3, 0, 0), new Node(3, 3, 0, 1),
                new Node(4, 1, 0, 1), new Node(5, 1, 0, 3), new Node(6, 0, 0, 3)
            };
            if (reverse) Array.Reverse(outline);

            var result = wrapper.Geometry.GeneratePolygonMesh(outline, 100, 200, minimumAngleDegrees: 1);

            Assert.That(result.BoundaryNodes, Is.EqualTo(outline));
            Assert.That(result.InteriorNodes, Is.Empty);
            Assert.That(result.Plates.Select(p => p.Id), Is.EqualTo(new[] { 200, 201, 202, 203 }));
            double sign = reverse ? -1 : 1;
            Assert.That(result.Plates.All(plate => sign * SignedArea(plate) > 0), Is.True);
            Assert.That(result.Plates.Sum(SignedArea), Is.EqualTo(5 * sign).Within(1e-12));
            Assert.That(result.ReachedTargetQuality, Is.True);
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(1e-6)]
        [TestCase(1)]
        [TestCase(1e6)]
        public void MeshProjectsTiltedCoordinatesAndMeasuresActualTriangleAngles(double scale)
        {
            using var wrapper = NewWrapper();
            Node[] tilted = Square(scale).Select(node => new Node(node.Id, node.X + 100 * scale,
                node.X + 200 * scale, node.Z + 300 * scale)).ToArray();

            var result = wrapper.Geometry.GeneratePolygonMesh(tilted, 100, 200);

            Assert.That(result.BoundaryNodes, Is.EqualTo(tilted));
            Assert.That(result.InteriorNodes, Is.Empty);
            Assert.That(result.Plates.Sum(plate => Math.Abs(SignedArea(plate))), Is.EqualTo(16 * scale * scale).Within(1e-10).Percent);
            Assert.That(result.AchievedMinimumAngleDegrees, Is.EqualTo(Math.Atan(1 / Math.Sqrt(2)) * 180 / Math.PI).Within(1e-9));
            Assert.That(result.ReachedTargetQuality, Is.True);
        }

        [Test]
        public void RefinedMeshHasConformingEdgesAndHonestLengthQuality()
        {
            using var wrapper = NewWrapper();
            var outline = Square();
            var result = wrapper.Geometry.GeneratePolygonMesh(outline, 100, 200, maximumEdgeLength: 2.5);
            var edges = result.Plates.SelectMany(Edges).ToArray();
            var boundaryEdges = edges.GroupBy(pair => (Math.Min(pair.A.Id, pair.B.Id), Math.Max(pair.A.Id, pair.B.Id))).ToArray();

            Assert.That(result.ReachedTargetQuality, Is.True);
            Assert.That(result.Plates.Sum(SignedArea), Is.EqualTo(16).Within(1e-10));
            Assert.That(result.InteriorNodes.Count, Is.GreaterThan(0));
            Assert.That(result.InteriorNodes.Select(node => node.Id), Is.EqualTo(Enumerable.Range(100, result.InteriorNodes.Count)));
            Assert.That(result.Plates.Select(plate => plate.Id), Is.EqualTo(Enumerable.Range(200, result.Plates.Count)));
            Assert.That(edges.All(edge => Distance(edge.A, edge.B) <= 2.5 + 1e-10), Is.True);
            Assert.That(boundaryEdges.All(group => group.Count() == 2 || group.Count() == 1 && IsBoundary(group.First())), Is.True);
            Assert.That(boundaryEdges.Where(group => group.Count() == 1).Sum(group => Distance(group.First().A, group.First().B)),
                Is.EqualTo(16).Within(1e-10));

            static bool IsBoundary((Node A, Node B) edge) =>
                edge.A.X == edge.B.X && (edge.A.X == 0 || edge.A.X == 4) ||
                edge.A.Z == edge.B.Z && (edge.A.Z == 0 || edge.A.Z == 4);
        }

        [Test]
        public void UnattainableQualityReturnsACoherentMeshWithinTheInsertionBudget()
        {
            using var wrapper = NewWrapper();
            var result = wrapper.Geometry.GeneratePolygonMesh(Square(), 100, 1000, minimumAngleDegrees: 59);

            Assert.That(result.ReachedTargetQuality, Is.False);
            Assert.That(result.AchievedMinimumAngleDegrees, Is.LessThan(59));
            Assert.That(result.InteriorNodes.Count, Is.LessThanOrEqualTo(256));
            Assert.That(result.Plates.Sum(SignedArea), Is.EqualTo(16).Within(1e-10));
        }

        [Test]
        public void MeshStopsBeforeInsertingCoordinatesThatRoundOntoExistingNodes()
        {
            using var wrapper = NewWrapper();
            var outline = Square().Select(node => new Node(node.Id, 1e16 + node.X, 0, 1e16 + node.Z)).ToArray();
            var result = wrapper.Geometry.GeneratePolygonMesh(outline, 100, 200, maximumEdgeLength: 1);
            var allNodes = result.BoundaryNodes.Concat(result.InteriorNodes).ToArray();

            Assert.That(result.ReachedTargetQuality, Is.False);
            Assert.That(allNodes.Select(node => (node.X, node.Y, node.Z)).Distinct().Count(), Is.EqualTo(allNodes.Length));
            Assert.That(result.Plates.Sum(SignedArea), Is.EqualTo(16));
        }

        [Test]
        public void MeshRejectsCrossingNonplanarAndOverlappingBoundaries()
        {
            using var wrapper = NewWrapper();
            var geometry = wrapper.Geometry;
            var crossing = Square();
            (crossing[2], crossing[3]) = (crossing[3], crossing[2]);
            var nonplanar = Square();
            nonplanar[2].Y = 0.1;
            var backtracking = new[] { new Node(1, 0, 0, 0), new Node(2, 4, 0, 0),
                new Node(3, -2, 0, 0), new Node(4, 0, 0, 4) };

            Assert.Throws<ArgumentException>(() => geometry.GeneratePolygonMesh(crossing, 100, 200));
            Assert.Throws<ArgumentException>(() => geometry.GeneratePolygonMesh(nonplanar, 100, 200));
            Assert.Throws<ArgumentException>(() => geometry.GeneratePolygonMesh(backtracking, 100, 200));
            var outline = Square();
            Assert.Throws<ArgumentException>(() => geometry.GeneratePolygonMesh(outline.Append(outline[0]).ToArray(), 100, 200));
            Assert.Throws<ArgumentException>(() => geometry.GeneratePolygonMesh(new Node[513], 100, 200));
        }

        [Test]
        public void MeshPreservesCollinearBoundaryVerticesAndQualifiesIdentifierRanges()
        {
            using var wrapper = NewWrapper();
            var geometry = wrapper.Geometry;
            var outline = new[] { new Node(1, 0, 0, 0), new Node(6, 2, 0, 0), new Node(2, 4, 0, 0),
                new Node(3, 4, 0, 4), new Node(4, 0, 0, 4) };
            var result = geometry.GeneratePolygonMesh(outline, 100, 200, minimumAngleDegrees: 1);
            Assert.That(result.Plates.SelectMany(Edges).Any(pair =>
                ReferenceEquals(pair.A, outline[1]) || ReferenceEquals(pair.B, outline[1])), Is.True);
            Assert.Throws<OverflowException>(() => geometry.GeneratePolygonMesh(outline, 100, int.MaxValue));
            Assert.Throws<ArgumentException>(() => geometry.GeneratePolygonMesh(Square(), 1, 200, maximumEdgeLength: 2.5));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GeneratePolygonMesh(outline, 100, 200, double.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GeneratePolygonMesh(outline, 100, 200, maximumEdgeLength: -1));
        }

        private static OpenStaadWrapper NewWrapper() => new(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative()));

        private static Node[] Square(double scale = 1) =>
            [new Node(1, 0, 0, 0), new Node(2, 4 * scale, 0, 0),
                new Node(3, 4 * scale, 0, 4 * scale), new Node(4, 0, 0, 4 * scale)];

        private static double SignedArea(Plate plate) =>
            ((plate.B.X - plate.A.X) * (plate.C.Z - plate.A.Z) -
                (plate.B.Z - plate.A.Z) * (plate.C.X - plate.A.X)) / 2;

        private static IEnumerable<(Node A, Node B)> Edges(Plate plate)
        {
            yield return (plate.A, plate.B);
            yield return (plate.B, plate.C);
            yield return (plate.C, plate.A);
        }

        private static double Distance(Node a, Node b) => Math.Sqrt(Math.Pow(b.X - a.X, 2) + Math.Pow(b.Z - a.Z, 2));
    }
}
