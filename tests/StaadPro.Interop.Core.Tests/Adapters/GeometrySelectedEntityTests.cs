using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class GeometrySelectedEntityTests
    {
        [Test]
        public void LiveMembersHydrateSharedNodesOnceAndKeepNativeEndpointOrder()
        {
            var native = new GeometrySelectedEntityNative();
            native.BeamIncidence[42] = [12, 11];
            native.SelectedBeamIds = [43, 42];
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var members = wrapper.Geometry.GetSelectedBeamsExt().ToDictionary(beam => beam.Id);

            Assert.That(members.Keys, Is.EquivalentTo(new[] { 42, 43 }));
            Assert.That(members[42].StartNode.Id, Is.EqualTo(12));
            Assert.That(members[42].EndNode.Id, Is.EqualTo(11));
            Assert.That(members[43].EndNode.X, Is.EqualTo(13d));
            Assert.That(members[42].StartNode, Is.SameAs(members[43].StartNode));
            Assert.That(native.Calls.Take(3), Is.EqualTo(new[]
                { "GetNoOfSelectedBeams", "GetSelectedBeams", "GetNoOfSelectedBeams" }));
            Assert.That(native.Calls.Where(call => call.StartsWith("GetMemberIncidence:", StringComparison.Ordinal)),
                Is.EqualTo(new[] { "GetMemberIncidence:43", "GetMemberIncidence:42" }));
            Assert.That(CoordinateCalls(native), Is.EquivalentTo(new[]
                { "GetNodeCoordinates:11", "GetNodeCoordinates:12", "GetNodeCoordinates:13" }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));

            var next = wrapper.Geometry.GetSelectedBeamsExt().Single(beam => beam.Id == 42);
            Assert.That(next.StartNode, Is.Not.SameAs(members[42].StartNode));
        }

        [Test]
        public void LivePlatesHydrateSharedNodesOnceAndKeepFourthSlotSemantics()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var plates = wrapper.Geometry.GetSelectedPlatesExt().ToDictionary(plate => plate.Id);

            Assert.That(plates.Keys, Is.EquivalentTo(new[] { 7, 8 }));
            Assert.That(new[] { plates[7].A.Id, plates[7].B.Id, plates[7].C.Id }, Is.EqualTo(new[] { 11, 12, 13 }));
            Assert.That(new[] { plates[8].A.Id, plates[8].B.Id, plates[8].C.Id }, Is.EqualTo(new[] { 12, 13, 14 }));
            Assert.That(plates[7].D, Is.SameAs(plates[7].A));
            Assert.That(plates[8].D, Is.Null);
            Assert.That(plates[8].A, Is.SameAs(plates[7].B));
            Assert.That(plates[8].B, Is.SameAs(plates[7].C));
            Assert.That(plates[8].C.Z, Is.EqualTo(3d));
            Assert.That(native.Calls.Take(3), Is.EqualTo(new[]
                { "GetNoOfSelectedPlates", "GetSelectedPlates", "GetNoOfSelectedPlates" }));
            Assert.That(CoordinateCalls(native), Is.EquivalentTo(new[]
                { "GetNodeCoordinates:11", "GetNodeCoordinates:12", "GetNodeCoordinates:13", "GetNodeCoordinates:14" }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void SuppliedProjectionCapturesAllIncidenceThenEnumeratesOnceWithoutCoordinates(bool plates)
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var first = new Node(12, 125, 7, 9);
            var third = new Node(13, 895, 10, 20);
            int enumerations = 0;

            IEnumerable<Node> Nodes()
            {
                Assert.That(++enumerations, Is.EqualTo(1));
                string prefix = plates ? "GetPlateIncidence:" : "GetMemberIncidence:";
                Assert.That(native.Calls.Count(call => call.StartsWith(prefix, StringComparison.Ordinal)), Is.EqualTo(2));
                yield return first;
                yield return new Node(12, -50, 0, 0);
                yield return new Node(0, 100, 0, 0);
                yield return third;
            }

            if (plates)
            {
                var result = wrapper.Geometry.GetSelectedPlatesExt(fromModelNodes: Nodes()).ToDictionary(plate => plate.Id);
                Assert.That(result.Keys, Is.EquivalentTo(new[] { 7, 8 }));
                Assert.That(result[7].A, Is.Null);
                Assert.That(result[7].B, Is.SameAs(first));
                Assert.That(result[7].C, Is.SameAs(third));
                Assert.That(result[7].D, Is.Null);
                Assert.That(result[8].A, Is.SameAs(first));
                Assert.That(result[8].C, Is.Null);
                Assert.That(result[8].D, Is.Null);
            }
            else
            {
                var result = wrapper.Geometry.GetSelectedBeamsExt(fromModelNodes: Nodes()).ToDictionary(beam => beam.Id);
                Assert.That(result.Keys, Is.EquivalentTo(new[] { 42, 43 }));
                Assert.That(result[42].StartNode, Is.Null);
                Assert.That(result[42].EndNode, Is.SameAs(first));
                Assert.That(result[43].StartNode, Is.SameAs(first));
                Assert.That(result[43].EndNode, Is.SameAs(third));
            }

            Assert.That(enumerations, Is.EqualTo(1));
            Assert.That(CoordinateCalls(native), Is.Empty);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void SuppliedProjectionStopsAfterTheLastRequiredNode(bool plates)
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            IEnumerable<Node> Nodes()
            {
                yield return new Node(13, 0, 0, 0);
                yield return new Node(12, 0, 0, 0);
                yield return new Node(11, 0, 0, 0);
                if (plates)
                    yield return new Node(14, 0, 0, 0);
                throw new AssertionException("All incident IDs are already represented.");
            }

            int count = plates
                ? wrapper.Geometry.GetSelectedPlatesExt(fromModelNodes: Nodes()).Count
                : wrapper.Geometry.GetSelectedBeamsExt(fromModelNodes: Nodes()).Count;

            Assert.That(count, Is.EqualTo(2));
            Assert.That(CoordinateCalls(native), Is.Empty);
        }

        [Test]
        public void EmptySelectionSkipsListsIncidenceCoordinatesAndSuppliedEnumeration()
        {
            var native = new GeometrySelectedEntityNative { SelectedBeamIds = [], SelectedPlateIds = [] };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(wrapper.Geometry.GetSelectedBeamsExt(), Is.Empty);
            Assert.That(wrapper.Geometry.GetSelectedBeamsExt(fromModelNodes: ForbiddenNodes()), Is.Empty);
            Assert.That(wrapper.Geometry.GetSelectedPlatesExt(), Is.Empty);
            Assert.That(wrapper.Geometry.GetSelectedPlatesExt(fromModelNodes: ForbiddenNodes()), Is.Empty);
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetNoOfSelectedBeams", "GetNoOfSelectedBeams",
                "GetNoOfSelectedPlates", "GetNoOfSelectedPlates" }));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void MalformedOrChangedSelectionFailsBeforeIncidence(bool plates, bool changesCount)
        {
            var native = new GeometrySelectedEntityNative();
            if (changesCount)
            {
                native.CountReplies.Enqueue(2);
                native.CountReplies.Enqueue(1);
            }
            else if (plates)
            {
                native.SelectedPlateIds = [7, 7];
            }
            else
            {
                native.SelectedBeamIds = [42, 42];
            }
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.Throws<InvalidOperationException>(() =>
            {
                if (plates) wrapper.Geometry.GetSelectedPlatesExt();
                else wrapper.Geometry.GetSelectedBeamsExt();
            });

            Assert.That(native.Calls.Any(call => call.Contains("Incidence:")), Is.False);
            Assert.That(CoordinateCalls(native), Is.Empty);
        }

        [TestCase(false, -3001)]
        [TestCase(true, -4001)]
        public void FailingLaterIncidenceAbortsBeforeSuppliedEnumeration(bool plates, int status)
        {
            var native = new GeometrySelectedEntityNative();
            native.IncidenceStatus[plates ? 8 : 43] = status;
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            var exception = Assert.Throws<InvalidOperationException>(() =>
            {
                if (plates) wrapper.Geometry.GetSelectedPlatesExt(fromModelNodes: ForbiddenNodes());
                else wrapper.Geometry.GetSelectedBeamsExt(fromModelNodes: ForbiddenNodes());
            });

            Assert.That(exception.Message, Does.Contain(status.ToString()));
            Assert.That(native.Calls.Last(), Is.EqualTo(plates ? "GetPlateIncidence:8" : "GetMemberIncidence:43"));
            Assert.That(CoordinateCalls(native), Is.Empty);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void UnwrittenCoordinatesFailLiveHydration(bool plates)
        {
            var native = new GeometrySelectedEntityNative { IncompleteNodeId = plates ? 14 : 13 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.Throws<InvalidOperationException>(() =>
            {
                if (plates) wrapper.Geometry.GetSelectedPlatesExt();
                else wrapper.Geometry.GetSelectedBeamsExt();
            });

            Assert.That(CoordinateCalls(native), Does.Contain(plates ? "GetNodeCoordinates:14" : "GetNodeCoordinates:13"));
        }

        [Test]
        public void SuppliedSequencesAreRequiredBeforeDispatchAndRejectInspectedNullNodes()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(Assert.Throws<ArgumentNullException>(() => wrapper.Geometry.GetSelectedBeamsExt((IEnumerable<Node>)null))
                .ParamName, Is.EqualTo("fromModelNodes"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => wrapper.Geometry.GetSelectedPlatesExt(fromModelNodes: null))
                .ParamName, Is.EqualTo("fromModelNodes"));
            Assert.That(native.Calls, Is.Empty);

            Assert.That(Assert.Throws<ArgumentException>(() => wrapper.Geometry.GetSelectedPlatesExt(fromModelNodes: new Node[] { null }))
                .ParamName, Is.EqualTo("fromModelNodes"));
            Assert.That(CoordinateCalls(native), Is.Empty);
        }

        [Test]
        public void DetachedBeamLookupReturnsFirstReferenceWithoutNativeCalls()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var first = new Beam(42, new Node(11, 71, 0, 0), new Node(12, 43, 0, 0));
            int enumerations = 0;

            IEnumerable<Beam> Beams()
            {
                Assert.That(++enumerations, Is.EqualTo(1));
                yield return new Beam { Id = 70 };
                yield return first;
                throw new AssertionException("A first match is already available.");
            }

            Assert.That(wrapper.Geometry.GetBeam(bId: 42, fromModelNodes: Beams()), Is.SameAs(first));
            Assert.That(wrapper.Geometry.GetBeam(bId: 7, fromModelNodes: new[] { first }), Is.Null);
            Assert.That(wrapper.Geometry.GetBeam(bId: 0, fromModelNodes: Beams()), Is.Null);
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Geometry.GetBeam(-1, Beams()))
                .ParamName, Is.EqualTo("bId"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => wrapper.Geometry.GetBeam(42, (IEnumerable<Beam>)null))
                .ParamName, Is.EqualTo("fromModelNodes"));
            Assert.That(enumerations, Is.EqualTo(1));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void ReentrantAndWrongThreadCallsAreRejectedBeforeNativeDispatch()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;
            var wrongThread = Task.Run(() => RecordException(() => geometry.GetSelectedBeamsExt())).GetAwaiter().GetResult();

            Assert.That(wrongThread, Is.TypeOf<InvalidOperationException>());
            Assert.That(native.Calls, Is.Empty);

            native.OnCall = call =>
            {
                if (call == "GetPlateIncidence:7")
                    Assert.Throws<InvalidOperationException>(() => geometry.GetBeam(42, Array.Empty<Beam>()));
            };
            Assert.That(geometry.GetSelectedPlatesExt().Count, Is.EqualTo(2));
            Assert.That(native.Calls.Any(call => call.StartsWith("GetMemberIncidence:", StringComparison.Ordinal)), Is.False);

            wrapper.RefreshComObjects();
            native.Calls.Clear();
            Assert.Throws<InvalidOperationException>(() => geometry.GetSelectedPlatesExt());
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void LaterNativeTransportFailurePreservesOriginalException()
        {
            var native = new GeometrySelectedEntityNative();
            var failure = new COMException("Member read failed.", unchecked((int)0x800706BA));
            native.OnCall = call =>
            {
                if (call == "GetMemberIncidence:43")
                    throw failure;
            };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(Assert.Throws<COMException>(() => wrapper.Geometry.GetSelectedBeamsExt()), Is.SameAs(failure));
            Assert.That(native.Calls.Last(), Is.EqualTo("GetMemberIncidence:43"));
        }

        private static IEnumerable<string> CoordinateCalls(GeometrySelectedEntityNative native) =>
            native.Calls.Where(call => call.StartsWith("GetNodeCoordinates:", StringComparison.Ordinal));

        private static IEnumerable<Node> ForbiddenNodes() =>
            Enumerable.Repeat(0, 1).Select<int, Node>(_ => throw new AssertionException("The supplied sequence was enumerated."));

        private static Exception RecordException(Action action)
        {
            try
            {
                action();
                return null;
            }
            catch (Exception error)
            {
                return error;
            }
        }
    }
}
