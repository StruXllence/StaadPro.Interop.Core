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
    public sealed class CompleteLoadPopulationTests
    {
        [Test]
        public void MemberRefreshReturnsEagerSelectionAndReplacesExistingListInPlace()
        {
            var native = new Native();
            using var wrapper = Wrap(native);
            var beam = new Beam { Id = 13 };
            var current = beam.MemberLoadItems;
            var previous = new MemberConcentratedLoad();
            current.Add(previous);
            var loadCase = new LoadCase(7);
            int entityEnumerations = 0;
            int caseEnumerations = 0;

            IEnumerable<Beam> Beams() { entityEnumerations++; yield return beam; }
            IEnumerable<ILoadCase> Cases() { caseEnumerations++; yield return loadCase; }

            var populated = wrapper.Load.PopulateMemberLoads(Beams(), Cases());
            Assert.That(current, Is.SameAs(beam.MemberLoadItems).And.Not.Empty);
            Assert.That(populated.Single(), Is.SameAs(beam));
            Assert.That(populated.Single(), Is.SameAs(beam));
            Assert.That(entityEnumerations, Is.EqualTo(1));
            Assert.That(caseEnumerations, Is.EqualTo(1));
            Assert.That(current.All(load => ReferenceEquals(load.LoadCase, loadCase)), Is.True);
            Assert.That(current, Has.No.Member(previous));
            Assert.That(current.Select(load => load.GetType()), Is.EqualTo(new[]
            {
                typeof(MemberConcentratedLoad), typeof(MemberConcentratedMoment),
                typeof(MemberUniformlyDistributedLoad), typeof(MemberUniformMoment),
                typeof(MemberLinearVaryingLoad), typeof(MemberTrapezoidalLoad)
            }));
        }

        [Test]
        public void FailedFinalFamilyReadLeavesEveryMemberAndItsListIntact()
        {
            var native = new Native { FailTrapezoidFor = 22 };
            using var wrapper = Wrap(native);
            var first = new Beam { Id = 13 };
            var second = new Beam { Id = 22 };
            var retained = new MemberUniformMoment();
            first.MemberLoadItems.Add(retained);

            Assert.That(Assert.Throws<COMException>(() =>
                wrapper.Load.PopulateMemberLoads(new[] { first, second }, new[] { new LoadCase(7) })), Is.SameAs(native.Failure));
            Assert.That(first.MemberLoadItems.Single(), Is.SameAs(retained));
            Assert.That(second.MemberLoadItems, Is.Empty);
            Assert.That(native.Calls, Has.Member("trapezoid 13").And.Member("trapezoid 22"));
        }

        [Test]
        public void NodalRefreshPreservesReferencesAndClearsWhenNoCasesAreRequested()
        {
            var native = new Native();
            using var wrapper = Wrap(native);
            var node = new Node { Id = 11 };
            var list = node.NodalLoadItems;
            var loadCase = new LoadCase(7);
            var nodes = new[] { node, node };

            var populated = wrapper.Load.PopulateNodalLoads(nodes, new[] { loadCase });
            Assert.That(populated, Is.EqualTo(nodes));
            Assert.That(list, Is.SameAs(node.NodalLoadItems).And.Count.EqualTo(4));
            Assert.That(list.All(item => ReferenceEquals(item.LoadCase, loadCase)), Is.True);
            Assert.That(list.Select(item => item.Forces.Fx), Is.EqualTo(new[] { 1.25, -2.5, 1.25, -2.5 }));
            Assert.That(JsonSerializer.Serialize(node), Does.Not.Contain(nameof(Node.NodalLoadItems)));

            native.Calls.Clear();
            Assert.That(wrapper.Load.PopulateNodalLoads(nodes, Array.Empty<ILoadCase>()), Is.EqualTo(nodes));
            Assert.That(list, Is.Empty);
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void NodalRefreshRejectsBadInputsBeforeNativeReadsAndIdentityChangesBeforeReplacement()
        {
            var native = new Native();
            using var wrapper = Wrap(native);
            var node = new Node { Id = 11 };
            var loadCase = new LoadCase(7);
            Assert.Throws<ArgumentException>(() => wrapper.Load.PopulateNodalLoads(new[] { node, null }, new[] { loadCase }));
            Assert.Throws<NotSupportedException>(() => wrapper.Load.PopulateNodalLoads(
                new[] { node }, new[] { loadCase, new LoadCase(9, "", LoadCaseType.LoadCombination) }));
            Assert.That(native.Calls, Is.Empty);

            wrapper.Load.PopulateNodalLoads(new[] { node }, new[] { loadCase });
            var previous = node.NodalLoadItems.ToArray();
            native.OnCount = () => node.Id = 12;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.PopulateNodalLoads(new[] { node }, new[] { loadCase }));
            Assert.That(node.NodalLoadItems, Is.EqualTo(previous));
        }

        [Test]
        public void GroupedNodalReadsRetainRepeatedEqualAssignmentsAndSeparateCaseFamilies()
        {
            var native = new Native { Replacement = Enumerable.Range(1, 6).Select(value => (object)new[] { (double)value, (double)value }).ToArray() };
            using var wrapper = Wrap(native);
            var primary = new LoadCase(7);
            var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
            var nodes = new[] { new Node { Id = 11 }, new Node { Id = 12 } };
            var grouped = wrapper.Load.GetNodalLoadsGroupedByLoadCase(nodes, new[] { primary, reference });

            Assert.That(grouped.Count, Is.EqualTo(2));
            Assert.That(grouped[0].LoadCase, Is.SameAs(primary));
            Assert.That(grouped[1].LoadCase, Is.SameAs(reference));
            Assert.That(nodes[0].NodalLoadItems.Count, Is.EqualTo(4));
            Assert.That(grouped[0].Groups.Count, Is.EqualTo(2));
            Assert.That(grouped[0].Groups.All(g => g.Entities.SequenceEqual(nodes)), Is.True);
            Assert.That(grouped[0].Groups[0].Load, Is.SameAs(nodes[0].NodalLoadItems[0]));
            Assert.That(grouped[0].Groups[1].Load, Is.SameAs(nodes[0].NodalLoadItems[1]));
            Assert.That(grouped[1].Groups[0].Load.Forces.Mz, Is.EqualTo(6));
        }

        [Test]
        public void MemberGroupingSeparatesLoadFamiliesAndIncludesBothMatchingMembers()
        {
            var native = new Native();
            using var wrapper = Wrap(native);
            var beams = new[] { new Beam { Id = 13 }, new Beam { Id = 22 } };
            var primary = new LoadCase(7);

            var grouped = wrapper.Load.GetMemberLoadsGroupedByLoadCase(beams, new[] { primary }).Single();

            Assert.That(grouped.LoadCase, Is.SameAs(primary));
            Assert.That(grouped.Groups.Count, Is.EqualTo(6));
            Assert.That(grouped.Groups.All(g => g.Entities.SequenceEqual(beams)), Is.True);
            Assert.That(grouped.Groups[0].Load, Is.SameAs(beams[0].MemberLoadItems[0]));
            Assert.That(grouped.Groups[1].Load, Is.TypeOf<MemberConcentratedMoment>());
        }

        [Test]
        public void RepeatLoadDiscoveryReadsOnlyPositiveMetadataAndLeavesLastCaseActive()
        {
            var native = new Native();
            using var wrapper = Wrap(native);
            var result = (LoadCase)wrapper.Load.GetRepeatLoadCases().Single();
            Assert.That(result.Id, Is.EqualTo(3));
            Assert.That(result.Title, Is.EqualTo("Primary 3"));
            Assert.That(result.Type, Is.EqualTo(LoadType.Dead));
            Assert.That(result.CaseType, Is.EqualTo(LoadCaseType.RepeatLoad));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
            Assert.That(native.Calls, Has.Member("title 3").And.No.Member("title 7"));
            Assert.That(native.Calls.Count(call => call == "primary IDs"), Is.EqualTo(2));
        }

        [TestCase("negative")]
        [TestCase("boolean")]
        [TestCase("changed inventory")]
        [TestCase("changed active case")]
        public void RepeatLoadDiscoveryRejectsUnqualifiedObservations(string failure)
        {
            var native = new Native();
            switch (failure)
            {
                case "negative": native.RepeatOverride = -1; break;
                case "boolean": native.RepeatOverride = true; break;
                case "changed inventory": native.ChangeInventory = true; break;
                case "changed active case": native.ChangeActiveOnRepeat = true; break;
            }
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetRepeatLoadCases());
        }

        private static OpenStaadWrapper Wrap(Native native) => new(new NodalLoadRoot(native));

        public sealed class Native : NodalLoadNative
        {
            public int FailTrapezoidFor;
            public readonly COMException Failure = new("Trapezoidal read failed.", unchecked((int)0x80004005));
            public object RepeatOverride;
            public bool ChangeInventory;
            public bool ChangeActiveOnRepeat;
            private int primaryIdReads;

            public new bool GetPrimaryLoadCaseNumbers(ref object ids)
            {
                bool result = base.GetPrimaryLoadCaseNumbers(ref ids);
                if (++primaryIdReads > 1 && ChangeInventory)
                    ids = new[] { 3, 13 };
                return result;
            }

            public object GetRepeatLoadCount()
            {
                if (ChangeActiveOnRepeat)
                    ActiveNumberOverride = 13;
                return RepeatOverride ?? (ActiveCase == 3 ? 2 : 0);
            }

            public string GetLoadCaseTitle(int id) { Calls.Add("title " + id); return "Primary " + id; }
            public int GetLoadType(int id) => (int)LoadType.Dead;
            public int GetConcForceCount(int id) => 1;
            public int GetConcMomentCount(int id) => 1;
            public int GetUDLLoadCount(int id) => 1;
            public int GetUNIMomentCount(int id) => 1;
            public int GetLinearVaryingLoadCount(int id) => 1;
            public int GetTrapLoadCount(int id)
            {
                Calls.Add("trapezoid " + id);
                if (id == FailTrapezoidFor) throw Failure;
                return 1;
            }

            public int GetConcForces(int id, ref object directions, ref object w, ref object d1, ref object e) =>
                Fill(ref directions, ref w, ref d1, ref e);
            public int GetConcMoments(int id, ref object directions, ref object w, ref object d1, ref object e) =>
                Fill(ref directions, ref w, ref d1, ref e);
            public int GetLinearVaryingLoads(int id, ref object directions, ref object w1, ref object w2, ref object wm) =>
                Fill(ref directions, ref w1, ref w2, ref wm);
            public int GetUDLLoads(int id, ref object directions, ref object w, ref object d1, ref object d2, ref object e) =>
                Fill(ref directions, ref w, ref d1, ref d2, ref e);
            public int GetUNIMoments(int id, ref object directions, ref object w, ref object d1, ref object d2, ref object e) =>
                Fill(ref directions, ref w, ref d1, ref d2, ref e);
            public int GetTrapLoads(int id, ref object directions, ref object w1, ref object w2, ref object d1, ref object d2) =>
                Fill(ref directions, ref w1, ref w2, ref d1, ref d2);

            private static int Fill(ref object directions, ref object a, ref object b, ref object c)
            {
                directions = new[] { 1 };
                a = new[] { 1d };
                b = new[] { 2d };
                c = new[] { 3d };
                return 0;
            }

            private static int Fill(ref object directions, ref object a, ref object b, ref object c, ref object d)
            {
                d = new[] { 4d };
                return Fill(ref directions, ref a, ref b, ref c);
            }
        }
    }
}
