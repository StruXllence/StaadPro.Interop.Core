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
    public sealed class GeometryGenericInventoryTests
    {
        [Test]
        public void GenericIdTasksReadOnlyTheRequestedInventory()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            AssertInventory<Node>(wrapper.Geometry, native, native.ModelNodeIds, "GetNodeCount", "GetNodeList");
            AssertInventory<Beam>(wrapper.Geometry, native, native.ModelBeamIds, "GetMemberCount", "GetBeamList");
            AssertInventory<Plate>(wrapper.Geometry, native, native.ModelPlateIds, "GetPlateCount", "GetPlateList");
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void CompleteBeamQueryReadsUnselectedMembersAndSharesNodesUnderOneLease()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            native.OnCall = call =>
            {
                if (call == "GetMemberIncidence:43")
                    Assert.Throws<InvalidOperationException>(() => wrapper.RefreshComObjects());
            };

            var beams = wrapper.Geometry.GetAllEntities<Beam>(nThreads: 512).ToDictionary(beam => beam.Id);

            Assert.That(beams.Keys, Is.EquivalentTo(native.ModelBeamIds));
            Assert.That(beams[42].EndNode, Is.SameAs(beams[43].StartNode));
            Assert.That(beams[43].EndNode, Is.SameAs(beams[44].StartNode));
            Assert.That(beams[44].EndNode.X, Is.EqualTo(15d));
            Assert.That(native.Calls, Is.EqualTo(new[]
            {
                "GetMemberCount", "GetBeamList", "GetMemberCount", "GetMemberIncidence:43",
                "GetMemberIncidence:42", "GetMemberIncidence:44", "GetNodeCoordinates:12",
                "GetNodeCoordinates:13", "GetNodeCoordinates:11", "GetNodeCoordinates:15"
            }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void CompletePlateTaskKeepsIncidenceSlotsAndDetachedNodes()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var plates = Completed(wrapper.Geometry.GetAllEntitiesAsync<Plate>(nThreads: 1))
                .ToDictionary(plate => plate.Id);

            Assert.That(plates.Keys, Is.EquivalentTo(native.ModelPlateIds));
            Assert.That(plates[7].A, Is.SameAs(plates[7].D));
            Assert.That(plates[8].D, Is.Null);
            Assert.That(plates[7].B, Is.SameAs(plates[8].A));
            Assert.That(plates[9].C.Id, Is.EqualTo(15));
            Assert.That(native.Calls.Count(call => call.StartsWith("GetNodeCoordinates:", StringComparison.Ordinal)), Is.EqualTo(5));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void CompleteNodeQueryCapturesFreshCoordinatesForEachCall()
        {
            var native = new GeometryInventoryNative { Ids = new[] { 17 }, Coordinates = [2d, 3d, 4d] };
            using var wrapper = new OpenStaadWrapper(new GeometryInventoryRoot(native));

            var first = wrapper.Geometry.GetAllEntities<Node>(nThreads: 1).Single();
            native.Coordinates[0] = 9d;
            var second = Completed(wrapper.Geometry.GetAllEntitiesAsync<Node>(nThreads: 1)).Single();

            Assert.That(first.Id, Is.EqualTo(17));
            Assert.That(first.X, Is.EqualTo(2d));
            Assert.That(second, Is.Not.SameAs(first));
            Assert.That(second.X, Is.EqualTo(9d));
        }

        [Test]
        public void RequestedBeamIdsAreCapturedOnceWithNoInventoryRead()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            int enumerations = 0;
            bool captured = false;
            native.OnCall = _ => Assert.That(captured, Is.True);

            var beams = Completed(wrapper.Geometry.GetEntitiesAsync<Beam>(entitiesIds: Ids(), nThreads: 3));

            Assert.That(enumerations, Is.EqualTo(1));
            Assert.That(beams.Count, Is.EqualTo(3));
            Assert.That(beams.Contains(null), Is.True);
            var byId = beams.Where(beam => beam != null).ToDictionary(beam => beam.Id);
            Assert.That(byId[42].EndNode, Is.SameAs(byId[43].StartNode));
            Assert.That(native.Calls, Is.EqualTo(new[]
            {
                "GetMemberIncidence:42", "GetMemberIncidence:43", "GetNodeCoordinates:11",
                "GetNodeCoordinates:12", "GetNodeCoordinates:13"
            }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));

            IEnumerable<int> Ids()
            {
                enumerations++;
                yield return 42;
                yield return 0;
                yield return 43;
                yield return 42;
                yield return 0;
                captured = true;
            }
        }

        [Test]
        public void EmptyAndZeroRequestsSkipNativeHydration()
        {
            var native = new GeometrySelectedEntityNative { ModelPlateIds = [] };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.That(geometry.GetEntities<Node>(entitiesIds: [0, 0], nThreads: 1).Single(), Is.Null);
            Assert.That(Completed(geometry.GetEntitiesAsync<Plate>(entitiesIds: [], nThreads: 1)), Is.Empty);
            Assert.That(native.Calls, Is.Empty);
            Assert.That(Completed(geometry.GetAllEntitiesAsync<Plate>(nThreads: 1)), Is.Empty);
            Assert.That(Completed(geometry.GetAllEntitiesIdsAsync<Plate>()), Is.Empty);
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetPlateCount", "GetPlateCount" }));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void InvalidPlateIdRejectsTheWholeRequestBeforeDispatch(int id)
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            int[] ids = [7, id];

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetEntities<Plate>(ids, 1)).ParamName,
                Is.EqualTo("entitiesIds"));
            Assert.That(Fault<ArgumentOutOfRangeException>(geometry.GetEntitiesAsync<Plate>(ids, 1)).ActualValue, Is.EqualTo(id));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(0)]
        [TestCase(513)]
        public void InvalidThreadCountRejectsBothHydrationShapesBeforeDispatch(int threads)
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetAllEntities<Beam>(threads)).ParamName,
                Is.EqualTo("nThreads"));
            Assert.That(Fault<ArgumentOutOfRangeException>(geometry.GetAllEntitiesAsync<Beam>(threads)).ParamName,
                Is.EqualTo("nThreads"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => geometry.GetEntities<Node>([11], threads)).ParamName,
                Is.EqualTo("nThreads"));
            Assert.That(Fault<ArgumentOutOfRangeException>(geometry.GetEntitiesAsync<Node>([11], threads)).ParamName,
                Is.EqualTo("nThreads"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void UnsupportedTypesFailBeforeEnumeratingOrCallingGeometry()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var forbiddenIds = new[] { 1 }.Select<int, int>(_ => throw new AssertionException("Unexpected enumeration."));

            Fault<NotSupportedException>(geometry.GetAllEntitiesIdsAsync<Member>());
            Fault<NotSupportedException>(geometry.GetAllEntitiesAsync<Member>(1));
            Fault<NotSupportedException>(geometry.GetEntitiesAsync<Member>(forbiddenIds, 1));
            Assert.Throws<NotSupportedException>(() => geometry.GetAllEntities<Member>(1));
            Assert.Throws<NotSupportedException>(() => geometry.GetEntities<Member>(forbiddenIds, 1));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void InputFailuresOccurBeforeDispatchAndReleaseTheBinding()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var sequenceFailure = new FormatException("ID enumeration failed.");
            var inputs = new[] { 11, 12 }.Select(id => id == 11 ? id : throw sequenceFailure);

            Assert.That(Fault<ArgumentNullException>(geometry.GetEntitiesAsync<Node>(null, 1)).ParamName,
                Is.EqualTo("entitiesIds"));
            Assert.That(Fault<FormatException>(geometry.GetEntitiesAsync<Node>(inputs, 1)), Is.SameAs(sequenceFailure));
            Assert.That(Assert.Throws<ArgumentException>(() =>
                geometry.GetEntities<Node>(Enumerable.Repeat(11, 1_000_001), 1)).ParamName, Is.EqualTo("entitiesIds"));
            Assert.That(native.Calls, Is.Empty);
            Assert.That(geometry.GetEntities<Node>([11], 1).Single().Id, Is.EqualTo(11));
        }

        [Test]
        public void InventoryCountChangeFaultsBeforeIncidenceReads()
        {
            var native = new GeometrySelectedEntityNative();
            native.CountReplies.Enqueue(native.ModelBeamIds.Length);
            native.CountReplies.Enqueue(native.ModelBeamIds.Length + 1);
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Fault<InvalidOperationException>(wrapper.Geometry.GetAllEntitiesAsync<Beam>(1));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetMemberCount", "GetBeamList", "GetMemberCount" }));
        }

        [Test]
        public void InvalidIncidencePreventsAnyCoordinateReads()
        {
            var native = new GeometrySelectedEntityNative();
            native.IncidenceStatus[43] = -1;
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Fault<InvalidOperationException>(wrapper.Geometry.GetEntitiesAsync<Beam>([42, 43], 1));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetMemberIncidence:42", "GetMemberIncidence:43" }));
        }

        [Test]
        public void NativeTransportFailureIsPreservedAndEmptyRequestsStillCheckBinding()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var oldGeometry = wrapper.Geometry;
            var transportFailure = new COMException("Geometry disconnected.", unchecked((int)0x80010108));
            native.OnCall = _ => throw transportFailure;

            Assert.That(Fault<COMException>(oldGeometry.GetEntitiesAsync<Node>([11], 1)), Is.SameAs(transportFailure));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetNodeCoordinates:11" }));
            native.OnCall = null;
            native.Calls.Clear();
            wrapper.RefreshComObjects();

            Fault<InvalidOperationException>(oldGeometry.GetEntitiesAsync<Beam>([], 1));
            Assert.That(native.Calls, Is.Empty);
        }

        private static void AssertInventory<T>(IOSGeometry geometry, GeometrySelectedEntityNative native,
            int[] ids, string count, string list) where T : class, IEntity
        {
            native.Calls.Clear();
            Assert.That(Completed(geometry.GetAllEntitiesIdsAsync<T>()), Is.EquivalentTo(ids));
            Assert.That(native.Calls, Is.EqualTo(new[] { count, list, count }));
        }

        private static TResult Completed<TResult>(Task<TResult> task)
        {
            Assert.That(task.IsCompletedSuccessfully, Is.True);
            return task.GetAwaiter().GetResult();
        }

        private static TException Fault<TException>(Task task) where TException : Exception
        {
            Assert.That(task.IsFaulted, Is.True);
            return Assert.Throws<TException>(() => task.GetAwaiter().GetResult());
        }
    }
}
