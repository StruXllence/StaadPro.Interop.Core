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
            Assert.Throws<ArgumentNullException>(() => load.AddMemberLoad(lc, null, memberLoad));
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

        private sealed class UnsupportedLoad : MemberLoad { }
    }
}
