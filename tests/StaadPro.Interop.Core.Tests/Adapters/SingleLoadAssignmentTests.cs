using System;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class SingleLoadAssignmentTests
    {
        [Test]
        public void UsesOneExactNativeWritePerAssignmentInBothCaseFamilies() =>
            SingleLoadAssignmentFixture.Verify();

        [Test]
        public void PreservesBatchOrderAndSeparateRepeatedAssignments() =>
            SingleLoadAssignmentFixture.VerifyBatches();

        [TestCase(false)]
        [TestCase(true)]
        public void ValidatesLaterGroupsBeforeTheFirstWrite(bool invalidPayload)
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var beam = new Beam { Id = 13 };
            var first = new MemberConcentratedLoad(LoadDirection.GlobalY, -2, 1);
            var later = new MemberConcentratedLoad(LoadDirection.GlobalY, invalidPayload ? double.NaN : -3, 1);
            var groups = new[] { Group(new LoadCase(7), beam, first), Group(new LoadCase(99), beam, later) };

            if (invalidPayload)
                Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Load.AddMemberLoadsFromGroupsByLoadCase(groups));
            else
                Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddMemberLoadsFromGroupsByLoadCase(groups));
            Assert.That(native.Writes, Is.Zero);
            Assert.That(native.ActiveCase, Is.EqualTo(3));
        }

        [Test]
        public void StopsAtTheFirstFailedWriteWithoutRetrying()
        {
            var native = new SingleLoadAssignmentNative { FailOnWrite = 2 };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var beam = new Beam { Id = 13 };
            var definition = new MemberConcentratedLoad(LoadDirection.GlobalY, -2, 1);
            var groups = new[] { Group(new LoadCase(3), beam, definition), Group(new LoadCase(7), beam, definition),
                Group(new LoadCase(17, "Reference", LoadCaseType.ReferenceLoad), beam, definition) };

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddMemberLoadsFromGroupsByLoadCase(groups));
            Assert.That(native.Writes, Is.EqualTo(2));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
            Assert.That(native.ReferenceActive, Is.False);
        }

        [Test]
        public void RejectsInvalidInputsBeforeNativeAccess()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            var lc = new LoadCase(7);
            var beam = new Beam { Id = 13 };
            var memberLoad = new MemberConcentratedLoad(LoadDirection.LocalX, 1, 2);

            Assert.Throws<ArgumentNullException>(() => load.AddNodalLoad(lc, node: null, new Forces()));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddNodalLoad(lc, new Node(), new Forces()));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddNodalLoad(lc, new Node { Id = 11 }, new Forces { Mz = double.NaN }));

            Assert.Throws<ArgumentNullException>(() => load.AddMemberLoad(null, beam, memberLoad));
            Assert.Throws<ArgumentNullException>(() => load.AddMemberLoad(lc, beam: null, ml: memberLoad));
            Assert.Throws<ArgumentNullException>(() => load.AddMemberLoad(lc, beam, null));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddMemberLoad(lc, new Beam(), memberLoad));
            Assert.Throws<NotSupportedException>(() => load.AddMemberLoad(lc, beam, new UnsupportedLoad()));
            memberLoad.Direction = (LoadDirection)10;
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddMemberLoad(lc, beam, memberLoad));
            memberLoad.Direction = LoadDirection.LocalY;
            memberLoad.Eccentricity = double.PositiveInfinity;
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddMemberLoad(lc, beam, memberLoad));
            Assert.That(native.Calls, Is.Empty);
            Assert.That(native.Writes, Is.Zero);
        }

        [TestCase(-8001, null)]
        [TestCase(true, null)]
        [TestCase(0, 3)]
        public void RequiresIntegralZeroAndTheSameActiveCaseWithoutRetry(object reply, int? changedCase)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply, SwitchAfterWrite = changedCase };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var lc = new LoadCase(7);
            var beam = new Beam { Id = 13 };
            var memberLoad = new MemberLinearVaryingLoad(LoadDirection.LocalY, -4, 3, 7);

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddMemberLoad(lc, beam, memberLoad));
            Assert.That(native.Writes, Is.EqualTo(1));

            native.PrimaryStatus = false;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddMemberLoad(lc, beam, memberLoad));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        private static LoadCaseAssignmentGroups<MemberLoad, Beam> Group(ILoadCase loadCase, Beam beam, MemberLoad load) =>
            new(loadCase, [new LoadAssignmentGroup<MemberLoad, Beam>(load, [beam])]);

        private sealed class UnsupportedLoad : MemberLoad { }
    }
}
