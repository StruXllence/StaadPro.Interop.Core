using System;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models.Support;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture]
    public sealed class SlotAnalysisTests
    {
        [Test]
        public void AllowsElasticStopsAndFreeTravelOnEitherSide()
        {
            var pin = SlotBaseRestraints.GuidedPin(17, GlobalAxis.X);
            var elastic = new SlotEnd(0, 2500);
            Assert.That(SlotAnalysis.CanUseMultilinear(new SlotSupport(pin, GlobalAxis.X, elastic, elastic)), Is.True);
            Assert.That(SlotAnalysis.CanUseMultilinear(new SlotSupport(pin, GlobalAxis.X, elastic, null)), Is.True);
            Assert.That(SlotAnalysis.CanUseMultilinear(new SlotSupport(pin, GlobalAxis.X, null, elastic)), Is.True);
        }

        [Test]
        public void RejectsRigidStopsAndExistingOpenStateSprings()
        {
            var pin = SlotBaseRestraints.GuidedPin(17, GlobalAxis.X);
            var elastic = new SlotEnd(0.01, 2500);
            var rigid = new SlotEnd(0.02);
            var sprung = new SlotBaseRestraints(17, SlotDofRestraint.Released, default, default,
                default, default, SlotDofRestraint.Spring(125));
            Assert.That(SlotAnalysis.CanUseMultilinear(new SlotSupport(pin, GlobalAxis.X, elastic, rigid)), Is.False);
            Assert.That(SlotAnalysis.CanUseMultilinear(new SlotSupport(pin, GlobalAxis.X, rigid, elastic)), Is.False);
            Assert.That(SlotAnalysis.CanUseMultilinear(new SlotSupport(sprung, GlobalAxis.X, elastic, null)), Is.False);
            Assert.Throws<ArgumentNullException>(() => SlotAnalysis.CanUseMultilinear(null));
        }
    }
}
