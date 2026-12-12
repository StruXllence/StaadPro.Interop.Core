using System;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Services.Interop;

namespace StaadPro.Interop.Core.Services.Load
{
    internal static class EnforcedSupportDisplacement
    {
        internal static void Add(object loadBinding, object supportBinding, int node, int primaryLoadCase, GlobalAxis axis, double displacement)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(node);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(primaryLoadCase);
            if (axis is not (GlobalAxis.X or GlobalAxis.Y or GlobalAxis.Z))
                throw new ArgumentOutOfRangeException(nameof(axis));
            if (!double.IsFinite(displacement))
                throw new ArgumentOutOfRangeException(nameof(displacement));
            if (supportBinding == null)
                throw new InvalidOperationException("The Support binding is unavailable.");

            ValidateSupport(supportBinding, node, axis);
            if (Array.IndexOf(LoadCaseMetadataReader.ReadIds(loadBinding, LoadCaseType.PrimaryLoad), primaryLoadCase) < 0)
                throw new InvalidOperationException($"OpenSTAAD has no primary load case {primaryLoadCase}.");

            dynamic load = loadBinding;
            object activation = load.SetLoadActive(primaryLoadCase);
            bool active = activation is bool flag ? flag : NativeValues.ReadInt32(activation, "SetLoadActive result") is 1 or -1;
            if (!active || NativeValues.ReadInt32((object)load.GetActiveLoad(), "active case number") != primaryLoadCase)
                throw new InvalidOperationException($"OpenSTAAD could not activate primary load case {primaryLoadCase}.");

            object reply = load.AddSupportDisplacement(new[] { node }, (int)axis + 1, displacement);
            int status = NativeValues.ReadInt32(reply, "AddSupportDisplacement status");
            int currentCase = NativeValues.ReadInt32((object)load.GetActiveLoad(), "active case number");
            if (status != 0 || currentCase != primaryLoadCase)
                throw new InvalidOperationException($"OpenSTAAD could not confirm the support displacement in primary load case {primaryLoadCase}. Inspect the active model before retrying.");
        }

        private static void ValidateSupport(dynamic support, int node, GlobalAxis axis)
        {
            int type = NativeValues.ReadInt32((object)support.GetSupportType(node), "GetSupportType result");
            if (type is not (4 or 5))
                throw new InvalidOperationException($"Node {node} must have an enforced support.");
            if (type == 4)
                return;

            object states = new[] { int.MinValue, int.MinValue, int.MinValue, int.MinValue, int.MinValue, int.MinValue };
            object springs = new double[6];
            object reply = support.GetSupportInformation(node, ref states, ref springs);
            if (NativeValues.ReadInt32(reply, "GetSupportInformation type") != type ||
                states is not Array degrees || degrees.Rank != 1 || degrees.Length != 6 ||
                degrees.GetType().GetElementType() != typeof(int) ||
                (int)degrees.GetValue(degrees.GetLowerBound(0) + (int)axis) != 0)
                throw new InvalidOperationException($"The global {axis} translation must be enforced at node {node}.");
        }
    }
}
