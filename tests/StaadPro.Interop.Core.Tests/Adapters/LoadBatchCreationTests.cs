using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class LoadBatchCreationTests
    {
        [Test]
        public void CreatesAndConfirmsExplicitPrimaryNumbersInAscendingOrder() =>
            LoadCaseCreationFixture.VerifyPrimaryBatchCreation();

        [Test]
        public void CreatesAndConfirmsExplicitReferenceNumbersInAscendingOrder() =>
            LoadCaseCreationFixture.VerifyReferenceBatchCreation();

        [Test]
        public void RejectsInvalidReferenceDefinitionsBeforeAnyWrite()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;
            var valid = new LoadCase(11, "First", LoadCaseType.ReferenceLoad);

            Assert.Throws<ArgumentException>(() => load.CreateReferenceLoadCases([valid, null]));
            Assert.Throws<ArgumentException>(() => load.CreateReferenceLoadCases([valid, new LoadCase(12, "Primary")]));
            var duplicateIds = new HashSet<ILoadCase>(ReferenceEqualityComparer.Instance)
            {
                valid,
                new LoadCase(11, "Duplicate", LoadCaseType.ReferenceLoad)
            };
            Assert.Throws<ArgumentException>(() => load.CreateReferenceLoadCases(duplicateIds));
            Assert.That(native.InventoryCalls, Is.Zero);

            Assert.Throws<InvalidOperationException>(() => load.CreateReferenceLoadCases(
                [valid, new LoadCase(4, "Occupied", LoadCaseType.ReferenceLoad)]));
            Assert.That(native.Creations, Is.Empty);
        }

        [Test]
        public void StopsReferenceCreationAtTheFirstBadAcknowledgement()
        {
            var native = new LoadCaseCreationNative { Reply = id => id == 12 ? -1 : id };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.CreateReferenceLoadCases(
                [new LoadCase(11, "First", LoadCaseType.ReferenceLoad),
                 new LoadCase(12, "Second", LoadCaseType.ReferenceLoad),
                 new LoadCase(13, "Third", LoadCaseType.ReferenceLoad)]));
            Assert.That(native.Creations.ConvertAll(item => item.Id), Is.EqualTo(new[] { 11, 12 }));
            Assert.That(native.ReferenceIds, Does.Contain(11));
        }

        [Test]
        public void CreatesCombinationHeadersAndUsesTheSignedFactors() =>
            LoadCaseCreationFixture.VerifyCombinationBatchCreation();

        [Test]
        public void NullAndEmptyBatchesMakeNoNativeCalls()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.That(load.CreatePrimaryLoadCases(null), Is.SameAs(load));
            Assert.That(load.CreatePrimaryLoadCases([]), Is.SameAs(load));
            Assert.That(load.CreateReferenceLoadCases(null), Is.SameAs(load));
            Assert.That(load.CreateReferenceLoadCases([]), Is.SameAs(load));
            Assert.That(load.CreateLoadCombinations(null), Is.SameAs(load));
            Assert.That(load.CreateLoadCombinations([null, new EditorLoadCombination(21, "Blank", ""), new EditorLoadCombination(22, "Zero", "0 1")]), Is.SameAs(load));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.That(native.Creations, Is.Empty);
        }

        [Test]
        public void ValidatesPrimaryDefinitionsBeforeReadingTheModel()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.Throws<ArgumentException>(() => load.CreatePrimaryLoadCases(
                [new LoadCase(11, "First", loadType: LoadType.Dead), new LoadCase(11, "Duplicate", loadType: LoadType.Wind)]));
            Assert.Throws<ArgumentException>(() => load.CreatePrimaryLoadCases(
                [new LoadCase(11, "First"), new LoadCase(12, "Wrong family", LoadCaseType.ReferenceLoad)]));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.That(native.Creations, Is.Empty);
        }

        [TestCase(3)]
        [TestCase(20)]
        public void RejectsOccupiedPrimaryNumbersBeforeCreatingAnyCase(int number)
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.CreatePrimaryLoadCases([new LoadCase(11, "Free"), new LoadCase(number, "Occupied")]));
            Assert.That(native.Creations, Is.Empty);
        }

        [Test]
        public void StopsPrimaryCreationAtTheFirstBadAcknowledgement()
        {
            var native = new LoadCaseCreationNative { Reply = id => id == 12 ? -1 : id };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.CreatePrimaryLoadCases([new LoadCase(13, "Third"), new LoadCase(11, "First"), new LoadCase(12, "Second")]));
            Assert.That(native.Creations.ConvertAll(item => item.Id), Is.EqualTo(new[] { 11, 12 }));
            Assert.That(native.PrimaryIds, Does.Contain(11));
        }

        [Test]
        public void RejectsInvalidCombinationDefinitionsBeforeAnyWrite()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;
            var valid = new EditorLoadCombination(21, "First", "3 1");

            Assert.Throws<FormatException>(() => load.CreateLoadCombinations([valid, new EditorLoadCombination(22, "Invalid", "3 NaN")]));
            Assert.Throws<ArgumentException>(() => load.CreateLoadCombinations([valid, new EditorLoadCombination(21, "Duplicate", "3 2")]));
            Assert.That(native.InventoryCalls, Is.Zero);

            Assert.Throws<InvalidOperationException>(() => load.CreateLoadCombinations([valid, new EditorLoadCombination(22, "Missing source", "4 1")]));
            Assert.Throws<InvalidOperationException>(() => load.CreateLoadCombinations([valid, new EditorLoadCombination(20, "Occupied", "3 1")]));
            Assert.That(native.Creations, Is.Empty);
        }

        [Test]
        public void StopsBeforeAddingFactorsToAnUnacknowledgedHeader()
        {
            var native = new LoadCaseCreationNative { Reply = _ => 99 };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.CreateLoadCombinations([new EditorLoadCombination(21, "Mismatch", "3 1")]));
            Assert.That(native.Creations, Has.Count.EqualTo(1));
            Assert.That(native.CombinationFactors, Is.Empty);
        }

        [TestCase(-1)]
        [TestCase(false)]
        public void StopsAddingFactorsAfterTheFirstNativeFailure(object status)
        {
            var native = new LoadCaseCreationNative { FactorReply = (_, source) => source == 7 ? status : 0 };
            native.PrimaryIds.AddRange([7, 9]);
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.CreateLoadCombinations([new EditorLoadCombination(21, "First", "3 1 7 -2 9 3"), new EditorLoadCombination(22, "Second", "3 1")]));
            Assert.That(native.Creations.ConvertAll(item => item.Id), Is.EqualTo(new[] { 21 }));
            Assert.That(native.CombinationFactors, Is.EqualTo(new[] { (21, 3, 1d), (21, 7, -2d) }));
            Assert.That(native.CombinationIds, Does.Contain(21));
        }

        [Test]
        public void FinalInventoriesMustConfirmEachKindOfBatch()
        {
            var native = new LoadCaseCreationNative { PublishCreatedCase = false };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.CreatePrimaryLoadCases([new LoadCase(11, "Unconfirmed")]));
            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.CreateReferenceLoadCases([new LoadCase(11, "Unconfirmed", LoadCaseType.ReferenceLoad)]));
            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.CreateLoadCombinations([new EditorLoadCombination(21, "Unconfirmed", "3 1")]));
        }
    }
}
