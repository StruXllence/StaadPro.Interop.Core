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
    public sealed class LoadCaseClearingTests
    {
        [Test]
        public void ClearsTheSelectedFamilyWithOneOrderedNativeBatch() =>
            LoadCaseCreationFixture.VerifyClearing();

        [Test]
        public void EmptySelectionSucceedsAndInvalidIdsFailBeforeNativeAccess()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.That(load.ClearPrimaryLoadCases([], isReferenceLoad: false), Is.True);
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.ClearPrimaryLoadCases(null, false)).ParamName,
                Is.EqualTo("lcIds"));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.ClearPrimaryLoadCases([3, 0], false));
            Assert.Throws<ArgumentException>(() => load.ClearPrimaryLoadCases(Enumerable.Repeat(3, 100001), false));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.That(native.Clears, Is.Empty);
        }

        [Test]
        public void PrimaryOnlyOverloadsClearTheSameQualifiedBatch() =>
            LoadCaseCreationFixture.VerifyPrimaryOnlyClearing();

        [Test]
        public void CaseRecordClearingRejectsInvalidRecordsAndSkipsOtherFamilies()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;
            var reference = new LoadCase(3, "Reference", LoadCaseType.ReferenceLoad);

            Assert.That(load.ClearPrimaryLoadCases(new ILoadCase[] { reference }), Is.True);
            Assert.That(load.ClearPrimaryLoadCases(Array.Empty<int>()), Is.True);
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.ClearPrimaryLoadCases((ILoadCase[])null)).ParamName, Is.EqualTo("loadCases"));
            Assert.Throws<ArgumentException>(() => load.ClearPrimaryLoadCases(new ILoadCase[] { new LoadCase(3), null }));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.ClearPrimaryLoadCases(new ILoadCase[] { new LoadCase(0) }));
            Assert.Throws<ArgumentException>(() => load.ClearPrimaryLoadCases(Enumerable.Repeat<ILoadCase>(reference, 100001)));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.That(native.Clears, Is.Empty);
        }

        [Test]
        public void PrimaryOnlyClearingRejectsUnknownIdsBeforeAnyMutation()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.Throws<InvalidOperationException>(() => load.ClearPrimaryLoadCases(new[] { 3, 4 }));
            Assert.Throws<InvalidOperationException>(() => load.ClearPrimaryLoadCases(new ILoadCase[] { new LoadCase(3), new LoadCase(4) }));
            Assert.That(native.Clears, Is.Empty);
            native.ClearReply = false;
            Assert.That(load.ClearPrimaryLoadCases(new[] { 3 }), Is.False);
            Assert.That(native.Clears, Has.Count.EqualTo(1));
        }

        [Test]
        public void ClearsReferenceCasesThroughTheDedicatedNativeCall() =>
            LoadCaseCreationFixture.VerifyReferenceClearing();

        [Test]
        public void ValidatesReferenceSelectionBeforeDispatchAndPreservesNativeFailure()
        {
            var native = new LoadCaseCreationNative { ClearReply = 0 };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.That(wrapper.Load.ClearReferenceLoadCases([]), Is.True);
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.ClearReferenceLoadCases([4, 3]));
            Assert.That(native.DedicatedReferenceClears, Is.Empty);
            Assert.That(wrapper.Load.ClearReferenceLoadCases([4]), Is.False);
            Assert.That(native.DedicatedReferenceClears, Has.Count.EqualTo(1));
            Assert.That(native.Clears, Is.Empty);
        }

        [TestCase(3, 4, false)]
        [TestCase(4, 3, true)]
        [TestCase(3, 20, false)]
        public void RejectsADifferentFamilyBeforeClearingAnyCases(int existing, int missing, bool isReferenceLoad)
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            var error = Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.ClearPrimaryLoadCases([existing, missing], isReferenceLoad));
            Assert.That(error.Message, Does.Contain(missing.ToString()));
            Assert.That(native.Clears, Is.Empty);
        }

        [TestCase(0)]
        [TestCase(false)]
        public void ReturnsFalseForNativeFailureWithoutRetry(object reply)
        {
            var native = new LoadCaseCreationNative { ClearReply = reply };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.That(wrapper.Load.ClearPrimaryLoadCases([4], isReferenceLoad: true), Is.False);
            Assert.That(native.Clears, Has.Count.EqualTo(1));
        }

        [TestCase("1")]
        [TestCase(2)]
        public void RejectsAnUndocumentedAcknowledgementWithoutRetry(object reply)
        {
            var native = new LoadCaseCreationNative { ClearReply = reply };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.ClearPrimaryLoadCases([3], false));
            Assert.That(native.Clears, Has.Count.EqualTo(1));
        }
    }
}
