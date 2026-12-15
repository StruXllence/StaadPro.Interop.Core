using System;
using System.Linq;

namespace StaadPro.Interop.Core.Models.Support
{
    /// <summary>Checks the restraint configuration and solved states of sliding supports.</summary>
    public static class SlotAnalysis
    {
        /// <summary>Selects a modeling workflow for the supplied slot and analysis kind.</summary>
        /// <param name="slot">The sliding restraint and travel stops to classify.</param>
        /// <param name="analysis">The analysis kind being prepared.</param>
        /// <param name="preferMultilinear">Use an eligible multilinear spring for first-order static analysis when true.</param>
        /// <param name="requiresFriction">True when the model must represent friction at the slot.</param>
        /// <param name="movingOrObliqueReference">True when its reference moves or the sliding direction is oblique.</param>
        /// <param name="contactStateCanChange">True when the contact state can change during a linear dynamic or buckling case.</param>
        /// <returns>The selected workflow. First-order static can use an eligible multilinear spring. P-Delta static and explicit moving-load positions use separate static contact states. Fixed-state linear dynamic and buckling cases can be screened under a known contact state. Other cases require a contact solver.</returns>
        /// <remarks>Friction and moving or oblique references take precedence and require a contact solver. An assumed fixed state is a screening case. This method makes no model edits and performs no analysis.</remarks>
        /// <exception cref="ArgumentNullException">The slot is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The analysis kind is undefined.</exception>
        /// <example><code>
        /// var axis = StaadPro.Interop.Core.Enums.GlobalAxis.Y;
        /// var pin = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(17, axis);
        /// var slot = new StaadPro.Interop.Core.Models.Support.SlotSupport(pin, axis, null, new StaadPro.Interop.Core.Models.Support.SlotEnd(0.01, 2500));
        /// var route = StaadPro.Interop.Core.Models.Support.SlotAnalysis.SelectRoute(slot, StaadPro.Interop.Core.Models.Support.SlotAnalysisKind.FirstOrderStatic);
        /// System.Console.WriteLine(route);
        /// </code></example>
        public static SupportRoute SelectRoute(SlotSupport slot, SlotAnalysisKind analysis, bool preferMultilinear = true,
            bool requiresFriction = false, bool movingOrObliqueReference = false, bool contactStateCanChange = true)
        {
            if (slot == null)
                throw new ArgumentNullException(nameof(slot));
            if (!Enum.IsDefined(typeof(SlotAnalysisKind), analysis))
                throw new ArgumentOutOfRangeException(nameof(analysis));
            if (requiresFriction || movingOrObliqueReference)
                return SupportRoute.ContactSolver;

            return analysis switch
            {
                SlotAnalysisKind.FirstOrderStatic => preferMultilinear && CanUseMultilinear(slot)
                    ? SupportRoute.MultilinearStatic : SupportRoute.StaticContactStates,
                SlotAnalysisKind.PDeltaStatic or SlotAnalysisKind.MovingLoadStatic => SupportRoute.StaticContactStates,
                SlotAnalysisKind.LinearDynamic or SlotAnalysisKind.Buckling => contactStateCanChange
                    ? SupportRoute.ContactSolver : SupportRoute.FixedStateScreening,
                _ => SupportRoute.ContactSolver
            };
        }

        /// <summary>Checks the restraint and stop configuration for a single-axis multilinear spring.</summary>
        /// <param name="slot">The sliding support with a released translation and at least one travel stop.</param>
        /// <returns>True when every present stop is elastic and the six open-state degrees contain no springs. An absent stop permits free travel in its direction.</returns>
        /// <remarks>Use this check when choosing how to model the support. It examines the supplied values only. Confirm model stability and analysis-type compatibility separately.</remarks>
        /// <exception cref="ArgumentNullException">The slot is null.</exception>
        /// <example><code>
        /// var axis = StaadPro.Interop.Core.Enums.GlobalAxis.X;
        /// var open = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(17, axis);
        /// var stop = new StaadPro.Interop.Core.Models.Support.SlotEnd(0.01, 2500);
        /// var slot = new StaadPro.Interop.Core.Models.Support.SlotSupport(open, axis, null, stop);
        /// System.Console.WriteLine(StaadPro.Interop.Core.Models.Support.SlotAnalysis.CanUseMultilinear(slot));
        /// </code></example>
        public static bool CanUseMultilinear(SlotSupport slot)
        {
            if (slot == null)
                throw new ArgumentNullException(nameof(slot));

            return (slot.Negative == null || slot.Negative.Stiffness.HasValue)
                && (slot.Positive == null || slot.Positive.Stiffness.HasValue)
                && !slot.OpenSupport.Degrees.Any(degree => degree.Kind == SlotDofKind.Spring);
        }

