using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Common;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class GeometryGenericSelectionTests
    {
        [Test]
        public void IdMethodsReadOnlyTheRequestedFamily()
        {
            var native = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var geometry = wrapper.Geometry;

            AssertIdReads<Node>(geometry, native, "Nodes");
            AssertIdReads<Beam>(geometry, native, "Beams");
            AssertIdReads<Plate>(geometry, native, "Plates");
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void LiveNodeMethodsReadCoordinatesOnTheOwnerThread()
        {
            var native = new GeometryInventoryNative { Ids = new[] { 13, 4 } };
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var geometry = wrapper.Geometry;

            var nodes = geometry.GetSelectedEntities<Node>();
            var asyncNodes = Completed(geometry.GetSelectedEntitiesAsync<Node>(nThreads: 1));

            Assert.That(nodes.Select(node => node.Id), Is.EquivalentTo(new[] { 13, 4 }));
            Assert.That(asyncNodes.Select(node => node.Id), Is.EquivalentTo(new[] { 13, 4 }));
            Assert.That(asyncNodes.Select(node => node.Y), Is.All.EqualTo(-2.25d));
            string[] expected = ["GetNoOfSelectedNodes", "GetSelectedNodes", "GetNoOfSelectedNodes",
                "GetNodeCoordinates:13", "GetNodeCoordinates:4"];
            Assert.That(native.Calls, Is.EqualTo(expected.Concat(expected)));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void LiveBeamMethodsShareHydratedEndpointsOnTheOwnerThread()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            var beams = geometry.GetSelectedEntities<Beam>().ToDictionary(beam => beam.Id);
            var asyncBeams = Completed(geometry.GetSelectedEntitiesAsync<Beam>(nThreads: 512))
                .ToDictionary(beam => beam.Id);

            Assert.That(beams.Keys, Is.EquivalentTo(new[] { 42, 43 }));
            Assert.That(beams[42].StartNode.Id, Is.EqualTo(11));
            Assert.That(beams[42].EndNode, Is.SameAs(beams[43].StartNode));
            Assert.That(asyncBeams.Keys, Is.EquivalentTo(new[] { 42, 43 }));
            Assert.That(asyncBeams[42].EndNode, Is.SameAs(asyncBeams[43].StartNode));
            Assert.That(asyncBeams[43].EndNode.X, Is.EqualTo(13d));
            Assert.That(native.Calls.Count(call => call == "GetNodeCoordinates:12"), Is.EqualTo(2));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void LivePlateMethodsShareHydratedCornersAndRetainTheFourthSlot()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            var plates = geometry.GetSelectedEntities<Plate>().ToDictionary(plate => plate.Id);
            var asyncPlates = Completed(geometry.GetSelectedEntitiesAsync<Plate>(nThreads: 3))
                .ToDictionary(plate => plate.Id);

            Assert.That(plates.Keys, Is.EquivalentTo(new[] { 7, 8 }));
            Assert.That(plates[7].D, Is.SameAs(plates[7].A));
            Assert.That(plates[8].D, Is.Null);
            Assert.That(asyncPlates.Keys, Is.EquivalentTo(new[] { 7, 8 }));
            Assert.That(asyncPlates[7].B, Is.SameAs(asyncPlates[8].A));
            Assert.That(asyncPlates[8].C.Id, Is.EqualTo(14));
            Assert.That(native.Calls.Count(call => call == "GetNodeCoordinates:12"), Is.EqualTo(2));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void SuppliedNodeSelectionKeepsFirstReferenceAndMissingMarker()
        {
            var native = new GeometryInventoryNative { Ids = new[] { 12, 13 } };
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var supplied = new Node(12, 800, 0, 0);
            int enumerations = 0;

            var nodes = wrapper.Geometry.GetSelectedEntities<Node>(fromModelNodes: SuppliedNodes());

            Assert.That(nodes.Count, Is.EqualTo(2));
            Assert.That(nodes.Single(node => node is not null), Is.SameAs(supplied));
            Assert.That(nodes.Contains(null), Is.True);
            Assert.That(enumerations, Is.EqualTo(1));
            Assert.That(native.Calls, Is.EqualTo(new[]
                { "GetNoOfSelectedNodes", "GetSelectedNodes", "GetNoOfSelectedNodes" }));

            IEnumerable<Node> SuppliedNodes()
            {
                enumerations++;
                yield return supplied;
                yield return new Node(12, 900, 0, 0);
            }
        }

        [Test]
        public void SuppliedBeamAndPlateSelectionPreserveFirstReferenceWithoutCoordinateReads()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var supplied = new Node(12, 800, 0, 0);
            int enumerations = 0;

            var beams = geometry.GetSelectedEntities<Beam>(fromModelNodes: SuppliedNodes()).ToDictionary(beam => beam.Id);
            Assert.That(enumerations, Is.EqualTo(1));
            var plates = geometry.GetSelectedEntities<Plate>(fromModelNodes: SuppliedNodes()).ToDictionary(plate => plate.Id);
            Assert.That(enumerations, Is.EqualTo(2));

            Assert.That(beams[42].StartNode, Is.Null);
            Assert.That(beams[42].EndNode, Is.SameAs(supplied));
            Assert.That(beams[43].StartNode, Is.SameAs(supplied));
            Assert.That(plates[7].B, Is.SameAs(supplied));
            Assert.That(plates[8].A, Is.SameAs(supplied));
            Assert.That(plates[8].C, Is.Null);
            Assert.That(native.Calls.Any(call => call.StartsWith("GetNodeCoordinates:", StringComparison.Ordinal)), Is.False);

            IEnumerable<Node> SuppliedNodes()
            {
                enumerations++;
                yield return supplied;
                yield return new Node(12, 900, 0, 0);
            }
        }

        [Test]
        public void EmptySelectionNeverReadsTheListOrEnumeratesSuppliedNodes()
        {
            var native = new GeometryInventoryNative { Ids = Array.Empty<int>() };
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var geometry = wrapper.Geometry;
            var forbiddenNodes = Enumerable.Repeat(0, 1)
                .Select<int, Node>(_ => throw new AssertionException("Empty selection inspected supplied nodes."));

            Assert.That(geometry.GetSelectedEntitiesIds<Node>(), Is.Empty);
            Assert.That(Completed(geometry.GetSelectedEntitiesIdsAsync<Node>()), Is.Empty);
            Assert.That(geometry.GetSelectedEntities<Node>(), Is.Empty);
            Assert.That(geometry.GetSelectedEntities<Node>(forbiddenNodes), Is.Empty);
            Assert.That(Completed(geometry.GetSelectedEntitiesAsync<Node>(nThreads: 4)), Is.Empty);
            Assert.That(native.Calls, Is.EqualTo(Enumerable.Repeat("GetNoOfSelectedNodes", 5)));
        }

        [Test]
        public void UnsupportedEntityTypeFailsBeforeDispatchAndEnumeration()
        {
            var native = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var geometry = wrapper.Geometry;
            var forbiddenNodes = Enumerable.Repeat(0, 1)
                .Select<int, Node>(_ => throw new AssertionException("Unsupported query inspected supplied nodes."));

            Assert.Throws<NotSupportedException>(() => geometry.GetSelectedEntitiesIds<Member>());
            Assert.Throws<NotSupportedException>(() => geometry.GetSelectedEntities<Member>());
            Assert.Throws<NotSupportedException>(() => geometry.GetSelectedEntities<Member>(forbiddenNodes));
            Fault<NotSupportedException>(geometry.GetSelectedEntitiesIdsAsync<Member>());
            Fault<NotSupportedException>(geometry.GetSelectedEntitiesAsync<Member>(nThreads: 4));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void NullSuppliedSequenceIsRejectedBeforeDispatch()
        {
            var native = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var geometry = wrapper.Geometry;

            Assert.That(Assert.Throws<ArgumentNullException>(() => geometry.GetSelectedEntities<Node>(fromModelNodes: null))
                .ParamName, Is.EqualTo("fromModelNodes"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => geometry.GetSelectedEntities<Beam>(fromModelNodes: null))
                .ParamName, Is.EqualTo("fromModelNodes"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => geometry.GetSelectedEntities<Plate>(fromModelNodes: null))
                .ParamName, Is.EqualTo("fromModelNodes"));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(513)]
        [TestCase(int.MaxValue)]
        public void InvalidThreadCountFaultsBeforeDispatch(int count)
        {
            var native = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));

            var error = Fault<ArgumentOutOfRangeException>(wrapper.Geometry.GetSelectedEntitiesAsync<Beam>(nThreads: count));

            Assert.That(error.ParamName, Is.EqualTo("nThreads"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void IdTaskPreservesOriginalNativeTransportFailure()
        {
            var native = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var failure = new COMException("Selection read failed.", unchecked((int)0x800706BA));
            native.OnCall = call => { if (call == "GetSelectedPlates") throw failure; };

            var error = Fault<COMException>(wrapper.Geometry.GetSelectedEntitiesIdsAsync<Plate>());

            Assert.That(error, Is.SameAs(failure));
            Assert.That(error.HResult, Is.EqualTo(failure.HResult));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetNoOfSelectedPlates", "GetSelectedPlates" }));
        }

        [Test]
        public void EntityTaskPreservesOriginalNativeTransportFailureDuringHydration()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var failure = new COMException("Member read failed.", unchecked((int)0x800706BA));
            native.OnCall = call => { if (call == "GetMemberIncidence:43") throw failure; };

            var error = Fault<COMException>(wrapper.Geometry.GetSelectedEntitiesAsync<Beam>(nThreads: 2));

            Assert.That(error, Is.SameAs(failure));
            Assert.That(error.HResult, Is.EqualTo(failure.HResult));
            Assert.That(native.Calls.Last(), Is.EqualTo("GetMemberIncidence:43"));
        }

        [Test]
        public void GenericTasksFaultForWrongThreadAndStaleAdapterBeforeDispatch()
        {
            var native = new GeometryInventoryNative();
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));
            var geometry = wrapper.Geometry;

            var wrongThread = Task.Run(() => geometry.GetSelectedEntitiesAsync<Node>(nThreads: 2).Exception?.InnerException)
                .GetAwaiter().GetResult();
            Assert.That(wrongThread, Is.TypeOf<InvalidOperationException>());

            wrapper.RefreshComObjects();
            Fault<InvalidOperationException>(geometry.GetSelectedEntitiesIdsAsync<Node>());
            Fault<InvalidOperationException>(geometry.GetSelectedEntitiesAsync<Node>(nThreads: 2));
            Assert.That(native.Calls, Is.Empty);
        }

        private static void AssertIdReads<T>(IOSGeometry geometry, GeometryInventoryNative native, string family)
            where T : class, IEntity
        {
            native.Calls.Clear();
            int[] expectedIds = [29, 3, 17];
            Assert.That(geometry.GetSelectedEntitiesIds<T>(), Is.EquivalentTo(expectedIds));
            Assert.That(Completed(geometry.GetSelectedEntitiesIdsAsync<T>()), Is.EquivalentTo(expectedIds));
            string count = "GetNoOfSelected" + family;
            string list = "GetSelected" + family;
            Assert.That(native.Calls, Is.EqualTo(new[] { count, list, count, count, list, count }));
        }

        private static T Completed<T>(Task<T> task)
        {
            Assert.That(task.Status, Is.EqualTo(TaskStatus.RanToCompletion));
            return task.GetAwaiter().GetResult();
        }

        private static TException Fault<TException>(Task task) where TException : Exception
        {
            Assert.That(task.IsFaulted, Is.True);
            return Assert.Throws<TException>(() => task.GetAwaiter().GetResult());
        }
    }
}
