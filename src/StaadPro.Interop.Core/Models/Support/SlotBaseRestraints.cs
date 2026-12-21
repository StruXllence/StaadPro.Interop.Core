using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Enums.Support;

namespace StaadPro.Interop.Core.Models.Support
{
    /// <summary>Holds the six ordinary global restraints for one analytical node.</summary>
    public sealed class SlotBaseRestraints
    {
        /// <summary>Creates an ordinary global restraint from the six supplied degree-of-freedom values.</summary>
        /// <param name="node">Positive analytical node number.</param>
        /// <param name="fx">Global X translation restraint.</param>
        /// <param name="fy">Global Y translation restraint.</param>
        /// <param name="fz">Global Z translation restraint.</param>
        /// <param name="mx">Global X rotation restraint.</param>
        /// <param name="my">Global Y rotation restraint.</param>
        /// <param name="mz">Global Z rotation restraint.</param>
        /// <exception cref="ArgumentOutOfRangeException">The node number is nonpositive.</exception>
        public SlotBaseRestraints(int node, SlotDofRestraint fx, SlotDofRestraint fy, SlotDofRestraint fz,
            SlotDofRestraint mx, SlotDofRestraint my, SlotDofRestraint mz)
            : this(node, new[] { fx, fy, fz, mx, my, mz })
        {
        }

        private SlotBaseRestraints(int node, SlotDofRestraint[] degrees)
        {
            if (node <= 0)
                throw new ArgumentOutOfRangeException(nameof(node));
            Node = node;
            Degrees = Array.AsReadOnly(degrees);
        }

        /// <summary>Gets the positive analytical node ID.</summary>
        public int Node { get; }

        /// <summary>Gets the immutable restraints in FX, FY, FZ, MX, MY and MZ order.</summary>
        public IReadOnlyList<SlotDofRestraint> Degrees { get; }

        /// <summary>Converts six fixed-but release flags and spring stiffnesses into ordinary global restraints.</summary>
        /// <param name="nodeId">Positive analytical node number to record in the result.</param>
        /// <param name="releaseFlags">Exactly six flags in FX, FY, FZ, MX, MY and MZ order. True releases the corresponding degree.</param>
        /// <param name="springStiffnesses">Exactly six finite, nonnegative stiffnesses in the same order and in the model's expected units. Zero means no spring on that degree.</param>
        /// <returns>A detached restraint value that owns a snapshot of the six converted degrees.</returns>
        /// <remarks>
        /// <para>A degree with a positive stiffness becomes a spring. A degree with zero stiffness is released or fixed according to its flag.
        /// A release flag and positive stiffness on the same degree conflict.</para>
        /// <para>This conversion requires no STAAD session. Use <see cref="WithReleasedAxis"/> to free the intended sliding translation before constructing a <see cref="SlotSupport"/> if it is currently fixed or elastic.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Either input list is null.</exception>
        /// <exception cref="ArgumentException">A list has a length other than six or a degree is both released and elastic.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nodeId"/> is nonpositive, or a stiffness is nonfinite or negative.</exception>
        /// <example><code>
        /// var baseRestraints = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.FromFixedBut(
        ///     17, new[] { true, false, false, true, true, true }, new[] { 0.0, 2500.0, 0.0, 0.0, 0.0, 0.0 });
        /// System.Console.WriteLine(baseRestraints.Degrees[1].Stiffness);
        /// </code></example>
        public static SlotBaseRestraints FromFixedBut(int nodeId, IReadOnlyList<bool> releaseFlags,
            IReadOnlyList<double> springStiffnesses)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nodeId);
            ArgumentNullException.ThrowIfNull(releaseFlags);
            ArgumentNullException.ThrowIfNull(springStiffnesses);
            const int degreeCount = 6;
            if (releaseFlags.Count != degreeCount)
                throw new ArgumentException("Exactly six release flags are required.", nameof(releaseFlags));
            if (springStiffnesses.Count != degreeCount)
                throw new ArgumentException("Exactly six spring stiffnesses are required.", nameof(springStiffnesses));

