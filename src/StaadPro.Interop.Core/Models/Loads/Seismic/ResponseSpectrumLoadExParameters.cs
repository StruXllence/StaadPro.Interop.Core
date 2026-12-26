#nullable enable

using System;
using System.Collections.Generic;
using StaadPro.Interop.Core.Services.Load;

namespace StaadPro.Interop.Core.Models.Loads.Seismic;

/// <summary>Defines the input for an extended OpenSTAAD response-spectrum load item.</summary>
/// <remarks>Keep this request and its members stable during validation and submission. Supply only the keywords
/// and ordinate units that apply to the selected code and spectrum definition.</remarks>
public class ResponseSpectrumLoadExParameters
{
    /// <summary>Gets or sets the native response-spectrum design code. The default is generic custom.</summary>
    public ResponseSpectrumCode Code { get; set; } = ResponseSpectrumCode.GenericCustom;

    /// <summary>Gets or sets the native modal combination rule. The default is CQC.</summary>
    public ModalCombinationMethod CombinationMethod { get; set; } = ModalCombinationMethod.CQC;

    /// <summary>Gets or sets the required primary STAAD keywords and their finite values.</summary>
    /// <remarks>Typical keywords include X, Y, Z, DAM and SCA. Keyword matching is case-insensitive.</remarks>
    public Dictionary<string, double> PrimaryParameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets or sets the optional native spectrum generation keywords and their finite values.</summary>
    /// <remarks>Leave this collection null or empty when supplying a custom spectrum curve.</remarks>
    public Dictionary<string, double>? SpectrumGenerationParameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets or sets the optional custom period and spectral value pairs in submission order.</summary>
    /// <remarks>Periods are nonnegative seconds. Use the ordinate units required by the native configuration.
    /// Leave this collection null or empty when supplying generation keywords.</remarks>
    public List<SpectrumCurvePoint>? CustomSpectrumData { get; set; } = new();

    /// <summary>Sets any supplied X, Y and Z factors on the primary parameter dictionary.</summary>
    /// <param name="x">Finite global X factor. Magnitudes at most 1e-9 leave the existing value alone.</param>
    /// <param name="y">Finite global Y factor, using the same threshold as <paramref name="x"/>.</param>
    /// <param name="z">Finite global Z factor, using the same threshold as <paramref name="x"/>.</param>
    /// <returns>The same request for further configuration.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A factor is nonfinite.</exception>
    /// <exception cref="ArgumentNullException">The primary parameter dictionary is null.</exception>
    public ResponseSpectrumLoadExParameters WithDirection(double x = 0, double y = 0, double z = 0)
    {
        RequireFinite(x, nameof(x));
        RequireFinite(y, nameof(y));
        RequireFinite(z, nameof(z));
        ArgumentNullException.ThrowIfNull(PrimaryParameters);
        if (Math.Abs(x) > 1e-9) PrimaryParameters["X"] = x;
        if (Math.Abs(y) > 1e-9) PrimaryParameters["Y"] = y;
        if (Math.Abs(z) > 1e-9) PrimaryParameters["Z"] = z;
        return this;
    }

    /// <summary>Sets the native DAM keyword on the primary parameter dictionary.</summary>
    /// <param name="dampingRatio">Finite modal damping ratio in the form expected by the selected STAAD code.</param>
    /// <returns>The same request for further configuration.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="dampingRatio"/> is nonfinite.</exception>
    /// <exception cref="ArgumentNullException">The primary parameter dictionary is null.</exception>
    public ResponseSpectrumLoadExParameters WithDamping(double dampingRatio)
    {
        RequireFinite(dampingRatio, nameof(dampingRatio));
        ArgumentNullException.ThrowIfNull(PrimaryParameters);
        PrimaryParameters["DAM"] = dampingRatio;
        return this;
    }

    /// <summary>Sets the native SCA keyword on the primary parameter dictionary.</summary>
    /// <param name="scale">Finite scale multiplier supplied in the native request.</param>
    /// <returns>The same request for further configuration.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="scale"/> is nonfinite.</exception>
    /// <exception cref="ArgumentNullException">The primary parameter dictionary is null.</exception>
    public ResponseSpectrumLoadExParameters WithScale(double scale)
    {
        RequireFinite(scale, nameof(scale));
        ArgumentNullException.ThrowIfNull(PrimaryParameters);
        PrimaryParameters["SCA"] = scale;
        return this;
    }

    /// <summary>Checks the shape, keyword syntax and numeric values of the request without using OpenSTAAD.</summary>
    /// <remarks>The active case and code-specific engineering requirements are evaluated separately by STAAD.Pro.</remarks>
    /// <exception cref="ArgumentException">A code, mode, keyword, scalar or data pair is invalid, the primary set is missing,
    /// or generation parameters and a custom curve are both supplied.</exception>
    public void Validate() => ResponseSpectrumPacket.Capture(this);

    private static void RequireFinite(double value, string parameter)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(parameter, "Supply a finite value.");
    }
}
