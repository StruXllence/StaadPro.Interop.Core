using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class LoadEnvelopeCreationTests
    {
        [Test]
        public void UsesOneNativeCommandPerOverloadAndSubmitsExistingCombinationNumbers() =>
            LoadCaseCreationFixture.VerifyEnvelopeCreation();

        [Test]
        public void DefersEmptyMembershipToOpenStaad()
        {
            var native = new LoadCaseCreationNative { EnvelopeReply = 1L };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            wrapper.Load.CreateLoadEnvelopExt(7, LoadEnvelopType.None, Array.Empty<int>());
            wrapper.Load.CreateLoadEnvelopExt(8, LoadEnvelopType.Temporary, new[] { new EditorLoadCombination(201, "Empty", " ") });

            Assert.That(native.CreatedEnvelopes.Select(call => (call.Number, call.Type)), Is.EqualTo(new[] { (7, 0), (8, 6) }));
            Assert.That(native.CreatedEnvelopes.Select(call => call.Ids.Length), Is.EqualTo(new[] { 0, 0 }));
        }

        [Test]
        public void RejectsInvalidIdentityAndSelectionBeforeDispatch()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.CreateLoadEnvelopExt(0, LoadEnvelopType.None, new[] { 17 })).ParamName, Is.EqualTo("envelopId"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.CreateLoadEnvelopExt(7, (LoadEnvelopType)7, Array.Empty<EditorLoadCombination>())).ParamName, Is.EqualTo("envelopType"));
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.CreateLoadEnvelopExt(7, LoadEnvelopType.None, loadCaseList: null)).ParamName, Is.EqualTo("loadCaseList"));
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.CreateLoadEnvelopExt(7, LoadEnvelopType.None, loadCombinations: null)).ParamName, Is.EqualTo("loadCombinations"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.CreateLoadEnvelopExt(7, LoadEnvelopType.None, new[] { 17, 0 })).ParamName, Is.EqualTo("loadCaseList"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.CreateLoadEnvelopExt(7, LoadEnvelopType.None, new[] { new EditorLoadCombination(-1, "Bad ID", "17 1") })).ParamName,
                Is.EqualTo("loadCombinations"));
            Assert.That(Assert.Throws<ArgumentException>(() =>
                load.CreateLoadEnvelopExt(7, LoadEnvelopType.None, Enumerable.Repeat(17, 100_001))).ParamName, Is.EqualTo("loadCaseList"));
            Assert.That(Assert.Throws<ArgumentException>(() =>
                load.CreateLoadEnvelopExt(7, LoadEnvelopType.None, Enumerable.Repeat<EditorLoadCombination>(null, 100_001))).ParamName,
                Is.EqualTo("loadCombinations"));
            Assert.That(native.CreatedEnvelopes, Is.Empty);
        }

        [TestCase("17", typeof(InvalidOperationException))]
        [TestCase("17.5 1", typeof(FormatException))]
        [TestCase("17 NaN", typeof(FormatException))]
        [TestCase("17 1 17 2", typeof(ArgumentException))]
        public void CompletesValidationBeforeDispatching(string text, Type exceptionType)
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var records = new[]
            {
                new EditorLoadCombination(201, "Valid", "17 1"),
                new EditorLoadCombination(202, "Malformed", text)
            };

            Assert.Throws(exceptionType, () => wrapper.Load.CreateLoadEnvelopExt(7, LoadEnvelopType.Strength, records));
            Assert.That(native.CreatedEnvelopes, Is.Empty);
        }

        [TestCase(false)]
        [TestCase(0)]
        [TestCase(-2)]
        [TestCase(1.0)]
        [TestCase("1")]
        public void RejectsUnsuccessfulOrMalformedStatusesWithoutRetry(object reply)
        {
            var native = new LoadCaseCreationNative { EnvelopeReply = reply };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.CreateLoadEnvelopExt(7, LoadEnvelopType.Strength, new[] { 17 }));
            Assert.That(native.CreatedEnvelopes, Has.Count.EqualTo(1));
        }

        [Test]
        public void RejectsStaleAndDisposedBindingsBeforeEnumerating()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var original = wrapper.Load;
            var enumerations = 0;

            wrapper.RefreshComObjects();
            Assert.Throws<InvalidOperationException>(() => original.CreateLoadEnvelopExt(7, LoadEnvelopType.None, Cases()));
            var refreshed = wrapper.Load;
            wrapper.Dispose();
            Assert.Throws<ObjectDisposedException>(() => refreshed.CreateLoadEnvelopExt(7, LoadEnvelopType.None, Cases()));
            Assert.That(enumerations, Is.Zero);
            Assert.That(native.CreatedEnvelopes, Is.Empty);

            IEnumerable<int> Cases()
            {
                enumerations++;
                yield return 17;
            }
        }

        [Test, SetCulture("fr-FR")]
        public void ReadsInvariantEditorTextWithoutSharingFactorDictionaries()
        {
            var record = new EditorLoadCombination(201, "Strength", "17 1.5\t41 -0.75");
            var first = record.Factors;
            first[17] = 0;

            Assert.That(record.Factors, Is.EqualTo(new Dictionary<int, double> { [17] = 1.5, [41] = -0.75 }));
            Assert.That(record.IsValid(), Is.True);
        }
    }
}