            var degrees = new SlotDofRestraint[degreeCount];
            for (int index = 0; index < degrees.Length; index++)
            {
                bool released = releaseFlags[index];
                double stiffness = springStiffnesses[index];
                if (!double.IsFinite(stiffness) || stiffness < 0)
                    throw new ArgumentOutOfRangeException(nameof(springStiffnesses), $"Stiffness at index {index} must be finite and nonnegative.");
                if (released && stiffness > 0)
                    throw new ArgumentException($"Degree at index {index} cannot be both released and elastic.", nameof(springStiffnesses));

                degrees[index] = stiffness > 0 ? SlotDofRestraint.Spring(stiffness) :
                    released ? SlotDofRestraint.Released : SlotDofRestraint.Fixed;
            }

            return new SlotBaseRestraints(nodeId, degrees);
        }

        /// <summary>Imports a fixed-but definition as detached global restraints for a node.</summary>
        /// <param name="nodeId">Positive analytical node number for the imported restraints.</param>
        /// <param name="definition">The six release flags and spring stiffnesses in FX, FY, FZ, MX, MY and MZ order.</param>
        /// <returns>The node number and converted restraints with the original stiffness values and units.</returns>
        /// <remarks>Use this overload when a typed definition is available, for example after calling <see cref="ToFixedBut"/>.
        /// The three-parameter overload accepts the two lists directly. The import makes no STAAD calls and preserves all six
        /// degrees. Use <see cref="WithReleasedAxis"/> to free a sliding translation when preparing the open state.</remarks>
        /// <exception cref="ArgumentNullException"><paramref name="definition"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nodeId"/> is nonpositive.</exception>
        /// <example><code>
        /// var original = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(17, StaadPro.Interop.Core.Enums.GlobalAxis.X);
        /// var definition = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.ToFixedBut(original);
        /// var restored = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.FromFixedBut(nodeId: 19, definition: definition);
        /// Console.WriteLine(restored.Degrees[0].Kind);
        /// </code></example>
        public static SlotBaseRestraints FromFixedBut(int nodeId, FixedButSupportDefinition definition)
        {
            ArgumentNullException.ThrowIfNull(definition);
            return FromFixedBut(nodeId, definition.ReleaseFlags, definition.SpringStiffnesses);
        }

        /// <summary>Exports a global restraint value as a fixed-but definition.</summary>
        /// <param name="restraints">The six ordinary global restraints to export.</param>
        /// <returns>A detached definition with release flags and stiffnesses in FX, FY, FZ, MX, MY and MZ order.</returns>
        /// <remarks>Released degrees become true flags with zero stiffness. Fixed degrees have false flags and zero stiffness. Springs retain their supplied stiffnesses and use false release flags. This conversion performs no native access or unit conversion. Supply the node number separately when importing the definition with <see cref="FromFixedBut(int, FixedButSupportDefinition)"/>.</remarks>
        /// <exception cref="ArgumentNullException"><paramref name="restraints"/> is null.</exception>
        /// <example><code>
        /// var restraints = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(17, StaadPro.Interop.Core.Enums.GlobalAxis.X);
        /// var definition = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.ToFixedBut(restraints);
        /// System.Console.WriteLine(definition.ReleaseFlags[0]);
        /// </code></example>
        public static FixedButSupportDefinition ToFixedBut(SlotBaseRestraints restraints)
        {
            ArgumentNullException.ThrowIfNull(restraints);
            var releaseFlags = new bool[restraints.Degrees.Count];
            var springStiffnesses = new double[restraints.Degrees.Count];
            for (int index = 0; index < restraints.Degrees.Count; index++)
            {
                SlotDofRestraint degree = restraints.Degrees[index];
                releaseFlags[index] = degree.Kind == SlotDofKind.Released;
                springStiffnesses[index] = degree.Stiffness;
            }
            return new FixedButSupportDefinition(releaseFlags, springStiffnesses);
        }

        /// <summary>Imports an observed fixed, pinned or fixed-but support as detached global restraints.</summary>
        /// <param name="support">An observation whose global axes, model units and absence of directional spring overlays the caller has verified.</param>
        /// <returns>The observed node and six restraints in FX, FY, FZ, MX, MY and MZ order, preserving spring stiffnesses.</returns>
        /// <remarks>Each state must agree with its recorded stiffness. The conversion uses the supplied observation without calling STAAD.Pro or converting units. Use <see cref="WithReleasedAxis"/> to release a sliding translation before constructing a <see cref="SlotSupport"/>.</remarks>
        /// <exception cref="ArgumentNullException"><paramref name="support"/> is null.</exception>
        /// <exception cref="ArgumentException">The observed support type or a degree's state and stiffness cannot represent ordinary global restraints.</exception>
        /// <example><code>
        /// var release = new StaadPro.Interop.Core.Models.Support.SupportDof(
        ///     StaadPro.Interop.Core.Enums.Support.SupportDofState.Released, 0);
        /// var observation = new StaadPro.Interop.Core.Models.Support.SupportInformation(
        ///     17, StaadPro.Interop.Core.Enums.SupportType.FixedBut, release, default, default, default, default, default);
        /// var restraints = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.FromVerifiedPlainGlobalObservation(observation);
        /// Console.WriteLine(restraints.Degrees[0].Kind);
        /// </code></example>
        public static SlotBaseRestraints FromVerifiedPlainGlobalObservation(SupportInformation support)
        {
            ArgumentNullException.ThrowIfNull(support);
            if (support.Type is not (SupportType.Fixed or SupportType.Pinned or SupportType.FixedBut))
                throw new ArgumentException("Supply an ordinary fixed, pinned or fixed-but support.", nameof(support));

            return new SlotBaseRestraints(support.NodeId,
                Import(support.Fx), Import(support.Fy), Import(support.Fz),
                Import(support.Mx), Import(support.My), Import(support.Mz));

            static SlotDofRestraint Import(SupportDof degree) => degree.State switch
            {
                SupportDofState.Fixed when degree.SpringStiffness == 0 => SlotDofRestraint.Fixed,
                SupportDofState.Released when degree.SpringStiffness == 0 => SlotDofRestraint.Released,
                SupportDofState.Spring when double.IsFinite(degree.SpringStiffness) && degree.SpringStiffness > 0 =>
                    SlotDofRestraint.Spring(degree.SpringStiffness),
                _ => throw new ArgumentException("An observed degree has an incompatible state or spring stiffness.", nameof(support))
            };
        }

        /// <summary>Returns a copy with one global translation released.</summary>
        /// <param name="axis">Global translation to release.</param>
        /// <returns>A detached restraint for the same node. The five other restraints and their stiffnesses are preserved.</returns>
        /// <remarks>The selected translation becomes free, clearing any previous spring on that degree. This is an ordinary managed restraint and leaves the original value untouched.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The supplied axis is undefined.</exception>
        /// <example><code>
        /// var original = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(17, StaadPro.Interop.Core.Enums.GlobalAxis.X);
        /// var revised = original.WithReleasedAxis(StaadPro.Interop.Core.Enums.GlobalAxis.Y);
        /// System.Console.WriteLine(revised.Degrees[1].Kind);
        /// </code></example>
        public SlotBaseRestraints WithReleasedAxis(GlobalAxis axis)
        {
            int index = TranslationIndex(axis);
            var degrees = new SlotDofRestraint[Degrees.Count];
            for (int i = 0; i < degrees.Length; i++)
                degrees[i] = Degrees[i];
            degrees[index] = SlotDofRestraint.Released;
            return new SlotBaseRestraints(Node, degrees);
        }

        private static int TranslationIndex(GlobalAxis axis)
        {
            if (axis != GlobalAxis.X && axis != GlobalAxis.Y && axis != GlobalAxis.Z)
                throw new ArgumentOutOfRangeException(nameof(axis));
            return (int)axis;
        }

        /// <summary>Creates a guided pin that can translate along one global axis and rotate about all three axes.</summary>
        /// <param name="node">Positive analytical node number to record in the restraint value.</param>
        /// <param name="axis">Unrestrained global translation. The two perpendicular translations remain fixed.</param>
        /// <returns>A detached six-degree restraint with no springs or contact behavior.</returns>
        /// <remarks>Creating this value does not require a STAAD session or assign a support.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The node number is nonpositive or the axis is undefined.</exception>
        /// <example><code>
        /// var guided = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(17, StaadPro.Interop.Core.Enums.GlobalAxis.X);
        /// System.Console.WriteLine(guided.Degrees[0].Kind);
        /// </code></example>
        public static SlotBaseRestraints GuidedPin(int node, GlobalAxis axis)
        {
            int index = TranslationIndex(axis);
            var degrees = new[]
            {
                SlotDofRestraint.Fixed, SlotDofRestraint.Fixed, SlotDofRestraint.Fixed,
                SlotDofRestraint.Released, SlotDofRestraint.Released, SlotDofRestraint.Released
            };
            degrees[index] = SlotDofRestraint.Released;
            return new SlotBaseRestraints(node, degrees);
        }
    }
}
