using System;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class SupportSettlementAssignmentTests
    {
        [TestCase(SettlementDirection.Fx, 1)]
        [TestCase(SettlementDirection.Fy, 2)]
        [TestCase(SettlementDirection.Fz, 3)]
        [TestCase(SettlementDirection.Mx, 4)]
        [TestCase(SettlementDirection.My, 5)]
        [TestCase(SettlementDirection.Mz, 6)]
        public void AssignsOneNodeWithTheSpecifiedDirectionAndScale(SettlementDirection direction, int directionCode)
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var loadCase = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);

            Assert.That(wrapper.Load.AddSupportSettlement(loadCase, 11, direction, -25), Is.SameAs(wrapper.Load));
            Assert.That(native.Calls, Does.Contain("activate primary 7"));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
            Assert.That(native.Writes, Is.EqualTo(1));
            Assert.That(native.Operation, Is.EqualTo("AddSupportDisplacement"));
            Assert.That(native.Ids, Is.EqualTo(new[] { 11 }));
            Assert.That(native.Direction, Is.EqualTo(directionCode));
            Assert.That(native.Values, Is.EqualTo(new[] { -0.025d }));
        }

        [Test]
        public void ValidatesSettlementBeforeActivation()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
            var unsupported = new LoadCase(7, "Unsupported", (LoadCaseType)99);

            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.AddSupportSettlement(null, 11, SettlementDirection.Fx, 0)).ParamName, Is.EqualTo("lc"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSupportSettlement(primary, 0, SettlementDirection.Fx, 0)).ParamName, Is.EqualTo("nodeId"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSupportSettlement(primary, 11, (SettlementDirection)7, 0)).ParamName, Is.EqualTo("direction"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddSupportSettlement(primary, 11, SettlementDirection.Fx, double.PositiveInfinity)).ParamName,
                Is.EqualTo("mmSettlement"));
            Assert.Throws<NotSupportedException>(() => load.AddSupportSettlement(unsupported, 11, SettlementDirection.Fx, 0));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void RejectsASettlementCaseMissingFromTheRequestedFamily()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var unavailable = new LoadCase(3, "Unavailable reference", LoadCaseType.ReferenceLoad);

            Assert.Throws<InvalidOperationException>(() =>
                wrapper.Load.AddSupportSettlement(unavailable, 11, SettlementDirection.Fx, 0));
            Assert.That(native.Writes, Is.Zero);
            Assert.That(native.Calls, Has.No.Member("activate reference 3"));
        }

        [TestCase(-1, null)]
        [TestCase(true, null)]
        [TestCase(0, 3)]
        public void ReportsAnUnconfirmedSettlementWithoutRetry(object reply, int? switchTo)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply, SwitchAfterWrite = switchTo };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var loadCase = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddSupportSettlement(loadCase, 11, SettlementDirection.Fz, 0));
            Assert.That(native.Writes, Is.EqualTo(1));
        }
    }
}
