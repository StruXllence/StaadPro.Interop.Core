using System;
using System.Linq;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models.Support;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture]
    public sealed class LinearSupportFormattingTests
    {
        [Test]
        public void OmitsImplicitFixedDegreesAndQualifiesMissingInput()
        {
            var fixedSupport = new SlotBaseRestraints(17, default, default, default, default, default, default);
            Assert.That(StaadInput.FormatLinearSupport(fixedSupport), Is.EqualTo("17 FIXED"));
            Assert.Throws<ArgumentNullException>(() => StaadInput.FormatLinearSupport(null));
        }

        [Test]
        [SetCulture("fr-FR")]
        public void FormatsReleasesAndSpringsInOrderWithInvariantStiffness()
        {
            var spring = SlotDofRestraint.Spring(2.5e-8);
            var support = new SlotBaseRestraints(17, SlotDofRestraint.Fixed, spring, SlotDofRestraint.Released,
                SlotDofRestraint.Spring(1250.5), SlotDofRestraint.Fixed, SlotDofRestraint.Released);
            Assert.That(StaadInput.FormatLinearSupport(support), Is.EqualTo("17 FIXED BUT FZ MZ KFY 0.000000025 KMX 1250.5"));
            Assert.That(support.Degrees[1].Stiffness, Is.EqualTo(2.5e-8));
        }

        [Test]
        public void WrapsWholeSpringFieldsAndRejectsAnOversizedField()
        {
            var spring = SlotDofRestraint.Spring(1e20);
            var support = new SlotBaseRestraints(17, spring, spring, spring, spring, spring, spring);
            var lines = StaadInput.FormatLinearSupport(support).Split('\n');
            Assert.That(lines.Length, Is.GreaterThan(1));
            Assert.That(lines.All(line => line.Length <= 78), Is.True);
            Assert.That(lines.Take(lines.Length - 1).All(line => line.EndsWith(" -", StringComparison.Ordinal)), Is.True);
            Assert.That(string.Join(" ", lines).Replace(" -", ""), Is.EqualTo("17 FIXED BUT KFX 100000000000000000000 KFY 100000000000000000000 KFZ 100000000000000000000 KMX 100000000000000000000 KMY 100000000000000000000 KMZ 100000000000000000000"));

            var big = SlotDofRestraint.Spring(1e100);
            var oversized = new SlotBaseRestraints(17, big, default, default, default, default, default);
            Assert.Throws<ArgumentOutOfRangeException>(() => StaadInput.FormatLinearSupport(oversized));
        }

        [TestCase(GlobalAxis.X, "FX", "KFY", "KFZ")]
        [TestCase(GlobalAxis.Y, "FY", "KFX", "KFZ")]
        [TestCase(GlobalAxis.Z, "FZ", "KFX", "KFY")]
        [SetCulture("de-DE")]
        public void OpenCommandsReleaseTheRequestedAxisAndKeepTheOtherSprings(GlobalAxis axis,
            string release, string firstSpring, string secondSpring)
        {
            var spring = SlotDofRestraint.Spring(125.5);
            var fixedDof = SlotDofRestraint.Fixed;
            var support = new SlotBaseRestraints(17, spring, spring, spring, fixedDof, SlotDofRestraint.Released, fixedDof);
            var result = StaadInput.BuildOpen(support, axis);

            Assert.That(result.SupportNode, Is.EqualTo(17));
            Assert.That(result.ReactionNode, Is.EqualTo(17));
            Assert.That(result.AuxiliaryNode, Is.Null);
            Assert.That(result.AuxiliaryMember, Is.Null);
            Assert.That(result.Sections.Keys, Is.EqualTo(new[] { StaadInput.SupportLines }));
            Assert.That(result.Sections[StaadInput.SupportLines],
                Is.EqualTo($"17 FIXED BUT {release} MY {firstSpring} 125.5 {secondSpring} 125.5"));
            Assert.That(support.Degrees[(int)axis].Kind, Is.EqualTo(SlotDofKind.Spring));
        }

        [Test]
        public void OpenCommandsValidateNullAndInvalidAxis()
        {
            Assert.Throws<ArgumentNullException>(() => StaadInput.BuildOpen(null, GlobalAxis.X));
            var pin = SlotBaseRestraints.GuidedPin(17, GlobalAxis.X);
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => StaadInput.BuildOpen(pin, (GlobalAxis)3)).ParamName,
                Is.EqualTo("slidingAxis"));
        }

    }
}
