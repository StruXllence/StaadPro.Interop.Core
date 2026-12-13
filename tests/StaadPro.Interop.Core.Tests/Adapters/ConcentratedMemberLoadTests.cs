using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class ConcentratedMemberLoadTests
    {
        [Test]
        public void PreservesPointLoadFieldsCaseFamilyAndPublicSignatures() =>
            ConcentratedMemberLoadFixture.Verify();

        [TestCase(false)]
        [TestCase(true)]
        public void RejectsInvalidArgumentsAndMissingFamilyMembership(bool moments)
        {
            var native = new ConcentratedMemberLoadNative();
            using var wrapper = Wrap(native);
            IOSLoad load = wrapper.Load;
            Assert.Throws<ArgumentOutOfRangeException>(() => Read(load, Case(), moments, 0));
            Assert.Throws<ArgumentNullException>(() => Read(load, null, moments));
            Assert.Throws<ArgumentOutOfRangeException>(() => Read(load, new LoadCase(0), moments));
            Assert.Throws<NotSupportedException>(() => Read(load, new LoadCase(7, "Combination", LoadCaseType.LoadCombination), moments));
            Assert.That(native.Calls, Is.Empty);

            Assert.Throws<InvalidOperationException>(() => Read(load, new LoadCase(17), moments));
            Assert.That(native.Calls, Is.EqualTo(new[] { "primary count", "primary IDs", "primary count" }));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ReturnsFreshEmptyListsWithoutFetchingArrays(bool moments)
        {
            var native = new ConcentratedMemberLoadNative { Count = 0 };
            using var wrapper = Wrap(native);
            var first = Read(wrapper.Load, Case(), moments);
            var second = Read(wrapper.Load, Case(), moments);
            Assert.That(first, Is.Empty.And.Not.SameAs(second));
            Assert.That(native.Calls, Does.Not.Contain("force values 13").And.Not.Contain("moment values 13"));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
        }

        [TestCase(-1)]
        [TestCase(100_001)]
        [TestCase(true)]
        public void RejectsInvalidNativeCountsBeforeFetching(object count)
        {
            var native = new ConcentratedMemberLoadNative { Count = count };
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13));
            Assert.That(native.Calls, Does.Not.Contain("force values 13"));
        }

        [TestCase(-1)]
        [TestCase(false)]
        public void RequiresAnIntegralZeroFetchStatus(object status)
        {
            var native = new ConcentratedMemberLoadNative { FetchStatus = status };
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedMoments(Case(), 13));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
        }

        [Test]
        public void RejectsCaseChangesBeforeOrAfterFetchAndCountChangesAfterFetch()
        {
            var native = new ConcentratedMemberLoadNative();
            using var wrapper = Wrap(native);
            native.OnCount = () => native.ActiveNumberOverride = 3;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13));
            Assert.That(native.Calls, Does.Not.Contain("force values 13"));

            native.OnCount = null;
            native.ActiveNumberOverride = null;
            native.CountAfterFetch = 3;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13));
            Assert.That(native.Calls, Does.Contain("force values 13"));

            native.CountAfterFetch = null;
            native.SwitchAfterFetch = 3;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedMoments(Case(), 13));
            Assert.That(native.Calls, Does.Contain("moment values 13"));
        }

        [Test]
        public void ReadsReplacementArraysWithIndependentLowerBoundsAndPreservesProjectedCodes()
        {
            Array axes = Column(-3, 8, 8);
            Array magnitudes = Column(4, -12.0, 0.0);
            var native = new ConcentratedMemberLoadNative
            {
                MemberColumns = [axes, magnitudes, Column(0, 0.0, 1.75), Column(9, -0.125, 0.75)]
            };
            using var wrapper = Wrap(native);

            var results = wrapper.Load.GetMemberConcentratedLoads(Case(), 13);
            Assert.That(results.Select(item => item.Direction), Is.EqualTo(new[] { LoadDirection.ProjectedY, LoadDirection.ProjectedY }));
            Assert.That(results.Select(item => item.Magnitude), Is.EqualTo(new[] { -12d, 0d }));
            Assert.That(results.Select(item => item.Position), Is.EqualTo(new[] { 0d, 1.75d }));
            Assert.That(results.Select(item => item.Eccentricity), Is.EqualTo(new[] { -0.125d, 0.75d }));
            magnitudes.SetValue(99d, 4);
            axes.SetValue(1, -3);
            results[1].Position = 2;
            Assert.That(results[0].Magnitude, Is.EqualTo(-12d));
            Assert.That(results[0].Direction, Is.EqualTo(LoadDirection.ProjectedY));
            Assert.That(results[0].Position, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(10)]
        public void RejectsUnwrittenOrUnknownDirectionCodes(int axis)
        {
            var native = new ConcentratedMemberLoadNative
            {
                MemberColumns = [new[] { 1, axis }, new[] { 2d, 3d }, new[] { 0d, 1d }, new[] { 0d, 0d }]
            };
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedMoments(Case(), 13));
        }

        [Test]
        public void RejectsUnwrittenBuffersAndMalformedReplacementColumns()
        {
            var native = new ConcentratedMemberLoadNative { LeaveDirectionUnwritten = true };
            using var wrapper = Wrap(native);
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13));
            native.LeaveDirectionUnwritten = false;
            native.LeaveOffsetUnwritten = true;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13));

            native.MemberColumns = [new[] { 1, 2 }, new[] { 2d, 3d }, new[] { 0d, 1d }, new[] { 0d, 0d }];
            native.MemberColumns[0] = new[] { 1L, 2L };
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13));
            native.MemberColumns[0] = new[] { 1, 2 };
            native.MemberColumns[1] = new double[1, 2];
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13));
            native.MemberColumns[1] = new[] { 2d };
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13));
            native.MemberColumns[1] = new[] { 2d, double.PositiveInfinity };
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13));
        }

        [Test]
        public void PreservesTheNativeExceptionAndUsesTheLoadLease()
        {
            var native = new ConcentratedMemberLoadNative();
            using var wrapper = Wrap(native);
            var adapter = wrapper.Load;
            Assert.Throws<InvalidOperationException>(() => Task.Run(() => adapter.GetMemberConcentratedLoads(Case(), 13)).GetAwaiter().GetResult());
            wrapper.RefreshComObjects();
            Assert.Throws<InvalidOperationException>(() => adapter.GetMemberConcentratedMoments(Case(), 13));
            Assert.That(native.Calls, Is.Empty);

            native.OnCount = () => wrapper.Load.SetLoadCaseActive(new LoadCase(3));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.GetMemberConcentratedMoments(Case(), 13));
            Assert.That(native.Calls, Does.Not.Contain("activate primary 3"));

            var failure = new COMException("Native count failed.", unchecked((int)0x80004005));
            native.OnCount = () => throw failure;
            Assert.That(Assert.Throws<COMException>(() => wrapper.Load.GetMemberConcentratedLoads(Case(), 13)), Is.SameAs(failure));
        }

        private static IReadOnlyList<MemberLoad> Read(IOSLoad load, ILoadCase lc, bool moments, int id = 13) =>
            moments ? load.GetMemberConcentratedMoments(lc, id) : load.GetMemberConcentratedLoads(lc, id);

        private static Array Column<T>(int lowerBound, T first, T second)
        {
            var column = Array.CreateInstance(typeof(T), new[] { 2 }, new[] { lowerBound });
            column.SetValue(first, lowerBound);
            column.SetValue(second, lowerBound + 1);
            return column;
        }

        private static OpenStaadWrapper Wrap(ConcentratedMemberLoadNative native) => new(new NodalLoadRoot(native));
        private static LoadCase Case() => new(7);
    }
}
