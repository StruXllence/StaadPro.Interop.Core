using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class NodalLoadAssignment
    {
        internal static void Add(object binding, ILoadCase loadCase, IEnumerable<Node> nodes, Forces forces)
        {
            ArgumentNullException.ThrowIfNull(loadCase);
            ArgumentNullException.ThrowIfNull(nodes);
            ArgumentNullException.ThrowIfNull(forces);

            var (fx, fy, fz, mx, my, mz) = (forces.Fx, forces.Fy, forces.Fz, forces.Mx, forces.My, forces.Mz);
            if (!double.IsFinite(fx) || !double.IsFinite(fy) || !double.IsFinite(fz) ||
                !double.IsFinite(mx) || !double.IsFinite(my) || !double.IsFinite(mz))
                throw new ArgumentOutOfRangeException(nameof(forces), "All joint load components must be finite.");

            var ids = new List<int>();
            var seen = new HashSet<int>();
            int count = 0;
            foreach (Node node in nodes)
            {
                if (++count > LoadAssignmentBuffers.MaximumCount)
                    throw new ArgumentException("The node selection exceeds the supported size.", nameof(nodes));
                if (node == null)
                    throw new ArgumentException("The node selection contains a null entry.", nameof(nodes));

                int id = node.Id;
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(nodes));
                if (seen.Add(id))
                    ids.Add(id);
            }
            if (ids.Count == 0)
                throw new ArgumentException("Select at least one node.", nameof(nodes));

            int caseId = LoadCaseActivation.Activate(binding, loadCase);
            object result = ((dynamic)binding).AddNodalLoad(ids.ToArray(), fx, fy, fz, mx, my, mz);
            int status = NativeValues.ReadInt32(result, "AddNodalLoad status");
            if (status != 0 || LoadCaseActivation.ReadActiveCase(binding) != caseId)
                throw new InvalidOperationException($"OpenSTAAD could not confirm the joint load in load case {caseId} (status {status}). Inspect the model before retrying.");
        }
    }
}
