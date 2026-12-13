using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class DistributedMemberLoadTests
    {
        [Test]
        public void SeparatesNativeEndpointAndMidspanFieldsAndPreservesSpanDistances() =>
            DistributedMemberLoadFixture.Verify();

        [Test]
        public void ReturnsIndependentEmptyListsWithoutFetchingAssignments()
        {
            var native = new DistributedMemberLoadNative { Count = 0 };
            using var wrapper = Wrap(native);
            var selected = new LoadCase(7);
            var linear = wrapper.Load.GetMemberLinearVaryingLoads(selected, 13);
            var trap = wrapper.Load.GetMemberTrapezoidalLoads(selected, 13);
            Assert.That(linear, Is.Empty.And.Not.SameAs(wrapper.Load.GetMemberLinearVaryingLoads(selected, 13)));
            Assert.That(trap, Is.Empty.And.Not.SameAs(wrapper.Load.GetMemberTrapezoidalLoads(selected, 13)));
            Assert.That(native.Calls, Has.No.Member("linear values 13").And.No.Member("trapezoidal values 13"));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
        }

        [Test]
        public void RejectsInvalidMembersAndCasesBeforeAssignmentDispatch()
        {
            var native = new DistributedMemberLoadNative();
            using var wrapper = Wrap(native);
            var load = wrapper.Load;
            Assert.Throws<ArgumentOutOfRangeException>(() => load.GetMemberLinearVaryingLoads(new LoadCase(7), 0));
            Assert.Throws<ArgumentNullException>(() => load.GetMemberTrapezoidalLoads(null, 13));
            Assert.Throws<NotSupportedException>(() => load.GetMemberLinearVaryingLoads(new LoadCase(7, "", LoadCaseType.LoadCombination), 13));
            Assert.That(native.Calls, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => load.GetMemberTrapezoidalLoads(new LoadCase(17), 13));
            Assert.That(native.Calls, Has.No.Member("trapezoidal count 13"));
        }

        [TestCase(-1)]
        [TestCase(100_001)]
        [TestCase(true)]
        public void RejectsInvalidCountsBeforeFetching(object count)
        {
            var native = new DistributedMemberLoadNative { Count = count };
            using var wrapper = Wrap(native);
            var selected = new LoadCase(7);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberLinearVaryingLoads(selected, 13));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberTrapezoidalLoads(selected, 13));
            Assert.That(native.Calls, Has.No.Member("linear values 13").And.No.Member("trapezoidal values 13"));
        }

        [TestCase(-1)]
        [TestCase(false)]
        public void RequiresIntegralZeroForFetchStatus(object status)
        {
            var native = new DistributedMemberLoadNative { FetchStatus = status };
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberLinearVaryingLoads(new LoadCase(7), 13));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberTrapezoidalLoads(new LoadCase(7), 13));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
        }

        [Test]
        public void RejectsChangesInActiveCaseAndAssignmentCount()
        {
            var native = new DistributedMemberLoadNative();
            using var wrapper = Wrap(native);
            var selected = new LoadCase(7);
            native.OnCount = () => native.ActiveNumberOverride = 3;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberLinearVaryingLoads(selected, 13));
            Assert.That(native.Calls, Has.No.Member("linear values 13"));

            native.OnCount = null;
            native.ActiveNumberOverride = null;
            native.CountAfterFetch = 3;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberTrapezoidalLoads(selected, 13));
            Assert.That(native.Calls, Has.Member("trapezoidal values 13"));

            native.CountAfterFetch = null;
            native.SwitchAfterFetch = 3;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberLinearVaryingLoads(selected, 13));
            Assert.That(native.Calls, Has.Member("linear values 13"));
        }

        [Test]
        public void CopiesNonzeroLowerBoundColumnsInOrder()
        {
            Array endPositions = Column(-7, 4.5, 0d);
            var native = new DistributedMemberLoadNative
            {
                Columns = [Column(-3, 8, 8), Column(2, -3d, 9d), Column(1, 6d, -1d), Column(9, 1.25, 0d), endPositions]
            };
            using var wrapper = Wrap(native);
            var selected = new LoadCase(7);
            var records = wrapper.Load.GetMemberTrapezoidalLoads(selected, 13);

            Assert.That(records.Select(item => item.Direction), Is.EqualTo(new[] { LoadDirection.ProjectedY, LoadDirection.ProjectedY }));
            Assert.That(records.Select(item => item.WStart), Is.EqualTo(new[] { -3d, 9d }));
            Assert.That(records.Select(item => item.WEnd), Is.EqualTo(new[] { 6d, -1d }));
            Assert.That(records.Select(item => item.SPosition), Is.EqualTo(new[] { 1.25, 0d }));
            Assert.That(records.Select(item => item.EPosition), Is.EqualTo(new[] { 4.5, 0d }));
            Assert.That(records.All(item => ReferenceEquals(item.LoadCase, selected)), Is.True);
            endPositions.SetValue(99d, -7);
            records[1].SPosition = 2;
            Assert.That(records[0].EPosition, Is.EqualTo(4.5));
            Assert.That(records[0].SPosition, Is.EqualTo(1.25));
        }

        [Test]
        public void RejectsUnknownDirectionsAndInvalidIntensityOrDistanceColumns()
        {
            var native = new DistributedMemberLoadNative
            {
                Columns = [new[] { 2, 0 }, new[] { 1d, 2d }, new[] { 3d, 4d }, new[] { 5d, 6d }, new[] { 0d, 1d }]
            };
            using var wrapper = Wrap(native);
            var selected = new LoadCase(7);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberLinearVaryingLoads(selected, 13));
            native.Columns[0] = new[] { 2, 10 };
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberTrapezoidalLoads(selected, 13));

            native.Columns[0] = new[] { 1, 3 };
            native.Columns[3] = new[] { 0d, double.NaN };
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberLinearVaryingLoads(selected, 13));
            native.Columns[3] = new[] { 0, 1 };
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberTrapezoidalLoads(selected, 13));
            native.Columns[3] = new[] { 0d, 1d };
            native.Columns[4] = new double[1, 2];
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberTrapezoidalLoads(selected, 13));
        }

        [Test]
        public void RejectsStaleBindingsAndPreservesNativeExceptions()
        {
            var native = new DistributedMemberLoadNative();
            using var wrapper = Wrap(native);
            var original = wrapper.Load;
            wrapper.RefreshComObjects();
            Assert.Throws<InvalidOperationException>(() => original.GetMemberLinearVaryingLoads(new LoadCase(7), 13));
            Assert.That(native.Calls, Is.Empty);

            var failure = new COMException("Count failed.", unchecked((int)0x80004005));
            native.OnCount = () => throw failure;
            Assert.That(Assert.Throws<COMException>(() => wrapper.Load.GetMemberTrapezoidalLoads(new LoadCase(7), 13)), Is.SameAs(failure));
        }

        private static Array Column<T>(int lowerBound, T first, T second)
        {
            var array = Array.CreateInstance(typeof(T), new[] { 2 }, new[] { lowerBound });
            array.SetValue(first, lowerBound);
            array.SetValue(second, lowerBound + 1);
            return array;
        }

        private static OpenStaadWrapper Wrap(DistributedMemberLoadNative native) => new(new NodalLoadRoot(native));
    }
}
