using System;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models.Loads.Wind;

namespace StaadPro.Interop.Core.Services.Load
{
    internal sealed class WindStructure
    {
        internal int TypeCode { get; }
        internal double[] Values { get; }

        private WindStructure(IASCE7StructureData structure, ASCE7Publication publication, bool profile)
        {
            ASCE7StructureType type = structure.StructureType;
            WindInput.Defined(type, nameof(structure.StructureType));
            TypeCode = (int)type;

            double[] data = structure.ToDoubleArray(publication);
            if (data is not { Length: 7 })
                throw new ArgumentException("Wind structure data must supply exactly seven values.", nameof(structure));

            // The profile call expects solidity after frequency and damping. Keep the
            // definition order and the caller's buffer intact, including custom models.
            Values = profile ? type switch
            {
                ASCE7StructureType.OpenSign or ASCE7StructureType.LatticeFramework =>
                    [data[0], data[1], data[2], data[3], data[5], data[6], data[4]],
                ASCE7StructureType.TrussedTower =>
                    [data[0], data[1], data[2], data[4], data[5], data[3], data[6]],
                _ => [.. data]
            } : [.. data];

            foreach (double value in Values)
                WindInput.Finite(value, nameof(structure));
        }

        internal static WindStructure ForDefinition(ASCE7WindDefinitionParameters parameters) =>
            new(parameters.StructureData, parameters.Publication, profile: false);

        // All three pre-2016 codes share the legacy structure encoding.
        internal static WindStructure ForProfile(WallWindPressureProfileParameters parameters) =>
            new(parameters.StructureData, ASCE7Publication.ASCE7_05_10, profile: true);
    }
}
