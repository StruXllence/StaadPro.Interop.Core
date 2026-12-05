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
    public sealed class GeneratedSurfaceTests
    {
        [Test]
        public void ExistingSolidUsesCenterAndNativeStageOrder()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.That(wrapper.Geometry.CreateSolidCircularParametricSurface("Deck", new Node(2, 3, 4), Outer()), Is.Zero);
            Assert.That(native.Calls.Skip(3), Is.EqualTo(new[] { "DefineParametricSurface", "AddDensityPointToSurface", "AddParametricSurfaceToModel:0" }));
            Assert.That(native.DensityPointArguments, Is.EqualTo(new object[] { 0, 2d, 3d, 4d, 1 }));
        }

        [Test]
        public void GeneratedSolidCreatesAndReadsBackSequentialNodes()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var result = wrapper.Geometry.CreateSolidCircularParametricSurface("Deck", new Node(2, 3, 4), 2, 4, 50, AutoGenerate.Yes);
            Assert.That(result.SurfaceId, Is.Zero);
            Assert.That(result.GeneratedNodes.Select(n => n.Id), Is.EqualTo(new[] { 51, 52, 53, 54 }));
            Assert.That(native.CreatedIds, Is.EqualTo(new[] { 51, 52, 53, 54 }));
            Assert.That(native.CreatedCoordinates[0, 0], Is.EqualTo(4d));
            Assert.That(native.CreatedCoordinates[0, 1], Is.EqualTo(3d));
            Assert.That(native.CreatedCoordinates[1, 2], Is.EqualTo(6d));
            Assert.That(native.DefinitionArguments[7], Is.EqualTo(1));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void GeneratedAnnulusKeepsNumberingAndReportsOnlyGeneratedBoundaries(bool existingOuter)
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var center = new Node(1, 2, 3);
            var result = existingOuter
                ? wrapper.Geometry.CreateAnnularParametricSurface("Ring", center, Outer(), 1, 4, 30)
                : wrapper.Geometry.CreateAnnularParametricSurface("Ring", center, 4, 4, 1, 4, 30);
            Assert.That(result.SurfaceId, Is.Zero);
            Assert.That(result.OpeningNodes.Select(node => node.Id), Is.EqualTo(Enumerable.Range(existingOuter ? 31 : 35, 4)));
            Assert.That(result.PeripheralNodes.Count, Is.EqualTo(existingOuter ? 0 : 4));
            Assert.That(native.Calls.Count(call => call == "CreateMultipleNodes"), Is.EqualTo(1));
            Assert.That(native.RegionArguments[7], Is.EqualTo(1));
            Assert.That(native.Calls, Has.No.Member("AddParametricSurfaceToModel:0"));
        }

        [Test]
        public void ExistingIdCollisionPreventsMutation()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateSolidCircularParametricSurface("Deck", new Node(), 1, 3, 10));
            Assert.That(native.Calls, Has.No.Member("CreateMultipleNodes"));
            Assert.That(native.Calls, Has.No.Member("DefineParametricSurface"));
        }

        [Test]
        public void IncompleteBulkCreationPreventsDefinition()
        {
            var native = new GeometrySelectedEntityNative { RejectGeneratedNodes = true };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.CreateSolidCircularParametricSurface("Deck", new Node(), 1, 3, 90));
            Assert.That(native.Calls, Has.Member("CreateMultipleNodes"));
            Assert.That(native.Calls, Has.No.Member("DefineParametricSurface"));
        }

        [TestCase(-1, 0, 1)]
        [TestCase(0, -1, 1)]
        [TestCase(0, 0, 0)]
        public void SolidStopsAfterTheFirstRejectedStage(int definition, int density, int addition)
        {
            var native = new GeometrySelectedEntityNative { DefinitionReply = definition, DensityPointReply = density, AdditionReply = addition };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            int Create() => wrapper.Geometry.CreateSolidCircularParametricSurface("Deck", new Node(), Outer());
            if (definition == -1)
            {
                Assert.That(Create(), Is.EqualTo(-1));
                Assert.That(native.Calls, Has.No.Member("AddDensityPointToSurface"));
            }
            else
                Assert.That(Assert.Throws<InvalidOperationException>(() => Create()).Message, Does.Contain("surface 0"));
            if (density == -1 || definition == -1)
                Assert.That(native.Calls, Has.No.Member("AddParametricSurfaceToModel:0"));
        }

        private static Node[] Outer() => [new Node { Id = 11 }, new Node { Id = 12 }, new Node { Id = 13 }];
    }
}
