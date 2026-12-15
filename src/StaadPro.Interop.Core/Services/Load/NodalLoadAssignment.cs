using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class NodalLoadAssignment
    {
        private readonly record struct Components(double Fx, double Fy, double Fz, double Mx, double My, double Mz);
        private readonly record struct Assignment(int[] Nodes, Components Values);

        internal static void Add(object binding, ILoadCase loadCase, IEnumerable<Node> nodes, Forces forces)
        {
            ArgumentNullException.ThrowIfNull(loadCase);
            ArgumentNullException.ThrowIfNull(nodes);

            Components values = CaptureForces(forces, nameof(forces));
            int count = 0;
            int[] ids = LoadAssignmentBuffers.CaptureSelection(nodes, nameof(nodes), "node", ref count);
            int caseId = LoadCaseActivation.Activate(binding, loadCase);
            Write(binding, caseId, new Assignment(ids, values));
        }

        internal static void AddGroups(object binding, IEnumerable<LoadCaseAssignmentGroups<NodalLoad, Node>> grouped) =>
            LoadGroupAssignment.Add(binding, grouped, "node",
                static (load, ids) => new Assignment(ids, CaptureForces(load.Forces, nameof(grouped))), Write);

        private static Components CaptureForces(Forces forces, string parameter)
        {
            ArgumentNullException.ThrowIfNull(forces, parameter);
            var values = new Components(forces.Fx, forces.Fy, forces.Fz, forces.Mx, forces.My, forces.Mz);
            if (!double.IsFinite(values.Fx) || !double.IsFinite(values.Fy) || !double.IsFinite(values.Fz) ||
                !double.IsFinite(values.Mx) || !double.IsFinite(values.My) || !double.IsFinite(values.Mz))
                throw new ArgumentOutOfRangeException(parameter, "All joint load components must be finite.");
            return values;
        }

        private static void Write(object binding, int caseId, Assignment assignment)
        {
            var (fx, fy, fz, mx, my, mz) = assignment.Values;
            object result = ((dynamic)binding).AddNodalLoad(assignment.Nodes, fx, fy, fz, mx, my, mz);
            int status = NativeValues.ReadInt32(result, "AddNodalLoad status");
            if (status != 0 || LoadCaseActivation.ReadActiveCase(binding) != caseId)
                throw new InvalidOperationException($"OpenSTAAD could not confirm the joint load in load case {caseId} (status {status}). Inspect the model before retrying.");
        }
    }
}
