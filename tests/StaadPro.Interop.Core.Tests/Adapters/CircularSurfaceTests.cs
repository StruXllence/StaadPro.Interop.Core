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
    public sealed class CircularSurfaceTests
    {
        [Test]
        public void NativeCirclePreservesCenterOptionsAndIndex()
        {
            var native = new GeometrySelectedEntityNative { CircularReply = -1L };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(wrapper.Geometry.AddCircularRegionToSurface(0, 1, 2, 3, 0.25, 12, 4, RegionType.Opening), Is.EqualTo(-1));
            Assert.That(native.CircularArguments, Is.EqualTo(new object[] { 0, 1d, 2d, 3d, 0.25, 12, 4, 1 }));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddCircularRegionToSurface" }));
        }

        [Test]
        public void GeneratedBoundaryUsesOrderedXZCoordinatesAndVirtualNumbering()
        {
            var native = new GeometrySelectedEntityNative { RegionReply = -1 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var index = wrapper.Geometry.AddCircularRegionToSurface(2, new Node(1, 5, 2), 2, 4, RegionType.Opening, 40);

            Assert.That(index.RegionId, Is.EqualTo(-1));
            Assert.That(index.IdLastUsedNode, Is.EqualTo(44));
            Assert.That((double[])native.RegionArguments[2], Is.EqualTo(new[] { 3d, 1d, -1d, 1d }).Within(1e-12));
            Assert.That((double[])native.RegionArguments[3], Is.EqualTo(new[] { 5d, 5d, 5d, 5d }));
            Assert.That((double[])native.RegionArguments[4], Is.EqualTo(new[] { 2d, 4d, 2d, 0d }).Within(1e-12));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddPolygonalRegionToSurface" }));
        }

        [Test]
        public void SuppliedCircleUsesThePolygonalRoute()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var points = Opening();
            Assert.That(wrapper.Geometry.AddCircularRegionToSurface(0, points, RegionType.Region), Is.Zero);
            Assert.That(native.RegionArguments[2], Is.EqualTo(points.Select(n => n.X)));
            Assert.That(native.RegionArguments[5], Is.EqualTo(new[] { 1, 1, 1 }));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddPolygonalRegionToSurface" }));
        }

        [TestCase(-1, 0)]
        [TestCase(0, 0)]
        [TestCase(0, -1)]
        public void AnnularCreationQualifiesEachNativeStage(int definitionReply, int openingReply)
        {
            var native = new GeometrySelectedEntityNative { DefinitionReply = definitionReply, RegionReply = openingReply };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            int Create() => wrapper.Geometry.CreateAnnularParametricSurface("Annulus", Outer(), Opening(), SurfaceType.Slab, AutoGenerate.Yes);
            if (openingReply == -1)
                Assert.That(Assert.Throws<InvalidOperationException>(() => Create()).Message, Does.Contain("surface 0"));
            else
                Assert.That(Create(), Is.EqualTo(definitionReply));

            Assert.That(native.Calls.Take(4), Is.EqualTo(new[] { "GetNodeCount", "GetNodeList", "GetNodeCount", "DefineParametricSurface" }));
            Assert.That(native.DefinitionArguments, Is.EqualTo(new object[] { "Annulus", 2, 11, 12, 13, 3, new[] { 11, 12, 13 }, 1 }));
            if (definitionReply == -1)
                Assert.That(native.Calls, Has.Count.EqualTo(4));
            else
            {
                Assert.That(native.Calls.Skip(4), Is.EqualTo(new[] { "AddPolygonalRegionToSurface" }));
                Assert.That(native.RegionArguments[0], Is.EqualTo(0));
                Assert.That(native.RegionArguments[7], Is.EqualTo(1));
            }
        }

        [Test]
        public void InvalidGeneratedNumbersAndInvalidAnnularBoundaryDoNotBeginMutation()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Geometry.AddCircularRegionToSurface(0, new Node(), 1, 4, RegionType.Opening, int.MaxValue - 2));
            Assert.Throws<ArgumentException>(() =>
                wrapper.Geometry.CreateAnnularParametricSurface("Ring", Outer(), new[] { new Node() }));
            Assert.That(native.Calls, Is.Empty);
        }

        private static Node[] Outer() => [new Node { Id = 11 }, new Node { Id = 12 }, new Node { Id = 13 }];
        private static Node[] Opening() => [new Node(2, 0, 2), new Node(3, 0, 2), new Node(2, 0, 3)];
    }
}
