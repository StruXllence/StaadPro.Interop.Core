using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class LoadListCreationTests
    {
        [Test]
        public void UsesBothNativeSelectorsAndRetainsTheIntegralSuccessRepresentation() =>
            LoadCaseCreationFixture.VerifyLoadListCreation();

        [Test]
        public void ForwardsAnEmptyListToOpenStaad()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            object result = wrapper.Load.CreateLoadList(LoadListType.LoadList, Array.Empty<int>());

            Assert.That(result, Is.EqualTo(0));
            Assert.That(native.CreatedLists.Single().Ids, Is.Empty);
        }

        [Test]
        public void QualifiesTheSelectionBeforeDispatch()
        {
            var native = new LoadCaseCreationNative();
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
            var load = wrapper.Load;
            var failure = new InvalidOperationException("Input enumeration failed.");

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.CreateLoadList((LoadListType)2, [1])).ParamName, Is.EqualTo("loadListType"));
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.CreateLoadList(LoadListType.LoadList, null)).ParamName, Is.EqualTo("loadCaseIds"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.CreateLoadList(LoadListType.LoadList, [1, 0])).ParamName, Is.EqualTo("loadCaseIds"));
            Assert.Throws<ArgumentException>(() =>
                load.CreateLoadList(LoadListType.LoadList, Enumerable.Repeat(1, 100001)));
            Assert.That(Assert.Throws<InvalidOperationException>(() =>
                load.CreateLoadList(LoadListType.LoadList, FailingSequence())), Is.SameAs(failure));
            Assert.That(native.CreatedLists, Is.Empty);

            IEnumerable<int> FailingSequence()
            {
                yield return 1;
                throw failure;
            }
        }

        [TestCase(-1)]
        [TestCase(1)]
        [TestCase(false)]
        [TestCase("0")]
        public void RejectsNonzeroAndMalformedRepliesWithoutSubmittingAnotherCommand(object reply)
        {
            var native = new LoadCaseCreationNative { ListReply = reply };
            using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.CreateLoadList(LoadListType.EnvelopList, [7]));
            Assert.That(native.CreatedLists, Has.Count.EqualTo(1));
        }
    }
}
