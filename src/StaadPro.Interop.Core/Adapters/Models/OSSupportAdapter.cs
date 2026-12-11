using System;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Support;
using StaadPro.Interop.Core.Services.Geometry;
using StaadPro.Interop.Core.Services.Interop;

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
