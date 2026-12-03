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
    public sealed class ParametricSurfaceDefinitionTests
    {
        [Test]
        public void SimpleDefinitionCapturesTheSequenceOnceAndUsesTheFirstThreeAxes()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            int iterations = 0;
            Assert.That(wrapper.Geometry.DefineParametricSurface("Deck", Vertices()), Is.Zero);
            Assert.That(iterations, Is.EqualTo(1));
            Assert.That(native.DefinitionArguments, Is.EqualTo(new object[] { "Deck", 0, 13, 11, 12, 4, new[] { 13, 11, 12, 14 }, 0 }));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetNodeCount", "GetNodeList", "GetNodeCount", "DefineParametricSurface" }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));

            IEnumerable<Node> Vertices()
            {
                iterations++;
                foreach (int id in new[] { 13, 11, 12, 14 })
                    yield return new Node { Id = id };
            }
        }

        [Test]
        public void ExplicitAxesAndSelectorsReachNativeWithoutReorderingTheBoundary()
        {
            var native = new GeometrySelectedEntityNative { DefinitionReply = 4L };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var points = new[] { new Node { Id = 11 }, new Node { Id = 12 }, new Node { Id = 13 } };
            Assert.That(wrapper.Geometry.DefineParametricSurface("Wall", points[2], points[1], points[0], points, SurfaceType.Wall, AutoGenerate.Yes), Is.EqualTo(4));
            Assert.That(native.DefinitionArguments, Is.EqualTo(new object[] { "Wall", 1, 13, 12, 11, 3, new[] { 11, 12, 13 }, 1 }));
        }

        [Test]
        public void RawDefinitionCopiesCallerArrayAndPreservesRejection()
        {
            var native = new GeometrySelectedEntityNative { DefinitionReply = -1 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            int[] ids = [11, 12, 13];
            Assert.That(wrapper.Geometry.DefineParametricSurface("Deck", SurfaceType.Slab, 11, 12, 13, 3, ids, 0), Is.EqualTo(-1));
            Assert.That(ids, Is.EqualTo(new[] { 11, 12, 13 }));
        }

        [Test]
        public void InvalidIdsAndInventoryNeverReachTheNativeMutation()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            Assert.Throws<ArgumentException>(() => geometry.DefineParametricSurface("Deck", SurfaceType.None, 11, 12, 13, 4, new[] { 11, 12, 13 }, 0));
            Assert.Throws<ArgumentException>(() => geometry.DefineParametricSurface("Deck", SurfaceType.None, 11, 12, 13, 3, new[] { 11, 12, 11 }, 0));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => geometry.DefineParametricSurface("Deck", SurfaceType.None, 11, 12, 13, 3, new[] { 11, 12, 99 }, 0));
            Assert.That(native.Calls, Does.Not.Contain("DefineParametricSurface"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void DensityPointPassesGlobalCoordinatesAndNativeIndex(bool useNode)
        {
            var native = new GeometrySelectedEntityNative { DensityPointReply = -1 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            int index = useNode
                ? geometry.AddDensityPointToSurface(0, new Node(999, 1.25, -2, 3), 4)
                : geometry.AddDensityPointToSurface(0, 1.25, -2, 3, 4);
            Assert.That(index, Is.EqualTo(-1));
            Assert.That(native.DensityPointArguments, Is.EqualTo(new object[] { 0, 1.25, -2d, 3d, 4 }));
            Assert.That(native.Calls.Single(), Is.EqualTo("AddDensityPointToSurface"));
            Assert.That(native.Threads.Single(), Is.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void DensityPointRejectsNonfiniteCoordinatesAndNonintegralId()
        {
            var native = new GeometrySelectedEntityNative { DensityPointReply = true };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.AddDensityPointToSurface(0, 1, double.NaN, 2, 1));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.AddDensityPointToSurface(0, 1, 1, 2, 1));
        }
    }
}
