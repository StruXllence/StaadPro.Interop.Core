using System;
using System.Runtime.InteropServices;
using Microsoft.CSharp.RuntimeBinder;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Support;
using StaadPro.Interop.Core.Services.Geometry;
using StaadPro.Interop.Core.Services.Interop;
using StaadPro.Interop.Core.Services.Wrapper;

namespace StaadPro.Interop.Core.Adapters.Models
{
    /// <summary>Implements managed support operations using the active OpenSTAAD binding.</summary>
    public sealed class OSSupportAdapter : OSBaseAdapter, IOSSupport
    {
        /// <summary>Captures the native Support object from the supplied wrapper.</summary>
        /// <param name="wrapper">The wrapper exposing the required native binding.</param>
        /// <exception cref="ArgumentNullException">The wrapper is null.</exception>
        /// <exception cref="ArgumentException">The native Support binding is unavailable.</exception>
        public OSSupportAdapter(OpenStaadWrapper wrapper) : base(wrapper)
        {
            ComObject = (object)wrapper.RawSupport ?? throw new ArgumentException("The Support binding is unavailable.", nameof(wrapper));
        }
        /// <summary>Gets the native object captured when this adapter was constructed.</summary>
        public dynamic ComObject { get; }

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
        public void SetOneWaySpring2026(int node, GlobalAxis axis, bool compressionOnly) =>
            SetOneWaySpring2026(node, axis, compressionOnly ? OneWaySpringBehavior.CompressionOnly : OneWaySpringBehavior.TensionOnly);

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
        public void SetOneWaySpring2026(int node, GlobalAxis axis, OneWaySpringBehavior behavior)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(node);
            if (axis is not (GlobalAxis.X or GlobalAxis.Y or GlobalAxis.Z))
                throw new ArgumentOutOfRangeException(nameof(axis));
            if (behavior is not (OneWaySpringBehavior.CompressionOnly or OneWaySpringBehavior.TensionOnly))
                throw new ArgumentOutOfRangeException(nameof(behavior));

            Wrapper.UseSupportBinding(this, wrapper =>
            {
                const string requirement = "SetOneWaySpring2026 requires STAAD.Pro 2026.0.1 or later with the native SetSupportSpringBehavior member.";
                ApplicationVersion version = wrapper.StaadVersion;
                if (version == null || new Version(version.Major, version.Update, version.Revision) < new Version(26, 0, 1))
                    throw new NotSupportedException(requirement);

                dynamic support = wrapper.RawSupport;
                object states = new int[6], stiffnesses = new double[6];
                object info = support.GetSupportInformation(node, ref states, ref stiffnesses);
                int index = (int)axis;
                if (NativeValues.ReadInt32(info, "GetSupportInformation type") != 3 ||
                    ReadDegree<int>(states, index) != -1)
                    throw new InvalidOperationException($"Node {node} must have an ordinary FIXED BUT spring along global {axis}.");
                double stiffness = ReadDegree<double>(stiffnesses, index);
                if (!double.IsFinite(stiffness) || stiffness <= 0)
                    throw new InvalidOperationException($"Node {node} must have a positive finite spring stiffness along global {axis}.");

                int[] flags = new int[3];
                flags[index] = 1;
                object result;
                try
                {
                    result = support.SetSupportSpringBehavior((int)behavior, new[] { node }, flags);
                }
                catch (Exception error) when (error is RuntimeBinderException ||
                    error is COMException comError && BoundStaadModelServices.IsMissingMember(comError))
                {
                    throw new NotSupportedException(requirement, error);
                }

                bool accepted = result is bool flag ? flag : NativeValues.ReadInt32(result, "SetSupportSpringBehavior status") == 0;
                if (!accepted)
                    throw new InvalidOperationException($"OpenSTAAD did not accept the requested global {axis} spring behavior on node {node}.");
                return true;
            });
        }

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
        public int AssignOpenSlidingSupport(SlotSupport slot)
        {
            ArgumentNullException.ThrowIfNull(slot);
            return AssignNewLinearSupport(slot.OpenSupport);
        }

        private static T ReadDegree<T>(object buffer, int index)
        {
            if (buffer is not Array array || array.Rank != 1 || array.Length != 6 || array.GetType().GetElementType() != typeof(T))
                throw new InvalidOperationException("OpenSTAAD returned an invalid six-degree support array.");
            return (T)array.GetValue(array.GetLowerBound(0) + index);
        }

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
        public int AssignNewLinearSupport(SlotBaseRestraints definition)
        {
            ArgumentNullException.ThrowIfNull(definition);
            return Wrapper.UseSupportBinding(this, wrapper =>
            {
                object geometry = wrapper.RawGeometry;
                int node = definition.Node;
                if (geometry == null || Array.IndexOf(GeometryReader.ReadIds(geometry, GeometryReader.Entity.Nodes), node) < 0)
                    throw new InvalidOperationException($"Cannot find node {node} in the active analytical model.");

                dynamic support = wrapper.RawSupport;
                int currentType = NativeValues.ReadInt32((object)support.GetSupportType(node), "GetSupportType result");
                if (currentType < 0)
                    throw new InvalidOperationException($"OpenSTAAD could not determine the support type for node {node}.");
                if (currentType != 0)
                    throw new InvalidOperationException($"Node {node} already has a support.");

                var releases = new double[definition.Degrees.Count];
                var stiffnesses = new double[definition.Degrees.Count];
                for (int i = 0; i < definition.Degrees.Count; i++)
                {
                    SlotDofRestraint degree = definition.Degrees[i];
                    releases[i] = degree.Kind == SlotDofKind.Released ? 1d : 0d;
                    stiffnesses[i] = degree.Stiffness;
                }

                int id = NativeValues.ReadInt32((object)support.CreateSupportFixedBut(releases, stiffnesses), "CreateSupportFixedBut reference");
                if (id <= 0)
                    throw new InvalidOperationException("OpenSTAAD did not report a positive reference for the new support definition.");

                int status = NativeValues.ReadInt32((object)support.AssignSupportToNode(new[] { node }, id), "AssignSupportToNode status");
                if (status != 0)
                    throw new InvalidOperationException($"OpenSTAAD could not assign support {id} to node {node}. Status: {status}.");

                int type = NativeValues.ReadInt32((object)support.GetSupportType(node), "assigned support type");
                if (type is < 1 or > 3)
                    throw new InvalidOperationException($"OpenSTAAD did not report an ordinary linear support on node {node}.");

                object reference = 0, reportedType = type, states = new int[6], springs = new double[6];
                object reply = support.GetSupportInformationEx(node, ref reference, ref reportedType, ref states, ref springs);
                if (NativeValues.ReadInt32(reply, "GetSupportInformationEx result") != type ||
                    NativeValues.ReadInt32(reportedType, "GetSupportInformationEx type") != type ||
                    NativeValues.ReadInt32(reference, "GetSupportInformationEx reference") != id)
                    throw new InvalidOperationException($"OpenSTAAD could not verify support {id} on node {node}.");
                return id;
            });
        }
    }
}
