using System;
using System.Collections.Generic;

namespace StaadPro.Interop.Core.Models.Loads.Seismic
{
    /// <summary>Supplies parameters for an existing IBC 2006, 2012, 2015 or 2018 seismic definition.</summary>
    /// <remarks>
    /// For site input, use the ZIP code, a latitude and longitude pair, or the SS and S1 spectral acceleration pair
    /// required by the definition. Check the defaults for the selected edition and model before applying an update.
    /// Omit nullable properties to leave their keywords out of the request.
    /// </remarks>
    public class IBCSeismicParameters
    {
        /// <summary>Gets or sets the mapped maximum considered earthquake spectral response acceleration <c>SS</c> at short periods, in units of g.</summary>
        public double? SS { get; set; }

        /// <summary>Gets or sets the mapped maximum considered earthquake spectral response acceleration <c>S1</c> at a one-second period, in units of g.</summary>
        public double? S1 { get; set; }

        /// <summary>Gets or sets the postal code <c>ZIP</c> used to retrieve site spectral acceleration values.</summary>
        public int? ZipCode { get; set; }

        /// <summary>Gets or sets the site latitude <c>LAT</c> in signed decimal degrees. Supply it with <see cref="Longitude"/> for a coordinate-based site definition.</summary>
        public double? Latitude { get; set; }

        /// <summary>Gets or sets the site longitude <c>LONG</c> in signed decimal degrees. Supply it with <see cref="Latitude"/> for a coordinate-based site definition.</summary>
        public double? Longitude { get; set; }

        /// <summary>Gets or sets the dimensionless seismic importance factor <c>I</c>. The default is 1.0.</summary>
        public double ImportanceFactor { get; set; } = 1.0;

        /// <summary>Gets or sets the dimensionless response modification coefficient <c>RX</c> in the X direction. The default is 3.0.</summary>
        public double ResponseModificationFactorX { get; set; } = 3.0;

        /// <summary>Gets or sets the dimensionless response modification coefficient <c>RZ</c> in the Z direction. The default is 3.0.</summary>
        public double ResponseModificationFactorZ { get; set; } = 3.0;

        /// <summary>Gets or sets <c>SCLASS</c> using the numeric values 1 through 6 for site classes A through F. The default is 4 (class D).</summary>
        public int SiteClass { get; set; } = 4;

        /// <summary>Gets or sets the optional approximate period coefficient <c>CTX</c> in the X direction. Use the coefficient for the definition's unit system.</summary>
        public double? CTX { get; set; }

        /// <summary>Gets or sets the optional approximate period coefficient <c>CTZ</c> in the Z direction. Use the coefficient for the definition's unit system.</summary>
        public double? CTZ { get; set; }

        /// <summary>Gets or sets the X-direction fundamental period <c>PX</c> in seconds. The default zero leaves period calculation to STAAD.Pro.</summary>
        public double PeriodX { get; set; } = 0.0;

        /// <summary>Gets or sets the Z-direction fundamental period <c>PZ</c> in seconds. The default zero leaves period calculation to STAAD.Pro.</summary>
        public double PeriodZ { get; set; } = 0.0;

        /// <summary>Gets or sets the optional long-period transition period <c>TL</c> in seconds.</summary>
        public double? TL { get; set; }

        /// <summary>Gets or sets the optional short-period site coefficient <c>FA</c>.</summary>
        public double? FA { get; set; }

        /// <summary>Gets or sets the optional one-second site coefficient <c>FV</c>.</summary>
        public double? FV { get; set; }

        /// <summary>Gets or sets the optional exponent <c>XX</c> for the X-direction period formula.</summary>
        public double? ExponentX { get; set; }

        /// <summary>Gets or sets the optional exponent <c>XZ</c> for the Z-direction period formula.</summary>
        public double? ExponentZ { get; set; }

        /// <summary>Captures the configured values as STAAD.Pro seismic keywords.</summary>
        /// <returns>A new case-insensitive dictionary in submission order. It includes I, RX, RZ, SCLASS, PX and PZ followed by the configured optional values.</returns>
        /// <remarks>The dictionary is independent of this instance. Values, including signed coordinates and explicit zeros, retain their supplied units and magnitude.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">A supplied number is nonfinite.</exception>
        public Dictionary<string, double> ToParameterDictionary()
        {
            var values = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            SeismicParameterValues.Add(values, "I", ImportanceFactor, nameof(ImportanceFactor));
            SeismicParameterValues.Add(values, "RX", ResponseModificationFactorX, nameof(ResponseModificationFactorX));
            SeismicParameterValues.Add(values, "RZ", ResponseModificationFactorZ, nameof(ResponseModificationFactorZ));
            SeismicParameterValues.Add(values, "SCLASS", SiteClass, nameof(SiteClass));
            SeismicParameterValues.Add(values, "PX", PeriodX, nameof(PeriodX));
            SeismicParameterValues.Add(values, "PZ", PeriodZ, nameof(PeriodZ));
            SeismicParameterValues.Add(values, "SS", SS, nameof(SS));
            SeismicParameterValues.Add(values, "S1", S1, nameof(S1));
            SeismicParameterValues.Add(values, "ZIP", ZipCode, nameof(ZipCode));
            SeismicParameterValues.Add(values, "LAT", Latitude, nameof(Latitude));
            SeismicParameterValues.Add(values, "LONG", Longitude, nameof(Longitude));
            SeismicParameterValues.Add(values, "CTX", CTX, nameof(CTX));
            SeismicParameterValues.Add(values, "CTZ", CTZ, nameof(CTZ));
            SeismicParameterValues.Add(values, "TL", TL, nameof(TL));
            SeismicParameterValues.Add(values, "FA", FA, nameof(FA));
            SeismicParameterValues.Add(values, "FV", FV, nameof(FV));
            SeismicParameterValues.Add(values, "XX", ExponentX, nameof(ExponentX));
            SeismicParameterValues.Add(values, "XZ", ExponentZ, nameof(ExponentZ));
            return values;
        }
    }
}
