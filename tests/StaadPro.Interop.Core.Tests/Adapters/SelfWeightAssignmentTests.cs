using System;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class SelfWeightAssignmentTests
    {
        [Test]
        public void ThreadCountUsesOnePrimaryCaseAssignmentWithTheSuppliedSelection() =>
            SingleLoadAssignmentFixture.VerifySelfWeightWithThreadCount();

        [Test]
        public void ThreadCountRejectsNonpositiveValuesAndSkipsAbsentSelections()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => load.AddSelfweightInXYZTo(7, [21], 0)).ParamName,
                Is.EqualTo("nThreads"));
            Assert.That(load.AddSelfweightInXYZTo(7, null, 2), Is.SameAs(load));
            Assert.That(load.AddSelfweightInXYZTo(7, [], 2), Is.SameAs(load));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void AssignsOnlySelectedEntitiesInTheRequestedCaseFamily() => SingleLoadAssignmentFixture.VerifySelectedSelfWeight();

        [Test]
        public void ValidatesTheEntireSelectionBeforeNativeActivation()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;

            Assert.That(load.AddSelfweightInXYZTo(7, LoadCaseType.PrimaryLoad, []), Is.SameAs(load));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddSelfweightInXYZTo(0, LoadCaseType.PrimaryLoad, [1]));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddSelfweightInXYZTo(7, LoadCaseType.PrimaryLoad, [1, 0]));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddSelfweightInXYZTo(7, LoadCaseType.PrimaryLoad, [1], (SelfWeightDirection)0));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddSelfweightInXYZTo(7, LoadCaseType.PrimaryLoad, [1], factor: double.NaN));
            Assert.Throws<ArgumentNullException>(() => load.AddSelfweightInXYZTo(7, LoadCaseType.PrimaryLoad, null));
            Assert.Throws<NotSupportedException>(() => load.AddSelfweightInXYZTo(7, (LoadCaseType)99, [1]));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(false, null)]
        [TestCase("1", null)]
        [TestCase(true, 99)]
        public void ReportsAnUnconfirmedWriteWithoutRepeatingIt(object reply, int? switchTo)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply, SwitchAfterWrite = switchTo };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddSelfweightInXYZTo(7, LoadCaseType.PrimaryLoad, [21]));
            Assert.That(native.Writes, Is.EqualTo(1));
        }
    }
}
