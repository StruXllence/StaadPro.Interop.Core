using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class NodalLoadTests
    {
        [TestCase(true)]
        [TestCase(1)]
        [TestCase(-1)]
        public void ActivatesPrimaryUsingItsStatusAndActiveNumber(object status)
        {
            var native = new NodalLoadNative { PrimaryStatus = status };
            using var wrapper = Wrap(native);
            var load = wrapper.Load;
            Assert.That(load.SetLoadCaseActive(Case(7)), Is.SameAs(load));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
            Assert.That(native.Calls, Is.EqualTo(new[] { "primary count", "primary IDs", "primary count", "activate primary 7", "active number" }));
        }

        [Test]
        public void SelectsReferenceFamilyEvenWhenPrimaryHasTheSameNumber()
        {
            var native = new NodalLoadNative();
            using var wrapper = Wrap(native);
            var loadCase = Case(7, LoadCaseType.ReferenceLoad);

            var result = wrapper.Load.GetNodalLoads(loadCase, 11);
            Assert.That(native.ReferenceActive, Is.True);
            Assert.That(native.Calls, Has.Member("activate reference 7").And.No.Member("activate primary 7"));
            Assert.That(result.Select(item => item.Forces.Fy), Is.EqualTo(new[] { -3d, 4d }));
            Assert.That(result.All(item => ReferenceEquals(item.LoadCase, loadCase)), Is.True);
        }

        [Test]
        public void ActivationAndNodalReadsValidateArgumentsAndFamilyMembershipBeforeDispatch()
        {
            var native = new NodalLoadNative();
            using var wrapper = Wrap(native);
            var load = wrapper.Load;

            Assert.Throws<ArgumentNullException>(() => load.SetLoadCaseActive(null));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.SetLoadCaseActive(Case(0)));
            Assert.Throws<NotSupportedException>(() => load.SetLoadCaseActive(Case(7, LoadCaseType.LoadCombination)));
            Assert.Throws<NotSupportedException>(() => load.GetNodalLoads(Case(7, LoadCaseType.RepeatLoad), 11));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.GetNodalLoads(Case(7), 0));
            Assert.That(native.Calls, Is.Empty);

            Assert.Throws<InvalidOperationException>(() => load.SetLoadCaseActive(Case(17)));
            Assert.That(native.Calls, Has.No.Member("activate primary 17"));
            Assert.Throws<InvalidOperationException>(() => load.GetNodalLoads(Case(3, LoadCaseType.ReferenceLoad), 11));
            Assert.That(native.Calls, Has.No.Member("activate reference 3").And.No.Member("nodal count 11"));
        }

        [Test]
        public void FailedAcknowledgementAndWrongNumberPreventNodalRead()
        {
            var native = new NodalLoadNative { PrimaryStatus = false, ReferenceStatusOverride = -8002 };
            using var wrapper = Wrap(native);
            var load = wrapper.Load;

            Assert.Throws<InvalidOperationException>(() => load.GetNodalLoads(Case(7), 11));
            Assert.Throws<InvalidOperationException>(() => load.GetNodalLoads(Case(7, LoadCaseType.ReferenceLoad), 11));
            native.ReferenceStatusOverride = true;
            Assert.Throws<InvalidOperationException>(() => load.GetNodalLoads(Case(7, LoadCaseType.ReferenceLoad), 11));
            native.PrimaryStatus = true;
            native.ActiveNumberOverride = 3;
            Assert.Throws<InvalidOperationException>(() => load.GetNodalLoads(Case(7), 11));
            Assert.That(native.Calls, Has.No.Member("nodal count 11"));
        }

        [Test]
        public void CopiesSignedComponentsFromReplacementSafeArraysInNativeRecordOrder()
        {
            var native = new NodalLoadNative
            {
                Replacement = Enumerable.Range(1, 6).Select(component =>
                {
                    Array column = Array.CreateInstance(typeof(double), new[] { 2 }, new[] { component });
                    column.SetValue(-component - 0.5, component);
                    column.SetValue(component + 0.25, component + 1);
                    return (object)column;
                }).ToArray()
            };
            using var wrapper = Wrap(native);
            var selected = Case(7);

            var loads = wrapper.Load.GetNodalLoads(selected, nId: 11);

            Assert.That(loads.Select(load => load.Forces.Fx), Is.EqualTo(new[] { -1.5, 1.25 }));
            Assert.That(loads.Select(load => load.Forces.Mz), Is.EqualTo(new[] { -6.5, 6.25 }));
            Assert.That(loads[0].LoadCase, Is.SameAs(selected));
            Assert.That(loads[1].LoadCase, Is.SameAs(selected));
            ((Array)native.Replacement![0]).SetValue(99d, 1);
            Assert.That(loads[0].Forces.Fx, Is.EqualTo(-1.5));
            loads[0].Forces.Mz = 11;
            Assert.That(loads[1].Forces.Mz, Is.EqualTo(6.25));
        }

        [Test]
        public void EmptyNodalReadReturnsAnOwnedListWithoutFetchingArrays()
        {
            var native = new NodalLoadNative { Count = 0 };
            using var wrapper = Wrap(native);
            var selected = Case(7);
            var first = wrapper.Load.GetNodalLoads(selected, 11);
            var second = wrapper.Load.GetNodalLoads(selected, 11);
            Assert.That(first, Is.Empty.And.Not.SameAs(second));
            Assert.That(native.Calls, Has.No.Member("nodal values 11"));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
        }

        [TestCase(-1)]
        [TestCase(100_001)]
        [TestCase(true)]
        public void InvalidCountsFailBeforeNodalArrayFetch(object count)
        {
            var native = new NodalLoadNative { Count = count };
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetNodalLoads(Case(7), 11));
            Assert.That(native.Calls, Has.No.Member("nodal values 11"));
        }

        [Test]
        public void RejectsChangedCountOrCaseAfterComponentRetrieval()
        {
            var native = new NodalLoadNative { CountAfterFetch = 3 };
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetNodalLoads(Case(7), 11));
            native.CountAfterFetch = null;
            native.SwitchAfterFetch = 3;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetNodalLoads(Case(7), 11));
        }

        [TestCase(-1)]
        [TestCase(false)]
        public void RejectsFailedOrNonIntegralFetchStatus(object status)
        {
            var native = new NodalLoadNative { FetchStatus = status };
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetNodalLoads(Case(7), 11));
        }

        [Test]
        public void RejectsUnwrittenAndMisShapedComponentArrays()
        {
            var native = new NodalLoadNative { LeaveLastColumnUnwritten = true };
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetNodalLoads(Case(7), 11));

            native.Replacement = Enumerable.Range(0, 6).Select(_ => (object)new[] { 1d, 2d }).ToArray();
            native.Replacement[4] = new[] { 1 };
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetNodalLoads(Case(7), 11));
        }

        [Test]
        public void LoadLeaseRejectsWrongThreadStaleBindingAndReentry()
        {
            var native = new NodalLoadNative();
            using var wrapper = Wrap(native);
            var original = wrapper.Load;
            Assert.Throws<InvalidOperationException>(() => Task.Run(() => original.SetLoadCaseActive(Case(7))).GetAwaiter().GetResult());
            wrapper.RefreshComObjects();
            Assert.Throws<InvalidOperationException>(() => original.GetNodalLoads(Case(7), 11));
            Assert.That(native.Calls, Is.Empty);

            native.OnCount = () => wrapper.Load.SetLoadCaseActive(Case(3));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetNodalLoads(Case(7), 11));
            Assert.That(native.Calls, Has.No.Member("activate primary 3"));
        }

        [Test]
        public void PreservesTheOriginalNativeException()
        {
            var failure = new COMException("Count failed.", unchecked((int)0x80004005));
            var native = new NodalLoadNative { OnCount = () => throw failure };
            using var wrapper = Wrap(native);
            Assert.That(Assert.Throws<COMException>(() => wrapper.Load.GetNodalLoads(Case(7), 11)), Is.SameAs(failure));
        }

        private static OpenStaadWrapper Wrap(NodalLoadNative native) => new(new NodalLoadRoot(native));

        private static LoadCase Case(int id, LoadCaseType family = LoadCaseType.PrimaryLoad) =>
            new(id, "Example", family);
    }
}
