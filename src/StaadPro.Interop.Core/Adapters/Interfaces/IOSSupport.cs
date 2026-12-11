using System;
using StaadPro.Interop.Core.Models.Support;

namespace StaadPro.Interop.Core.Adapters.Interfaces
{
    /// <summary>Creates and assigns ordinary linear supports in the active analytical model.</summary>
    public interface IOSSupport : IOSBase
    {
        /// <summary>Gets the captured native Support object for advanced, apartment-aware interoperation.</summary>
        /// <remarks>Raw access is outside managed operation validation. Do not use a captured binding after wrapper refresh/disposal.</remarks>
        dynamic ComObject { get; }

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
    }
}