        /// <summary>Checks whether a solved open or engaged state is consistent with the sliding support's clearances and reaction law.</summary>
        /// <param name="slot">The support with a defined global sliding axis and at least one travel stop.</param>
        /// <param name="state">The open, negative-stop or positive-stop state used for the solved model.</param>
        /// <param name="displacement">Signed displacement along the global sliding axis, in the same length units as the stops.</param>
        /// <param name="reaction">Signed support reaction on the structure along that axis, in force units consistent with the stiffnesses.</param>
        /// <param name="displacementTolerance">Finite nonnegative tolerance in the displacement units.</param>
        /// <param name="forceTolerance">Finite nonnegative tolerance in the reaction units.</param>
        /// <returns>Whether the solved state is admissible, a suggested state to check next, and an explanation of the governing criterion.</returns>
        /// <remarks>For an open state, checks travel and near-zero reaction. For an engaged state, checks that the stop is reached and the reaction opposes penetration. Rigid stops require prescribed travel within tolerance. Elastic stops require reaction consistent with stiffness times penetration. This is a single-state check using the supplied results. It performs no COM calls, analysis or model edits.</remarks>
        /// <exception cref="ArgumentNullException">The slot is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The state is undefined, a numeric input is nonfinite, or a tolerance is negative.</exception>
        /// <exception cref="ArgumentException">The requested engaged stop is absent.</exception>
        /// <exception cref="InvalidOperationException">The expected elastic reaction exceeds the representable numeric range.</exception>
        /// <example><code>
        /// var axis = StaadPro.Interop.Core.Enums.GlobalAxis.X;
        /// var pin = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(17, axis);
        /// var stop = new StaadPro.Interop.Core.Models.Support.SlotEnd(0.01, 2500);
        /// var slot = new StaadPro.Interop.Core.Models.Support.SlotSupport(pin, axis, null, stop);
        /// var check = StaadPro.Interop.Core.Models.Support.SlotAnalysis.CheckState(slot,
        ///     StaadPro.Interop.Core.Models.Support.SlotContactState.Positive, 0.012, -5, 1e-6, 1e-6);
        /// Console.WriteLine(check.IsAdmissible);
        /// </code></example>
        public static SlotStateCheck CheckState(SlotSupport slot, SlotContactState state, double displacement,
            double reaction, double displacementTolerance, double forceTolerance)
        {
            ArgumentNullException.ThrowIfNull(slot);
            ValidateFinite(displacement, nameof(displacement));
            ValidateFinite(reaction, nameof(reaction));
            SlotEnd stop = ValidateStateInputs(slot, state, displacementTolerance, forceTolerance);

            if (state == SlotContactState.Open)
            {
                if (slot.Negative is SlotEnd negative && -displacement - negative.Clearance > displacementTolerance)
                    return new SlotStateCheck(false, SlotContactState.Negative, "Negative clearance exceeded.");
                if (slot.Positive is SlotEnd positive && displacement - positive.Clearance > displacementTolerance)
                    return new SlotStateCheck(false, SlotContactState.Positive, "Positive clearance exceeded.");
                return new SlotStateCheck(Math.Abs(reaction) <= forceTolerance, state,
                    "The open state requires zero longitudinal reaction within tolerance.");
            }

            int sign = state == SlotContactState.Positive ? 1 : -1;
            double penetration = sign * displacement - stop.Clearance;
            if (sign * reaction > forceTolerance || penetration < -displacementTolerance)
                return new SlotStateCheck(false, SlotContactState.Open, "The assumed stop would pull or the clearance remains open.");
            if (!stop.Stiffness.HasValue)
                return new SlotStateCheck(Math.Abs(penetration) <= displacementTolerance, state,
                    "Rigid contact requires the prescribed travel within tolerance.");

            double expected = -sign * stop.Stiffness.Value * Math.Max(0, penetration);
            if (!double.IsFinite(expected))
                throw new InvalidOperationException("The expected elastic reaction is outside the representable range.");
            return new SlotStateCheck(Math.Abs(reaction - expected) <= forceTolerance, state,
                "Elastic contact requires reaction equal to stiffness times penetration.");
        }

        internal static SlotEnd ValidateStateInputs(SlotSupport slot, SlotContactState state,
            double displacementTolerance, double forceTolerance)
        {
            ArgumentNullException.ThrowIfNull(slot);
            ValidateFinite(displacementTolerance, nameof(displacementTolerance));
            ValidateFinite(forceTolerance, nameof(forceTolerance));
            ArgumentOutOfRangeException.ThrowIfNegative(displacementTolerance);
            ArgumentOutOfRangeException.ThrowIfNegative(forceTolerance);
            return state == SlotContactState.Open ? null : slot.GetContactStop(state);
        }

        private static void ValidateFinite(double value, string parameterName)
        {
            if (!double.IsFinite(value))
                throw new ArgumentOutOfRangeException(parameterName, "The value must be finite.");
        }
    }
}
