using System;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class LoadCaseCreationTests
    {
        [Test]
        public void CreatesBothFamiliesWithTheirNativeArgumentOrderAndIndependentReferenceNumbers() =>
            LoadCaseCreationFixture.Verify();

        [Test]
        public void UsesTheServerAssignedPrimaryNumberAndExplicitReferenceNumber() =>
            LoadCaseCreationFixture.VerifyDirectCreation();

        [Test]
        public void CreatesFromDetachedCasesUsingTheRequestedFamilyAndLeavesThemUntouched() =>
            LoadCaseCreationFixture.VerifyCreationFromCases();

        [Test]
        public void RejectsInvalidDetachedCasesBeforeNativeAccess()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.That(Assert.Throws<ArgumentNullException>(() => load.CreateNewPrimaryLoadEx(null)).ParamName,
                Is.EqualTo("lc"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.CreateNewReferenceLoad(null)).ParamName,
                Is.EqualTo("lc"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.CreateNewPrimaryLoadEx2(null)).ParamName,
                Is.EqualTo("lc"));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.CreateNewPrimaryLoadEx2(new LoadCase("Unnumbered")));
            Assert.Throws<ArgumentNullException>(() => load.CreateNewPrimaryLoadEx(new LoadCase(7)));
            Assert.Throws<ArgumentNullException>(() => load.CreateNewReferenceLoad(new LoadCase(7)));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.CreateNewPrimaryLoadEx(new LoadCase("Primary", (LoadType)24)));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.CreateNewReferenceLoad(new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad, (LoadType)24)));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.CreateNewReferenceLoad(new LoadCase("Reference")));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.That(native.Creations, Is.Empty);
        }

        [Test]
        public void RejectsInvalidInputsBeforeReadingTheInventories()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.Throws<ArgumentNullException>(() => load.CreateNewLoadCase(null));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.CreateNewLoadCase(new LoadCase("Automatic case")));
            Assert.Throws<NotSupportedException>(() => load.CreateNewLoadCase(new LoadCase(11, "Combination", LoadCaseType.LoadCombination)));
            Assert.Throws<NotSupportedException>(() => load.CreateNewLoadCase(new LoadCase(11, "Repeat", LoadCaseType.RepeatLoad)));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.CreateNewPrimaryLoad(-1, "Wind", LoadType.Wind));
            Assert.Throws<ArgumentNullException>(() => load.CreateNewPrimaryLoad(11, null, LoadType.Wind));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.CreateNewPrimaryLoad(11, "Wind", (LoadType)24));
            Assert.Throws<ArgumentNullException>(() => load.CreateNewPrimaryLoad(null, LoadType.Live));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.CreateNewPrimaryLoad("Live", (LoadType)24));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.CreateNewReferenceLoad(0, "Reference", LoadType.Dead));
            Assert.Throws<ArgumentNullException>(() => load.CreateNewReferenceLoad(11, null, LoadType.Dead));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.CreateNewReferenceLoad(11, "Reference", (LoadType)24));
            Assert.That(native.InventoryCalls, Is.Zero);
            Assert.That(native.Creations, Is.Empty);
        }

        [TestCase(LoadCaseType.PrimaryLoad, 3)]
        [TestCase(LoadCaseType.PrimaryLoad, 20)]
        [TestCase(LoadCaseType.ReferenceLoad, 4)]
        public void RefusesAnOccupiedNumberBeforeDispatch(LoadCaseType family, int id)
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.CreateNewLoadCase(new LoadCase(id, "Duplicate", family)));
            Assert.That(native.Creations, Is.Empty);
        }

        [TestCase(LoadCaseType.PrimaryLoad, 0)]
        [TestCase(LoadCaseType.PrimaryLoad, true)]
        [TestCase(LoadCaseType.PrimaryLoad, 14)]
        [TestCase(LoadCaseType.ReferenceLoad, -1)]
        [TestCase(LoadCaseType.ReferenceLoad, -8004)]
        [TestCase(LoadCaseType.ReferenceLoad, "11")]
        public void RejectsFailureCodesMismatchesAndMalformedNativeRepliesWithoutRetry(LoadCaseType family, object reply)
        {
            var native = new LoadCaseCreationNative { Reply = _ => reply };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.CreateNewLoadCase(new LoadCase(11, "Unconfirmed", family)));
            Assert.That(native.Creations, Has.Count.EqualTo(1));
        }

        [TestCase(LoadCaseType.PrimaryLoad)]
        [TestCase(LoadCaseType.ReferenceLoad)]
        public void RequiresTheReturnedNumberInTheCorrectInventory(LoadCaseType family)
        {
            var native = new LoadCaseCreationNative { PublishCreatedCase = false };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.CreateNewLoadCase(new LoadCase(11, "Missing", family)));
            Assert.That(native.Creations, Has.Count.EqualTo(1));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-8004)]
        [TestCase(true)]
        [TestCase("41")]
        public void RejectsAnInvalidAutomaticPrimaryNumberWithoutRetry(object reply)
        {
            var native = new LoadCaseCreationNative { Reply = _ => reply, PublishCreatedCase = false };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.CreateNewPrimaryLoad("Unconfirmed", LoadType.Live));
            Assert.That(native.Creations, Has.Count.EqualTo(1));
        }

        [TestCase(3)]
        [TestCase(20)]
        public void RejectsAnAutomaticNumberPreviouslyOccupiedByAPrimaryCaseOrCombination(int number)
        {
            var native = new LoadCaseCreationNative { AutomaticPrimaryId = number, PublishCreatedCase = number == 20 };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var error = Assert.Throws<InvalidOperationException>(() => wrapper.Load.CreateNewPrimaryLoad("Duplicate", LoadType.Dead));
            Assert.That(error.Message, Does.Contain("previously occupied"));
            Assert.That(native.Creations, Has.Count.EqualTo(1));
        }

        [Test]
        public void RequiresAnAutomaticNumberInThePrimaryInventoryEvenWhenItExistsAsAReference()
        {
            var native = new LoadCaseCreationNative { AutomaticPrimaryId = 4, PublishCreatedCase = false };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var error = Assert.Throws<InvalidOperationException>(() => wrapper.Load.CreateNewPrimaryLoad("Missing", LoadType.Live));
            Assert.That(error.Message, Does.Contain("inventory does not contain"));
            Assert.That(native.Creations, Has.Count.EqualTo(1));
        }
    }
}
