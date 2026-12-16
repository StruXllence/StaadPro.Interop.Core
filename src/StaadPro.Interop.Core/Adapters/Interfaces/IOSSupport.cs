using System;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models.Support;

namespace StaadPro.Interop.Core.Adapters.Interfaces
{
    /// <summary>Creates and assigns ordinary supports and qualifies one-way spring changes in the active analytical model.</summary>
    public interface IOSSupport : IOSBase
    {
        /// <summary>Gets the captured native Support object for advanced, apartment-aware interoperation.</summary>
        /// <remarks>Raw access is outside managed operation validation. Do not use a captured binding after wrapper refresh/disposal.</remarks>
        dynamic ComObject { get; }

        /// <summary>Sets the one-way behavior of an existing translational support spring.</summary>
        /// <param name="node">Positive analytical node number with an ordinary FIXED BUT support.</param>
        /// <param name="axis">Global X, Y or Z translation with a positive existing spring stiffness.</param>
        /// <param name="compressionOnly">Use true for compression-only behavior or false for tension-only behavior.</param>
        /// <remarks>
        /// Requires a STAAD.Pro server reporting version 2026.0.1 or later and exposing the native spring behavior setter.
        /// Validates the selected spring before sending the node and one global-axis flag. The command uses the
        /// existing stiffness and applies zero-clearance behavior. Native acknowledgement confirms command acceptance.
        /// Use a model compatible with one-way springs. Call on the wrapper's owning COM thread.
        /// Reacquire Support after refresh. Save and analyze explicitly, and inspect the model before retrying a failed dispatch.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The node is nonpositive or the axis is undefined.</exception>
        /// <exception cref="NotSupportedException">The STAAD.Pro version is older or unknown, or its binding lacks the setter.</exception>
        /// <exception cref="InvalidOperationException">The binding or selected spring is invalid, or the native response did not confirm acceptance.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation failed.</exception>
        /// <example><code>
        /// wrapper.Support.SetOneWaySpring2026(node: 11, axis: StaadPro.Interop.Core.Enums.GlobalAxis.X, compressionOnly: true);
        /// </code></example>
        void SetOneWaySpring2026(int node, GlobalAxis axis, bool compressionOnly);

        /// <summary>Sets the specified one-way behavior of an existing translational support spring.</summary>
        /// <param name="node">Positive analytical node number with an ordinary FIXED BUT support.</param>
        /// <param name="axis">Global X, Y or Z translation with an existing positive spring stiffness.</param>
        /// <param name="behavior">The <see cref="OneWaySpringBehavior.CompressionOnly"/> or <see cref="OneWaySpringBehavior.TensionOnly"/> behavior to apply.</param>
        /// <remarks>
        /// Requires STAAD.Pro 2026.0.1 or later with the native spring behavior setter available. Validates the
        /// selected spring and sends the node and one global-axis flag. Uses the current stiffness at zero clearance.
        /// Native acknowledgement confirms command acceptance. Call on the wrapper's owning COM thread and
        /// reacquire Support after refresh. Save and analyze separately, and inspect the model before retrying a failed dispatch.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The node is nonpositive, or the axis or behavior is undefined.</exception>
        /// <exception cref="NotSupportedException">The STAAD.Pro version is older or unknown, or the Support binding lacks the setter.</exception>
        /// <exception cref="InvalidOperationException">The binding or selected spring is invalid, or the native response did not confirm acceptance.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A required native operation failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required support query is unavailable.</exception>
        /// <example><code>
        /// wrapper.Support.SetOneWaySpring2026(node: 11, axis: StaadPro.Interop.Core.Enums.GlobalAxis.X,
        ///     behavior: StaadPro.Interop.Core.Models.Support.OneWaySpringBehavior.CompressionOnly);
        /// </code></example>
        void SetOneWaySpring2026(int node, GlobalAxis axis, OneWaySpringBehavior behavior);

        /// <summary>Creates an ordinary linear support and assigns it to one unsupported analytical node.</summary>
        /// <param name="definition">The existing target node and six global restraints in FX, FY, FZ, MX, MY and MZ order. Supply spring stiffnesses in force per length for translations and moment per rotation for rotations, using the active model's units.</param>
        /// <returns>The positive reference number of the definition verified on the target node.</returns>
        /// <remarks>
        /// Checks that the node exists and has no assigned support. OpenSTAAD creates a FIXED BUT definition from the release
        /// flags and spring constants, then assigns it to the node and reports the assigned definition reference. Reacquire
        /// the Support adapter after refresh and call on the wrapper's owning COM thread. If assignment or verification
        /// fails, a new definition may remain in the model. Inspect the model before retrying and save changes explicitly.
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="definition"/> is null.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, the node is missing or already supported, or creation, assignment or read-back failed.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native operation failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The binding lacks a required native operation.</exception>
        /// <example><code>
        /// var definition = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(11, StaadPro.Interop.Core.Enums.GlobalAxis.X);
        /// int reference = wrapper.Support.AssignNewLinearSupport(definition);
        /// Console.WriteLine(reference);
        /// </code></example>
        int AssignNewLinearSupport(SlotBaseRestraints definition);

        /// <summary>Assigns the open-state restraints of a sliding support to its analytical node.</summary>
        /// <param name="slot">The support definition whose open restraints free travel along the selected global translation.</param>
        /// <returns>The positive support definition reference verified on the node.</returns>
        /// <remarks>
        /// Use this when preparing the open state from an existing sliding support definition. The other five degrees
        /// and their stiffnesses come from the open restraints in the active model's units. This creates one ordinary
        /// linear support through <see cref="IOSSupport.AssignNewLinearSupport(SlotBaseRestraints)"/>. Travel stops are
        /// used by the contact workflow. The target node must exist and have no support. Call from the wrapper's owning
        /// COM thread. Check for a created definition if assignment or read-back fails, and save explicitly.
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="slot"/> is null.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or target node is invalid, or creation, assignment or read-back fails.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native operation is unavailable.</exception>
        /// <example><code>
        /// var axis = StaadPro.Interop.Core.Enums.GlobalAxis.X;
        /// var open = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(11, axis);
        /// var slot = new StaadPro.Interop.Core.Models.Support.SlotSupport(open, axis, null, new StaadPro.Interop.Core.Models.Support.SlotEnd(0.01));
        /// Console.WriteLine(wrapper.Support.AssignOpenSlidingSupport(slot));
        /// </code></example>
        int AssignOpenSlidingSupport(SlotSupport slot);
    }
}
