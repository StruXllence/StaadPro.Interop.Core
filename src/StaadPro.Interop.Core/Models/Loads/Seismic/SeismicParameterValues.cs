using System;
using System.Collections.Generic;

namespace StaadPro.Interop.Core.Models.Loads.Seismic
{
    internal static class SeismicParameterValues
    {
        internal static void Add(Dictionary<string, double> values, string keyword, double? value, string propertyName)
        {
            if (value is not double number)
                return;
            if (!double.IsFinite(number))
                throw new ArgumentOutOfRangeException(propertyName, "Supply a finite seismic parameter value.");

            values.Add(keyword, number);
        }
    }
}
