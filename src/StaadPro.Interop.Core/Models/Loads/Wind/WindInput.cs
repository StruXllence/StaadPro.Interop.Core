using System;

namespace StaadPro.Interop.Core.Models.Loads.Wind
{
    internal static class WindInput
    {
        internal static void Defined<T>(T value, string parameter) where T : struct, Enum
        {
            if (!Enum.IsDefined(value))
                throw new ArgumentOutOfRangeException(parameter, value, "Choose a defined wind input.");
        }

        internal static void Finite(double value, string parameter)
        {
            if (!double.IsFinite(value))
                throw new ArgumentOutOfRangeException(parameter, value, "Supply a finite wind input.");
        }
    }
}
