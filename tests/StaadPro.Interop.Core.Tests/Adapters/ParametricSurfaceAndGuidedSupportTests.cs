using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Support;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class ParametricSurfaceAndGuidedSupportTests
    {
        [TestCase(OneWaySpringBehavior.CompressionOnly, 0)]
        [TestCase(OneWaySpringBehavior.TensionOnly, 1)]
        public void TypedOneWaySpringDispatchesTheSpecifiedBehavior(OneWaySpringBehavior behavior, int mode)
        {
            var native = new OneWaySpringNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), native));
            wrapper.Support.SetOneWaySpring2026(11, GlobalAxis.Y, behavior);

            Assert.That(native.Mode, Is.EqualTo(mode));
            Assert.That(native.Nodes, Is.EqualTo(new[] { 11 }));
            Assert.That(native.Axes, Is.EqualTo(new[] { 0, 1, 0 }));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetSupportInformation", "SetSupportSpringBehavior" }));
        }

        [Test]
        public void TypedOneWaySpringRejectsUndefinedBehaviorBeforeNativeAccess()
        {
            var native = new OneWaySpringNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), native));

            var error = Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Support.SetOneWaySpring2026(11, GlobalAxis.X, (OneWaySpringBehavior)2));

            Assert.That(error.ParamName, Is.EqualTo("behavior"));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(GlobalAxis.X, true, 0)]
        [TestCase(GlobalAxis.Y, false, 1)]
        [TestCase(GlobalAxis.Z, true, 0)]
        public void SetsOneWaySpringWithOneAxisFlagAndTheRequestedNativeMode(GlobalAxis axis, bool compressionOnly, int mode)
        {
            var native = new OneWaySpringNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), native));
            wrapper.Support.SetOneWaySpring2026(11, axis, compressionOnly);

            var flags = new int[3];
            flags[(int)axis] = 1;
            Assert.That(native.Nodes, Is.EqualTo(new[] { 11 }));
            Assert.That(native.Axes, Is.EqualTo(flags));
            Assert.That(native.Mode, Is.EqualTo(mode));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetSupportInformation", "SetSupportSpringBehavior" }));
        }

        [TestCase(25, 1)]
        [TestCase(26, 0)]
        public void RejectsOlderServersBeforeNativeSpringCalls(int major, int revision)
        {
            var native = new OneWaySpringNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), native)
                { Major = major, Revision = revision });
            Assert.Throws<NotSupportedException>(() => wrapper.Support.SetOneWaySpring2026(11, GlobalAxis.X, true));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void ReportsUnavailableSpringSetterOnARecognizedVersion()
        {
            var native = new LinearSpringDefinitionNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), native));
            Assert.Throws<NotSupportedException>(() => wrapper.Support.SetOneWaySpring2026(11, GlobalAxis.X, true));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetSupportInformation" }));
        }

        [Test]
        public void RequiresAQualifiedSpringAndAValidNativeAcknowledgement()
        {
            var native = new OneWaySpringNative { Type = 2 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), native));
            var support = wrapper.Support;
            Assert.Throws<ArgumentOutOfRangeException>(() => support.SetOneWaySpring2026(0, GlobalAxis.X, true));
            Assert.Throws<ArgumentOutOfRangeException>(() => support.SetOneWaySpring2026(11, (GlobalAxis)3, true));
            Assert.Throws<InvalidOperationException>(() => support.SetOneWaySpring2026(11, GlobalAxis.Z, true));
            native.Type = 3;
            native.Stiffnesses[2] = double.NaN;
            Assert.Throws<InvalidOperationException>(() => support.SetOneWaySpring2026(11, GlobalAxis.Z, true));
            Assert.That(native.Calls, Has.No.Member("SetSupportSpringBehavior"));
            native.Reply = false;
            Assert.Throws<InvalidOperationException>(() => support.SetOneWaySpring2026(11, GlobalAxis.X, false));
        }

        [Test]
        public void AssignsALinearSupportAndConfirmsItsDefinitionReference()
        {
            var native = new LinearSupportNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), native));
            var definition = new SlotBaseRestraints(11, SlotDofRestraint.Released, SlotDofRestraint.Spring(35),
                SlotDofRestraint.Fixed, SlotDofRestraint.Released, SlotDofRestraint.Spring(8), SlotDofRestraint.Fixed);

            Assert.That(wrapper.Support.AssignNewLinearSupport(definition), Is.EqualTo(31));
            Assert.Multiple(() =>
            {
                Assert.That(native.Releases, Is.EqualTo(new[] { 1d, 0, 0, 1, 0, 0 }));
                Assert.That(native.Stiffnesses, Is.EqualTo(new[] { 0d, 35, 0, 0, 8, 0 }));
                Assert.That(native.AssignedNodes, Is.EqualTo(new[] { 11 }));
                Assert.That(native.Calls, Is.EqualTo(new[] { "GetSupportType", "CreateSupportFixedBut",
                    "AssignSupportToNode", "GetSupportType", "GetSupportInformationEx" }));
            });
        }

        [Test]
        public void AssignsOnlyTheOpenRestraintsOfASlidingSupport()
        {
            var native = new LinearSupportNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), native));
            var slot = new SlotSupport(SlotBaseRestraints.GuidedPin(11, GlobalAxis.Y), GlobalAxis.Y, null, new SlotEnd(0.02, 100));
            Assert.Throws<ArgumentNullException>(() => wrapper.Support.AssignOpenSlidingSupport(null));
            Assert.That(native.Calls, Is.Empty);

            Assert.That(wrapper.Support.AssignOpenSlidingSupport(slot), Is.EqualTo(31));
            Assert.That(native.Releases, Is.EqualTo(new[] { 0d, 1, 0, 1, 1, 1 }));
            Assert.That(native.Stiffnesses, Is.All.Zero);
            Assert.That(native.AssignedNodes, Is.EqualTo(new[] { 11 }));
        }

        [Test]
        public void RejectsSupportOverwriteAndUnverifiedAssignments()
        {
            var native = new LinearSupportNative { Type = 3 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), native));
            var definition = SlotBaseRestraints.GuidedPin(11, GlobalAxis.X);
            var missing = SlotBaseRestraints.GuidedPin(99, GlobalAxis.X);

            Assert.Throws<InvalidOperationException>(() => wrapper.Support.AssignNewLinearSupport(missing));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => wrapper.Support.AssignNewLinearSupport(definition));
            Assert.That(native.Calls, Is.EqualTo(new[] { "GetSupportType" }));

            native.Type = 0;
            native.AssignReply = false;
            Assert.Throws<InvalidOperationException>(() => wrapper.Support.AssignNewLinearSupport(definition));
            Assert.That(native.Calls, Has.No.Member("GetSupportInformationEx"));

            native.AssignReply = 0;
            native.ReadBackReference = 30;
            Assert.Throws<InvalidOperationException>(() => wrapper.Support.AssignNewLinearSupport(definition));
        }
        [TestCase(0, 1, ParametricSurfaceCommitStatus.AdditionRejected, 1)]
        [TestCase(1, 0, ParametricSurfaceCommitStatus.MeshCommitRejected, 2)]
        [TestCase(true, true, ParametricSurfaceCommitStatus.Committed, 2)]
        public void CombinedOperationReportsStageAndUsesOneOwningThread(object addition, object commit,
            ParametricSurfaceCommitStatus expected, int callCount)
        {
            var native = new GeometrySelectedEntityNative { AdditionReply = addition, CommitReply = commit };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(wrapper.Geometry.AddAndCommitParametricSurfaceToModel(0), Is.EqualTo(expected));
            Assert.That(native.Calls, Is.EqualTo(callCount == 1
                ? new[] { "AddParametricSurfaceToModel:0" }
                : new[] { "AddParametricSurfaceToModel:0", "CommitParametricSurfaceMesh:0" }));
            Assert.That(native.Threads, Is.All.EqualTo(Environment.CurrentManagedThreadId));
        }

        [Test]
        public void IndividualOperationsPreserveStatusesAndDispatchIndependently()
        {
            var native = new GeometrySelectedEntityNative { AdditionReply = 1L, CommitReply = false, RemovalReply = (short)0 };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(wrapper.Geometry.AddParametricSurfaceToModel(3), Is.True);
            Assert.That(wrapper.Geometry.CommitParametricSurfaceMesh(3), Is.False);
            Assert.That(wrapper.Geometry.RemoveParametricSurfaceMesh(3), Is.False);
            Assert.That(native.Calls, Is.EqualTo(new[]
            {
                "AddParametricSurfaceToModel:3", "CommitParametricSurfaceMesh:3", "RemoveParametricSurfaceMesh:3"
            }));
        }

        [Test]
        public void NegativeIdAndWrongThreadAreRejectedBeforeOpenStaad()
        {
            var native = new GeometrySelectedEntityNative();
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
            var geometry = wrapper.Geometry;

            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.AddAndCommitParametricSurfaceToModel(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.AddParametricSurfaceToModel(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.CommitParametricSurfaceMesh(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => geometry.RemoveParametricSurfaceMesh(-1));
            Assert.Throws<InvalidOperationException>(() => Task.Run(() => geometry.AddAndCommitParametricSurfaceToModel(0)).GetAwaiter().GetResult());
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(null)]
        [TestCase(2)]
        [TestCase("1")]
        public void InvalidAdditionStatusNeverDispatchesCommit(object status)
        {
            var native = new GeometrySelectedEntityNative { AdditionReply = status };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Geometry.AddAndCommitParametricSurfaceToModel(0));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddParametricSurfaceToModel:0" }));
        }

        [Test]
        public void CommitTransportFailurePropagatesWithoutRetry()
        {
            var transport = new COMException("The model disconnected.", unchecked((int)0x80010108));
            var native = new GeometrySelectedEntityNative
            {
                OnCall = method =>
                {
                    if (method == "CommitParametricSurfaceMesh:7") throw transport;
                }
            };
            using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));

            Assert.That(Assert.Throws<COMException>(() => wrapper.Geometry.AddAndCommitParametricSurfaceToModel(7)),
                Is.SameAs(transport));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddParametricSurfaceToModel:7", "CommitParametricSurfaceMesh:7" }));
        }

        [TestCase(GlobalAxis.X, "FX")]
        [TestCase(GlobalAxis.Y, "FY")]
        [TestCase(GlobalAxis.Z, "FZ")]
        [SetCulture("fr-FR")]
        public void GuidedPinReleasesOnlyTheSlidingTranslationAndThreeRotations(GlobalAxis axis, string release)
        {
            Assert.That(GuidedSupportCommands.FormatGuidedPin(int.MaxValue, axis),
                Is.EqualTo("2147483647 FIXED BUT " + release + " MX MY MZ"));
        }

        [Test]
        public void GuidedPinRejectsNonpositiveIdsAndUnknownAxes()
        {
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => GuidedSupportCommands.FormatGuidedPin(0, GlobalAxis.X)).ParamName,
                Is.EqualTo("nodeId"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => GuidedSupportCommands.FormatGuidedPin(17, (GlobalAxis)3)).ParamName,
                Is.EqualTo("slidingAxis"));
        }
    }
}
