using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class MemberLoadPopulationTests
    {
        [Test]
        public void AppendsPointAssignmentsAndPreservesEachBeamListAndCaseObject() =>
            ConcentratedMemberLoadFixture.VerifyPopulation();

        [Test]
        public void CapturesSequencesOnceAndPreservesRepeatedRequestsInCaseOrder()
        {
            var native = new ConcentratedMemberLoadNative();
            using var wrapper = Wrap(native);
            var beam = new Beam { Id = 13 };
            var primary = new LoadCase(7);
            var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
            int beamEnumerations = 0;
            int caseEnumerations = 0;

            IEnumerable<Beam> Beams()
            {
                beamEnumerations++;
                yield return beam;
                yield return beam;
            }

            IEnumerable<ILoadCase> Cases()
            {
                caseEnumerations++;
                yield return primary;
                yield return reference;
                yield return primary;
            }

            wrapper.Load.PopulateMemberConcentratedLoads(Beams(), Cases());

            Assert.That(beamEnumerations, Is.EqualTo(1));
            Assert.That(caseEnumerations, Is.EqualTo(1));
            Assert.That(beam.MemberLoadItems.Count, Is.EqualTo(12));
            Assert.That(beam.MemberLoadItems.Take(4).All(item => ReferenceEquals(item.LoadCase, primary)), Is.True);
            Assert.That(beam.MemberLoadItems.Skip(4).Take(4).All(item => ReferenceEquals(item.LoadCase, reference)), Is.True);
            Assert.That(beam.MemberLoadItems.Skip(8).All(item => ReferenceEquals(item.LoadCase, primary)), Is.True);
            Assert.That(native.Calls.Count(call => call == "force values 13"), Is.EqualTo(6));
            Assert.That(native.ReferenceActive, Is.False);
            Assert.That(beam.MemberLoadItems.Distinct(ReferenceEqualityComparer.Instance).Count(), Is.EqualTo(12));
        }

        [Test]
        public void FailedLaterReadLeavesAllListsIntactAndRetryAppendsOnce()
        {
            var native = new ConcentratedMemberLoadNative();
            using var wrapper = Wrap(native);
            var first = new Beam { Id = 13 };
            var second = new Beam { Id = 22 };
            var existing = new MemberConcentratedMoment();
            first.MemberLoadItems.Add(existing);
            var failure = new COMException("Member moment count failed.", unchecked((int)0x80004005));
            native.OnCount = () =>
            {
                if (native.Calls[^1] == "moment count 22")
                    throw failure;
            };
            var beams = new[] { first, second };
            var cases = new[] { new LoadCase(7) };

            Assert.That(Assert.Throws<COMException>(() => wrapper.Load.PopulateMemberConcentratedMoments(beams, cases)), Is.SameAs(failure));
            Assert.That(native.Calls, Has.Member("moment values 13"));
            Assert.That(first.MemberLoadItems.Single(), Is.SameAs(existing));
            Assert.That(second.MemberLoadItems, Is.Empty);

            native.OnCount = null;
            wrapper.Load.PopulateMemberConcentratedMoments(beams, cases);
            Assert.That(first.MemberLoadItems.Count, Is.EqualTo(3));
            Assert.That(first.MemberLoadItems[0], Is.SameAs(existing));
            Assert.That(second.MemberLoadItems.Count, Is.EqualTo(2));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RejectsChangedIdentitiesBeforeAppends(bool changeCase)
        {
            var native = new ConcentratedMemberLoadNative();
            using var wrapper = Wrap(native);
            var beam = new Beam { Id = 13 };
            var primary = new LoadCase(7);
            var reference = new LoadCase(17, "Reference", LoadCaseType.ReferenceLoad);
            native.OnCount = () =>
            {
                if (changeCase)
                    reference.Id = 3;
                else
                    beam.Id = 22;
            };

            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.PopulateMemberConcentratedLoads(new[] { beam }, new[] { primary, reference }));
            Assert.That(native.Calls.Count(call => call == "force values 13"), Is.EqualTo(2));
            Assert.That(native.Calls, Has.Member("activate reference 17").And.No.Member("force values 22"));
            Assert.That(beam.MemberLoadItems, Is.Empty);
        }

        [Test]
        public void ValidatesCompleteInputsBeforeNativeReadsAndSkipsEmptyInputs()
        {
            var native = new ConcentratedMemberLoadNative();
            using var wrapper = Wrap(native);
            var load = wrapper.Load;
            var beam = new Beam { Id = 13 };
            var beams = new[] { beam };
            var primary = new LoadCase(7);
            var cases = new[] { primary };
            var unsupported = new LoadCase(7, "Combination", LoadCaseType.LoadCombination);
            Assert.Throws<ArgumentNullException>(() => load.PopulateMemberConcentratedLoads(null, cases));
            Assert.Throws<ArgumentNullException>(() => load.PopulateMemberConcentratedMoments(beams, null));
            Assert.Throws<ArgumentException>(() => load.PopulateMemberConcentratedLoads(new[] { beam, null }, cases));
            Assert.Throws<ArgumentException>(() => load.PopulateMemberConcentratedMoments(beams, new[] { primary, null }));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.PopulateMemberConcentratedLoads(new[] { beam, new Beam() }, cases));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.PopulateMemberConcentratedMoments(beams, new[] { primary, new LoadCase() }));
            Assert.Throws<NotSupportedException>(() => load.PopulateMemberConcentratedLoads(beams, new[] { primary, unsupported }));
            load.PopulateMemberConcentratedLoads([], cases);
            load.PopulateMemberConcentratedMoments(beams, []);
            Assert.That(native.Calls, Is.Empty);
            Assert.That(beam.MemberLoadItems, Is.Empty);
        }

        [Test]
        public void HoldsTheLoadLeaseDuringEnumerationAndRejectsAStaleAdapter()
        {
            var native = new ConcentratedMemberLoadNative();
            using var wrapper = Wrap(native);
            var load = wrapper.Load;
            var beam = new Beam { Id = 13 };
            var selected = new LoadCase(7);

            IEnumerable<ILoadCase> ReentrantCases()
            {
                load.SetLoadCaseActive(selected);
                yield return selected;
            }

            Assert.Throws<InvalidOperationException>(() => load.PopulateMemberConcentratedLoads(new[] { beam }, ReentrantCases()));
            wrapper.RefreshComObjects();
            Assert.Throws<InvalidOperationException>(() => load.PopulateMemberConcentratedMoments(new[] { beam }, new[] { selected }));
            Assert.That(native.Calls, Is.Empty);
            Assert.That(beam.MemberLoadItems, Is.Empty);
        }

        [Test]
        public void KeepsThePopulationListTransientInBeamJson()
        {
            var beam = new Beam { Id = 13 };
            beam.MemberLoadItems.Add(new MemberConcentratedLoad());
            using var document = JsonDocument.Parse(JsonSerializer.Serialize(beam));
            Assert.That(document.RootElement.TryGetProperty(nameof(Beam.MemberLoadItems), out _), Is.False);
        }

        private static OpenStaadWrapper Wrap(ConcentratedMemberLoadNative native) => new(new NodalLoadRoot(native));
    }
}
