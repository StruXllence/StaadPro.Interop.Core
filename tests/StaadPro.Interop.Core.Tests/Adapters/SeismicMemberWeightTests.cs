using System;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Loads.Seismic;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class SeismicMemberWeightTests
    {
        [Test]
        public void ConcentratedOffsetAndWallPairsUseTheDocumentedNativeCalls() =>
            SingleLoadAssignmentFixture.VerifyConcentratedSeismicMemberWeightAndWallArea();

        [Test]
        public void ConcentratedWeightValidatesItsPublicDistanceParameter()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Load.AddSeismicDefMemberConcentratedWeight(weight: 6.0, distance: double.NaN,
                    memberIds: new[] { 21 })).ParamName, Is.EqualTo("distance"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void WallAreaValidatesThePairsBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            Assert.That(load.AddSeismicDefWallArea(15, "X", Array.Empty<double>()), Is.Zero);
            Assert.That(Assert.Throws<ArgumentException>(() =>
                load.AddSeismicDefWallArea(15, "X", new[] { 3.0 })).ParamName, Is.EqualTo("dimensions"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefWallArea(15, "Z", new[] { 3.0, double.NaN })).ParamName, Is.EqualTo("dimensions"));
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.AddSeismicDefWallArea(15, " ", new[] { 3.0, 0.20 })).ParamName, Is.EqualTo("direction"));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(true, 0)]
        [TestCase(false, -1)]
        [TestCase(-8038, -8038)]
        public void WallAreaPreservesStatusAndSuppliedCode(object reply, int expected)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(wrapper.Load.AddSeismicDefWallArea(12, "X", new[] { 3.0, 0.20 }), Is.EqualTo(expected));
            Assert.That(native.SeismicWallType, Is.EqualTo(12));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        [Test]
        public void BeamSelectionAndUniformDefaultsUseTheNativeMemberCall() =>
            SingleLoadAssignmentFixture.VerifyBeamAndUniformSeismicMemberWeights();

        [Test]
        public void BeamAndUniformOverloadsAcceptEmptySelections()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(wrapper.Load.AddSeismicDefMemberWeight(0, SeismicMemberLoadType.Uniform, 2, 0, 0,
                members: Array.Empty<Beam>()), Is.True);
            Assert.That(wrapper.Load.AddSeismicDefMemberUniformWeight(2, Array.Empty<int>()), Is.True);
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void RejectsInvalidBeamSelectionsBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            const SeismicMemberLoadType uniform = SeismicMemberLoadType.Uniform;
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.AddSeismicDefMemberWeight(0, uniform, 2, 0, 0, members: null)).ParamName, Is.EqualTo("members"));
            Assert.That(Assert.Throws<ArgumentException>(() =>
                load.AddSeismicDefMemberWeight(0, uniform, 2, 0, 0, new Beam[] { null })).ParamName, Is.EqualTo("members"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefMemberWeight(0, uniform, 2, 0, 0, new[] { new Beam { Id = 0 } })).ParamName, Is.EqualTo("members"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void PreservesTheEmptySelectionAsANoOp()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(wrapper.Load.AddSeismicDefMemberWeight(0, SeismicMemberLoadType.Uniform, 2, 0, 0,
                Array.Empty<int>()), Is.True);
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void InvalidInputsFailBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            var ids = new[] { 21 };
            const SeismicMemberLoadType uniform = SeismicMemberLoadType.Uniform;
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.AddSeismicDefMemberWeight(0, uniform, 1, 0, 0, memberIds: null)).ParamName, Is.EqualTo("memberIds"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefMemberWeight(-1, uniform, 1, 0, 0, ids)).ParamName, Is.EqualTo("seismicCode"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefMemberWeight(0, (SeismicMemberLoadType)3, 1, 0, 0, ids)).ParamName, Is.EqualTo("loadType"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefMemberWeight(0, uniform, double.NaN, 0, 0, ids)).ParamName, Is.EqualTo("weight"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefMemberWeight(0, uniform, 1, double.PositiveInfinity, 0, ids)).ParamName, Is.EqualTo("startDistance"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefMemberWeight(0, uniform, 1, 0, double.NegativeInfinity, ids)).ParamName, Is.EqualTo("endDistance"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefMemberWeight(0, uniform, 1, 0, 0, new[] { 21, 0 })).ParamName, Is.EqualTo("memberIds"));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(0, false)]
        [TestCase((short)1, true)]
        [TestCase((short)-1, true)]
        public void HandlesIntegralBooleanAcknowledgements(object reply, bool expected)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(wrapper.Load.AddSeismicDefMemberWeight(27, SeismicMemberLoadType.Uniform, 2, 0, 0,
                new[] { 21 }), Is.EqualTo(expected));
            Assert.That(native.SeismicMemberCode, Is.EqualTo(27));
            Assert.That(native.Values, Is.EqualTo(new[] { 2.0, 0.0, 0.0 }));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        [TestCase(-100)]
        [TestCase(2)]
        [TestCase("true")]
        public void RejectsUnexpectedMemberWeightAcknowledgements(object reply)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddSeismicDefMemberWeight(
                0, SeismicMemberLoadType.Uniform, 2, 0, 0, new[] { 21 }));
            Assert.That(native.Writes, Is.EqualTo(1));
        }
    }
}
