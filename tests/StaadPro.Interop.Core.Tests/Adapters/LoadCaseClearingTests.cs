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

            Assert.That(load.ClearPrimaryLoadCases(lcIds: [], isReferenceLoad: false), Is.True);
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.ClearPrimaryLoadCases(lcIds: null, isReferenceLoad: false)).ParamName,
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

            Assert.That(wrapper.Load.ClearReferenceLoadCases(Array.Empty<int>()), Is.True);
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.ClearReferenceLoadCases([4, 3]));
            Assert.That(native.DedicatedReferenceClears, Is.Empty);
            Assert.That(wrapper.Load.ClearReferenceLoadCases([4]), Is.False);
            Assert.That(native.DedicatedReferenceClears, Has.Count.EqualTo(1));
            Assert.That(native.Clears, Is.Empty);
        }

        [Test]
        public void ClearsOnePrimaryRecordAndTheReferenceRecordsFromAMixedBatch() =>
            LoadCaseCreationFixture.VerifyClearingFromCaseRecords();

        [Test]
        public void SingleRecordClearingSkipsOtherFamiliesAndValidatesPrimaryIds()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;
            var reference = new LoadCase(3, "Shared number", LoadCaseType.ReferenceLoad);

            Assert.That(load.ClearPrimaryLoadCase(reference), Is.True);
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.ClearPrimaryLoadCase(null)).ParamName,
                Is.EqualTo("loadCase"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => load.ClearPrimaryLoadCase(new LoadCase(0))).ParamName,
                Is.EqualTo("loadCase"));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.Throws<InvalidOperationException>(() => load.ClearPrimaryLoadCase(new LoadCase(4)));
            Assert.That(native.Clears, Is.Empty);
        }

        [Test]
        public void ReferenceRecordClearingValidatesTheWholeSelectionBeforeDispatch()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;
            var primary = new LoadCase(4);
            var reference = new LoadCase(4, "Reference", LoadCaseType.ReferenceLoad);

            Assert.That(load.ClearReferenceLoadCases(loadCases: [primary]), Is.True);
            Assert.That(load.ClearReferenceLoadCases(Array.Empty<ILoadCase>()), Is.True);
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.ClearReferenceLoadCases(loadCases: null)).ParamName,
                Is.EqualTo("loadCases"));
            Assert.Throws<ArgumentException>(() => load.ClearReferenceLoadCases(loadCases: [reference, null]));
            Assert.Throws<ArgumentException>(() => load.ClearReferenceLoadCases(Enumerable.Repeat<ILoadCase>(primary, 100001)));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.ClearReferenceLoadCases(loadCases: [new LoadCase(0, "Invalid reference", LoadCaseType.ReferenceLoad)]));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.Throws<InvalidOperationException>(() =>
                load.ClearReferenceLoadCases(loadCases: [reference, new LoadCase(3, "Missing reference", LoadCaseType.ReferenceLoad)]));
            Assert.That(native.Clears, Is.Empty);
            Assert.That(native.DedicatedReferenceClears, Is.Empty);
        }

        [Test]
        public void CaseRecordClearingReturnsNativeFailureWithoutRetrying()
        {
            var native = new LoadCaseCreationNative { ClearReply = 0 };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.That(load.ClearPrimaryLoadCase(new LoadCase(3)), Is.False);
            Assert.That(load.ClearReferenceLoadCases(loadCases: [new LoadCase(4, "Reference", LoadCaseType.ReferenceLoad)]), Is.False);
            Assert.That(native.Clears, Has.Count.EqualTo(1));
            Assert.That(native.DedicatedReferenceClears, Has.Count.EqualTo(1));
        }

        [Test]
        public void FlaggedRecordsUseTheRequestedFamilyAndSingleReferenceUsesItsDedicatedCall() =>
            LoadCaseCreationFixture.VerifyFlaggedAndSingleReferenceClearing();

        [Test]
        public void SingleReferenceClearingValidatesRecordsInTheReferenceFamily()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.That(load.ClearReferenceLoadCase(new LoadCase(4)), Is.True);
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.ClearReferenceLoadCase(null)).ParamName,
                Is.EqualTo("loadCase"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.ClearReferenceLoadCase(new LoadCase(0, "Reference", LoadCaseType.ReferenceLoad))).ParamName,
                Is.EqualTo("loadCase"));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.Throws<InvalidOperationException>(() =>
                load.ClearReferenceLoadCase(new LoadCase(3, "Missing reference", LoadCaseType.ReferenceLoad)));
            Assert.That(native.DedicatedReferenceClears, Is.Empty);
            Assert.That(native.Clears, Is.Empty);
        }

        [Test]
        public void FlaggedClearingValidatesTheWholeSelectionBeforeDispatch()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;
            var primary = new LoadCase(4);
            var reference = new LoadCase(4, "Reference", LoadCaseType.ReferenceLoad);

            Assert.That(load.ClearPrimaryLoadCases(lcs: [primary], isReferenceLoad: true), Is.True);
            Assert.Throws<ArgumentNullException>(() => load.ClearPrimaryLoadCases(lcs: null, isReferenceLoad: true));
            Assert.Throws<ArgumentException>(() => load.ClearPrimaryLoadCases(lcs: [reference, null], isReferenceLoad: true));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.ClearPrimaryLoadCases(lcs: [new LoadCase(0, "Invalid reference", LoadCaseType.ReferenceLoad)], isReferenceLoad: true));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.Throws<InvalidOperationException>(() => load.ClearPrimaryLoadCases(
                lcs: [reference, new LoadCase(3, "Missing reference", LoadCaseType.ReferenceLoad)], isReferenceLoad: true));
            Assert.That(native.Clears, Is.Empty);
            Assert.That(native.DedicatedReferenceClears, Is.Empty);
        }

        [Test]
        public void NewClearingOverloadsReturnNativeFailureWithoutRetrying()
        {
            var native = new LoadCaseCreationNative { ClearReply = 0 };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;
            var reference = new LoadCase(4, "Reference", LoadCaseType.ReferenceLoad);

            Assert.That(load.ClearReferenceLoadCase(reference), Is.False);
            Assert.That(load.ClearPrimaryLoadCases(lcs: [reference], isReferenceLoad: true), Is.False);
            Assert.That(native.DedicatedReferenceClears, Has.Count.EqualTo(1));
            Assert.That(native.Clears, Has.Count.EqualTo(1));
        }

        [Test]
        public void ClearsOneRecordUsingTheRequestedFamilyFlag() =>
            LoadCaseCreationFixture.VerifySingleCaseClearingByFamily();

        [Test]
        public void SingleFlaggedClearSkipsARecordInAnotherFamilyEvenWhenItsNumberOverlaps()
        {
            var native = new LoadCaseCreationNative();
            native.ReferenceIds.Add(3);
            native.PrimaryIds.Add(4);
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.That(load.ClearPrimaryLoadCase(new LoadCase(3), isReferenceLoad: true), Is.True);
            Assert.That(load.ClearPrimaryLoadCase(new LoadCase(4, "Reference", LoadCaseType.ReferenceLoad),
                isReferenceLoad: false), Is.True);
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.ClearPrimaryLoadCase(null, isReferenceLoad: true)).ParamName, Is.EqualTo("loadCase"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.ClearPrimaryLoadCase(new LoadCase(0, "Reference", LoadCaseType.ReferenceLoad),
                    isReferenceLoad: true)).ParamName, Is.EqualTo("loadCase"));
            Assert.That(native.InventoryCalls, Is.Zero);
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
