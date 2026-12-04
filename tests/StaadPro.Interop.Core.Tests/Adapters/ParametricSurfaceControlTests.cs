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
    public sealed class ParametricSurfaceControlTests
    {
        [TestCase(false, 0)]
        [TestCase(true, -1)]
        public void DensityLinePreservesBothEndpointsAndTheNativeIndex(bool useNodes, int nativeReply)
        {
            var native = new GeometrySelectedEntityNative { DensityLineReply = (long)nativeReply };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            int result = useNodes
                ? wrapper.Geometry.AddDensityLineToSurface(0, new Node(91, 1, 2, 3), new Node(92, 4, 5, 6), 7, 8, 9)
                : wrapper.Geometry.AddDensityLineToSurface(0, 1, 2, 3, 7, 4, 5, 6, 8, 9);

            Assert.That(result, Is.EqualTo(nativeReply));
            Assert.That(native.DensityLineArguments, Is.EqualTo(new object[] { 0, 1d, 2d, 3d, 7, 4d, 5d, 6d, 8, 9 }));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddDensityLineToSurface" }));
            Assert.That(native.Threads.Single(), Is.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void DensityLinePreventsDispatchForNonfiniteCoordinatesAndRejectsFlags()
        {
            var native = new GeometrySelectedEntityNative { DensityLineReply = true };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var result = Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Geometry.AddDensityLineToSurface(0, 1, 2, 3, 7, 4, double.NaN, 6, 8, 9));
            Assert.That(result.ParamName, Is.EqualTo("yDensityLineENode"));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.AddDensityLineToSurface(0, 1, 2, 3, 7, 4, 5, 6, 8, 9));
        }

        [Test]
        public void DefaultRegionCapturesTheBoundaryOnceAndDefaultsBothControlsToOne()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            int iterations = 0;
            Assert.That(wrapper.Geometry.AddPolygonalRegionToSurface(0, Boundary(), RegionType.Opening), Is.Zero);
            Assert.That(iterations, Is.EqualTo(1));
            Assert.That(native.RegionArguments, Is.EqualTo(new object[] { 0, 3, new[] { 8d, 4d, 5d }, new[] { 1d, 1d, 1d },
                new[] { 3d, 3d, 5d }, new[] { 1, 1, 1 }, new[] { 1, 1, 1 }, 1 }));

            IEnumerable<Node> Boundary()
            {
                iterations++;
                var first = new Node(42, 8, 1, 3);
                yield return first;
                first.X = 99;
                yield return new Node(43, 4, 1, 3);
                yield return new Node(44, 5, 1, 5);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ExplicitRegionCopiesAllCallerArraysAndPreservesControlOrder(bool useNodes)
        {
            var native = new GeometrySelectedEntityNative { RegionReply = -1 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            double[] x = [1, 2, 1], y = [0, 0, 0], z = [1, 1, 2];
            int[] density = [2, 3, 4], edgeDivisions = [5, 7, 6];

            int index = useNodes
                ? wrapper.Geometry.AddPolygonalRegionToSurface(2, new[] { new Node(1, 0, 1), new Node(2, 0, 1), new Node(1, 0, 2) },
                    density, edgeDivisions, RegionType.Region)
                : wrapper.Geometry.AddPolygonalRegionToSurface(2, 3, x, y, z, density, edgeDivisions, RegionType.Region);

            Assert.That(index, Is.EqualTo(-1));
            Assert.That(native.RegionArguments, Is.EqualTo(new object[] { 2, 3, x, y, z, density, edgeDivisions, 0 }));
            Assert.That(x, Is.EqualTo(new[] { 1d, 2d, 1d }));
            Assert.That(y, Is.EqualTo(new[] { 0d, 0d, 0d }));
            Assert.That(z, Is.EqualTo(new[] { 1d, 1d, 2d }));
            Assert.That(density, Is.EqualTo(new[] { 2, 3, 4 }));
            Assert.That(edgeDivisions, Is.EqualTo(new[] { 5, 7, 6 }));
        }

        [Test]
        public void PolygonRejectsInvalidShapeAndSelectorBeforeNativeDispatch()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.Throws<ArgumentException>(() => geometry.AddPolygonalRegionToSurface(0, new[] { new Node(), new Node() }, RegionType.Region));
            var vertices = new[] { new Node(1, 0, 1), new Node(2, 0, 1), new Node(1, 0, 2) };
            Assert.Throws<ArgumentException>(() => geometry.AddPolygonalRegionToSurface(0, vertices, [1], [1, 1, 1], RegionType.Region));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.AddPolygonalRegionToSurface(0, vertices, (RegionType)27));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.AddPolygonalRegionToSurface(0, 3,
                [1, 2, 1], [0, 0, 0], [1, 1, double.PositiveInfinity], [1, 1, 1], [1, 1, 1], RegionType.Opening));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void RegionRejectsUnsupportedNativeIndices()
        {
            var native = new GeometrySelectedEntityNative { RegionReply = -2 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var boundary = new[] { new Node(1, 0, 1), new Node(2, 0, 1), new Node(1, 0, 2) };
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.AddPolygonalRegionToSurface(0, boundary, RegionType.Region));
        }
    }
}
