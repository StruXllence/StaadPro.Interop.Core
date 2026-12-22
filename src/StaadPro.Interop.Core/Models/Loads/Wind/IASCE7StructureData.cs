using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Models.Loads.Wind
{
    /// <summary>Contract for structure-specific geometric and dynamic parameters passed to OpenSTAAD ASCE 7 wind loading routines.</summary>
    public interface IASCE7StructureData
    {
        /// <summary>Gets the ASCE 7 structure classification type.</summary>
        ASCE7StructureType StructureType { get; }

        /// <summary>Gets or sets the fundamental natural frequency of the structure in Hertz (Hz).</summary>
        double NaturalFrequency { get; set; }

        /// <summary>Gets or sets the structural damping ratio (a fraction from zero to one).</summary>
        double DampingRatio { get; set; }

        /// <summary>Validates that geometric dimensions and dynamic properties are valid for conversion to native inputs.</summary>
        void Validate();

        /// <summary>Builds seven finite values in ASCE 7 definition order. The adapter reorders sign and tower fields for profile calculations.</summary>
        /// <param name="publication">The ASCE 7 publication code, which controls edition-specific index mappings.</param>
        /// <returns>Seven values for the selected structure type, with zeroes for unused fields.</returns>
        double[] ToDoubleArray(ASCE7Publication publication);
    }
}
