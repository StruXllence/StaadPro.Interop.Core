using System;
using System.Linq;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Enums.Support;
using StaadPro.Interop.Core.Models.Support;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture]
    public sealed class LinearSupportFormattingTests
    {
        [Test]
        public void CalculatesTheAxialAreaUsedByTheElasticStopCommands()
        {
            double area = StaadInput.CalculateAxialStopArea(stopStiffness: 2000, memberLength: 4, elasticModulus: 80000);
            Assert.That(area, Is.EqualTo(0.1).Within(1e-14));

            var axis = GlobalAxis.X;
            var open = SlotBaseRestraints.GuidedPin(21, axis);
            var slot = new SlotSupport(open, axis, null, new SlotEnd(0.125, 2000));
            var anchor = new AxialStopAnchor(41, 51, 2, 0, 0, 4, 80000);
            var commands = StaadInput.BuildContact(slot, SlotContactState.Positive, anchor);

            Assert.That(commands.Sections["PROPERTY_LINES"], Is.EqualTo("51 PRIS AX 0.1"));
        }

        [TestCase(0.0)]
        [TestCase(-1.0)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void RejectsAnInvalidAxialSizingInput(double invalid)
        {
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                StaadInput.CalculateAxialStopArea(invalid, 4, 80000)).ParamName, Is.EqualTo("stopStiffness"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                StaadInput.CalculateAxialStopArea(2000, invalid, 80000)).ParamName, Is.EqualTo("memberLength"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                StaadInput.CalculateAxialStopArea(2000, 4, invalid)).ParamName, Is.EqualTo("elasticModulus"));
        }

        [Test]
        public void RejectsAnAxialAreaOutsideDoublePrecision()
        {
            Assert.Throws<ArgumentException>(() => StaadInput.CalculateAxialStopArea(double.Epsilon, 1, double.MaxValue));
            Assert.Throws<ArgumentException>(() => StaadInput.CalculateAxialStopArea(double.MaxValue, 2, 1));
        }

        [Test, SetCulture("de-DE")]
        public void FormatsElasticStopBreakpointsInTheSameUnitsAsTheBuiltCurve()
        {
            var axis = GlobalAxis.Y;
            var open = SlotBaseRestraints.GuidedPin(21, axis);
            var slot = new SlotSupport(open, axis, new SlotEnd(0.125, 2500), new SlotEnd(0.2, 1875.5));

            Assert.That(StaadInput.FormatMultilinearSpringPoint(slot, SlotContactState.Negative), Is.EqualTo("-0.125 0"));
            Assert.That(StaadInput.FormatMultilinearSpringPoint(slot, SlotContactState.Positive), Is.EqualTo("0.2 1875.5"));
            Assert.That(StaadInput.BuildMultilinear(slot, 100).Sections[StaadInput.MultilinearBlock],
                Is.EqualTo("21 SPRINGS -0.1875 2500 -0.125 0 0.2 1875.5"));
        }

        [Test]
        public void ReusesTheSharedBreakpointWhenBothStopClearancesAreZero()
        {
            var axis = GlobalAxis.X;
            var open = SlotBaseRestraints.GuidedPin(17, axis);
            var slot = new SlotSupport(open, axis, new SlotEnd(0, 800), new SlotEnd(0, 1200));

            Assert.That(StaadInput.FormatMultilinearSpringPoint(slot, SlotContactState.Negative), Is.EqualTo("0 1200"));
            Assert.That(StaadInput.FormatMultilinearSpringPoint(slot, SlotContactState.Positive), Is.EqualTo("0 1200"));
            Assert.That(StaadInput.BuildMultilinear(slot, 100).Sections[StaadInput.MultilinearBlock],
                Is.EqualTo("17 SPRINGS -0.001 800 0 1200"));
        }

        [Test]
        public void RejectsUnavailableOrIneligibleMultilinearStopBreakpoints()
        {
            var axis = GlobalAxis.Z;
            var open = SlotBaseRestraints.GuidedPin(21, axis);
            var slot = new SlotSupport(open, axis, new SlotEnd(0.125, 2500), null);
            var rigidSlot = new SlotSupport(open, axis, new SlotEnd(0.125), null);

            Assert.Throws<ArgumentNullException>(() => StaadInput.FormatMultilinearSpringPoint(null, SlotContactState.Negative));
            Assert.Throws<ArgumentOutOfRangeException>(() => StaadInput.FormatMultilinearSpringPoint(slot, SlotContactState.Open));
            Assert.Throws<ArgumentException>(() => StaadInput.FormatMultilinearSpringPoint(slot, SlotContactState.Positive));
            Assert.Throws<ArgumentException>(() => StaadInput.FormatMultilinearSpringPoint(rigidSlot, SlotContactState.Negative));
        }

        [TestCase(SlotContactState.Negative, "21 FY -0.125")]
        [TestCase(SlotContactState.Positive, "21 FY 0.2")]
        [SetCulture("de-DE")]
        public void FormatsTheSignedRigidStopClearance(SlotContactState state, string expected)
        {
            var open = SlotBaseRestraints.GuidedPin(21, GlobalAxis.Y);
            var slot = new SlotSupport(open, GlobalAxis.Y, new SlotEnd(0.125), new SlotEnd(0.2));

            Assert.That(StaadInput.FormatSupportDisplacement(slot, state), Is.EqualTo(expected));
            Assert.That(StaadInput.BuildContact(slot, state).Sections["CASE_DISPLACEMENT_BLOCK"], Is.EqualTo(expected));
        }

        [Test]
        public void RejectsMissingAndElasticStopsForDirectDisplacementFormatting()
        {
            var open = SlotBaseRestraints.GuidedPin(21, GlobalAxis.Y);
            var slot = new SlotSupport(open, GlobalAxis.Y, null, new SlotEnd(0.2, 2500));

            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                StaadInput.FormatSupportDisplacement(null, SlotContactState.Positive)).ParamName, Is.EqualTo("slot"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                StaadInput.FormatSupportDisplacement(slot, SlotContactState.Open)).ParamName, Is.EqualTo("state"));
            Assert.That(Assert.Throws<ArgumentException>(() =>
                StaadInput.FormatSupportDisplacement(slot, SlotContactState.Negative)).ParamName, Is.EqualTo("state"));
            Assert.That(Assert.Throws<ArgumentException>(() =>
                StaadInput.FormatSupportDisplacement(slot, SlotContactState.Positive)).ParamName, Is.EqualTo("state"));

            var zero = new SlotSupport(open, GlobalAxis.Y, new SlotEnd(0), null);
            Assert.That(StaadInput.FormatSupportDisplacement(zero, SlotContactState.Negative), Is.EqualTo("21 FY 0"));
        }

        [Test, SetCulture("de-DE")]
        public void FormatsATypedFixedButDefinitionAtTheSuppliedNode()
        {
            var original = new SlotBaseRestraints(17, default, SlotDofRestraint.Spring(12.5), SlotDofRestraint.Released,
                SlotDofRestraint.Spring(8), default, SlotDofRestraint.Released);
            var definition = SlotBaseRestraints.ToFixedBut(original);

            Assert.That(StaadInput.FormatLinearSupport(nodeId: 29, definition: definition),
                Is.EqualTo("29 FIXED BUT FZ MZ KFY 12.5 KMX 8"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => StaadInput.FormatLinearSupport(29, null)).ParamName,
                Is.EqualTo("definition"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => StaadInput.FormatLinearSupport(0, definition)).ParamName,
                Is.EqualTo("nodeId"));
        }

        [Test]
        public void ImportsTheSixObservedGlobalDegreesInTheirOriginalOrder()
        {
            var released = new SupportDof(SupportDofState.Released, 0);
            var spring = new SupportDof(SupportDofState.Spring, 125);
            var rotation = new SupportDof(SupportDofState.Spring, 60);
            var observation = new SupportInformation(17, SupportType.FixedBut,
                released, spring, default, rotation, released, default);

            var restraints = SlotBaseRestraints.FromVerifiedPlainGlobalObservation(observation);
            Assert.That(restraints.Node, Is.EqualTo(17));
            Assert.That(restraints.Degrees, Is.EqualTo(new[]
            {
                SlotDofRestraint.Released, SlotDofRestraint.Spring(125), SlotDofRestraint.Fixed,
                SlotDofRestraint.Spring(60), SlotDofRestraint.Released, SlotDofRestraint.Fixed
            }));
        }

        [TestCase(SupportType.Inclined, SupportDofState.Fixed, 0)]
        [TestCase(SupportType.FixedBut, SupportDofState.Released, 1)]
        [TestCase(SupportType.FixedBut, SupportDofState.Spring, 0)]
        [TestCase(SupportType.FixedBut, SupportDofState.Spring, double.PositiveInfinity)]
        public void RejectsIncompatibleObservedTypesAndStiffnesses(SupportType type, SupportDofState state, double stiffness)
        {
            var observation = new SupportInformation(17, type,
                new SupportDof(state, stiffness), default, default, default, default, default);
            Assert.That(Assert.Throws<ArgumentException>(() => SlotBaseRestraints.FromVerifiedPlainGlobalObservation(observation)).ParamName,
                Is.EqualTo("support"));
        }

        [Test]
        public void ExportsFixedButRestraintsInNativeDegreeOrder()
        {
            var releases = new[] { false, true, false, true, false, false };
            var springs = new[] { 20d, 0, 0, 0, 30, 0 };
            var restraints = SlotBaseRestraints.FromFixedBut(17, releases, springs);

            var exported = SlotBaseRestraints.ToFixedBut(restraints);
            Assert.That(exported.ReleaseFlags, Is.EqualTo(releases));
            Assert.That(exported.SpringStiffnesses, Is.EqualTo(springs));
            Assert.That(SlotBaseRestraints.FromFixedBut(17, exported.ReleaseFlags, exported.SpringStiffnesses).Degrees,
                Is.EqualTo(restraints.Degrees));
            Assert.Throws<ArgumentNullException>(() => SlotBaseRestraints.ToFixedBut(null));
        }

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
        public void ImportsATypedDefinitionAtTheRequestedNode()
        {
            var original = new SlotBaseRestraints(17, SlotDofRestraint.Released, SlotDofRestraint.Spring(35),
                SlotDofRestraint.Fixed, SlotDofRestraint.Spring(8), SlotDofRestraint.Released, SlotDofRestraint.Fixed);
            var definition = SlotBaseRestraints.ToFixedBut(original);
            var imported = SlotBaseRestraints.FromFixedBut(nodeId: 29, definition: definition);

            Assert.That(imported.Node, Is.EqualTo(29));
            Assert.That(imported.Degrees, Is.EqualTo(original.Degrees));
            Assert.That(Assert.Throws<ArgumentNullException>(() => SlotBaseRestraints.FromFixedBut(29, null)).ParamName, Is.EqualTo("definition"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => SlotBaseRestraints.FromFixedBut(0, definition)).ParamName, Is.EqualTo("nodeId"));
        }

        [Test]
        public void ImportsFixedButWithTheOriginalDegreeOrderAndIndependentStorage()
        {
            bool[] releases = [false, true, false, true, false, false];
            double[] springs = [0, 0, 15, 0, 9, 0];
            var restraint = SlotBaseRestraints.FromFixedBut(17, releases, springs);
            releases[0] = true;
            springs[2] = 110;

            Assert.That(restraint.Node, Is.EqualTo(17));
            Assert.That(StaadInput.FormatLinearSupport(restraint), Is.EqualTo("17 FIXED BUT FY MX KFZ 15 KMY 9"));
            Assert.That(restraint.WithReleasedAxis(GlobalAxis.Z).Degrees[2].Kind, Is.EqualTo(SlotDofKind.Released));
            Assert.That(restraint.Degrees[2].Stiffness, Is.EqualTo(15));
        }

        [TestCase(-1d)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void RejectsInvalidFixedButSpringStiffness(double stiffness)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                SlotBaseRestraints.FromFixedBut(17, new bool[6], [0, 0, 0, 0, 0, stiffness]));
        }

        [Test]
        public void RejectsConflictingOrIncompleteFixedButDegrees()
        {
            Assert.Throws<ArgumentNullException>(() => SlotBaseRestraints.FromFixedBut(17, null, new double[6]));
            Assert.Throws<ArgumentException>(() => SlotBaseRestraints.FromFixedBut(17, new bool[5], new double[6]));
            Assert.Throws<ArgumentException>(() => SlotBaseRestraints.FromFixedBut(17, new bool[6], new double[7]));
            Assert.Throws<ArgumentException>(() =>
                SlotBaseRestraints.FromFixedBut(17, [true, false, false, false, false, false], [1, 0, 0, 0, 0, 0]));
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
