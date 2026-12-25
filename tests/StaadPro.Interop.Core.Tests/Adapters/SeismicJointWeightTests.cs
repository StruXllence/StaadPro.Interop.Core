using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class SeismicJointWeightTests
    {
        [Test]
        public void PreservesNativeArgumentTypesOrderAndCallerThread() =>
            SingleLoadAssignmentFixture.VerifySeismicJointWeight();

        [Test]
        public void SingleNodeWeightUsesTheSameNativeContract()
        {
            SingleLoadAssignmentFixture.VerifySingleJointAndMemberSeismicWeights();

            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Load.AddSeismicDefJointWeight(1.0, nodeId: 0)).ParamName, Is.EqualTo("nodeId"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void EmptySelectionsDoNotDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(wrapper.Load.AddSeismicDefJointWeight(2.5, Array.Empty<int>()), Is.Zero);
            Assert.That(wrapper.Load.AddSeismicDefJointWeight(2.5, Array.Empty<Node>()), Is.Zero);
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void RejectsMalformedSelectionsAndNonfiniteWeightBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.AddSeismicDefJointWeight(2.5, (IEnumerable<int>)null)).ParamName, Is.EqualTo("nodeIds"));
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.AddSeismicDefJointWeight(2.5, (IEnumerable<Node>)null)).ParamName, Is.EqualTo("nodes"));
            Assert.That(Assert.Throws<ArgumentException>(() =>
                load.AddSeismicDefJointWeight(2.5, new Node[] { null })).ParamName, Is.EqualTo("nodes"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefJointWeight(2.5, new[] { 10, 0 })).ParamName, Is.EqualTo("nodeIds"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSeismicDefJointWeight(2.5, new[] { new Node { Id = -1 } })).ParamName, Is.EqualTo("nodes"));
            foreach (double invalid in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    load.AddSeismicDefJointWeight(invalid, new[] { 10 })).ParamName, Is.EqualTo("weight"));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(0, 0)]
        [TestCase(-100, -100)]
        [TestCase(-106, -106)]
        [TestCase(-113, -113)]
        [TestCase(-2006, -2006)]
        [TestCase(true, 0)]
        [TestCase(false, -1)]
        public void PreservesIntegerStatusesAndMapsBooleanAcknowledgements(object nativeStatus, int expected)
        {
            var native = new SingleLoadAssignmentNative { Reply = nativeStatus };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(wrapper.Load.AddSeismicDefJointWeight(1.0, new[] { 10 }), Is.EqualTo(expected));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        [TestCase("-1")]
        [TestCase(0.0)]
        [TestCase(long.MaxValue)]
        public void RejectsMalformedStatusWithoutRetry(object nativeStatus)
        {
            var native = new SingleLoadAssignmentNative { Reply = nativeStatus };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddSeismicDefJointWeight(1.0, new[] { 10 }));
            Assert.That(native.Writes, Is.EqualTo(1));
        }
    }
}
