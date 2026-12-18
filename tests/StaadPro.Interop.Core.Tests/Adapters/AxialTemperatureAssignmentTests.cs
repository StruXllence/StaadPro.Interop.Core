using System;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class AxialTemperatureAssignmentTests
    {
        [Test]
        public void AssignsUniformTemperatureToTheSelectedPrimaryAndReferenceCases() =>
            SingleLoadAssignmentFixture.VerifyAxialTemperature();

        [Test]
        public void ThreadCountTemperatureAndSettlementKeepTheOwningComThread() =>
            SingleLoadAssignmentFixture.VerifyThreadCountTemperatureAndSupportSettlement();

        [TestCase(0)]
        [TestCase(-1)]
        public void RejectsANonpositiveTemperatureThreadCountBeforeActivation(int nThreads)
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            var error = Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Load.AddAxialThermalGradientTo(7, [21], 3, nThreads));
            Assert.That(error.ParamName, Is.EqualTo(nameof(nThreads)));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void EmptyThreadCountTemperatureSelectionLeavesTheActiveCaseAlone()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.That(wrapper.Load.AddAxialThermalGradientTo(7, [], 0, 4), Is.SameAs(wrapper.Load));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void ValidatesBothTemperatureOverloadsBeforeActivation()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;

            Assert.That(load.AddAxialThermalGradientTo(7, [], 0), Is.SameAs(load));
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.AddAxialThermalGradientTo(null, [21], 3)).ParamName,
                Is.EqualTo("loadCase"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.AddAxialThermalGradientTo(7, null, 3)).ParamName,
                Is.EqualTo("entities"));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddAxialThermalGradientTo(0, [21], 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddAxialThermalGradientTo(7, [21, 0], 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddAxialThermalGradientTo(7, [21], double.NaN));
            Assert.Throws<NotSupportedException>(() =>
                load.AddAxialThermalGradientTo(new LoadCase(7, "Combination", (LoadCaseType)99), [21], 3));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void RejectsAnAbsentTemperatureLoadCaseBeforeWriting()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddAxialThermalGradientTo(99, [21], 3));
            Assert.That(native.Writes, Is.Zero);
        }

        [TestCase(-1, null)]
        [TestCase(false, null)]
        [TestCase(0, 8)]
        public void ReportsAnUnconfirmedTemperatureAssignmentWithoutRetry(object reply, int? switchTo)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply, SwitchAfterWrite = switchTo };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddAxialThermalGradientTo(7, [21], -12.5));
            Assert.That(native.Writes, Is.EqualTo(1));
        }
    }
}
