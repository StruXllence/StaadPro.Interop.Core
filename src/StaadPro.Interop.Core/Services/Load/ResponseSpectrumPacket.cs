#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Models.Loads.Seismic;

namespace StaadPro.Interop.Core.Services.Load;

internal sealed record ResponseSpectrumPacket(
    int Code, int Combination, string[] PrimaryNames, double[] PrimaryValues,
    string[]? GenerationNames, double[]? GenerationValues, double[]? CustomPairs)
{
    internal static ResponseSpectrumPacket Capture(ResponseSpectrumLoadExParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        var code = parameters.Code;
        var combination = parameters.CombinationMethod;
        if (!Enum.IsDefined(code))
            throw new ArgumentOutOfRangeException(nameof(parameters.Code), "Supply a documented response spectrum code.");
        if (!Enum.IsDefined(combination))
            throw new ArgumentOutOfRangeException(nameof(parameters.CombinationMethod), "Supply a documented modal combination method.");

        var primary = parameters.PrimaryParameters?.ToArray() ??
            throw new ArgumentNullException(nameof(parameters.PrimaryParameters));
        if (primary.Length == 0)
            throw new ArgumentException("Supply at least one primary spectrum parameter.", nameof(parameters.PrimaryParameters));

        var generation = parameters.SpectrumGenerationParameters?.ToArray();
        var points = parameters.CustomSpectrumData?.ToArray();
        if (generation is { Length: > 0 } && points is { Length: > 0 })
            throw new ArgumentException("Use generated spectrum parameters or custom spectrum data.", nameof(parameters));

        var (primaryNames, primaryValues) = PackKeywords(primary, nameof(parameters.PrimaryParameters));
        string[]? generationNames = null;
        double[]? generationValues = null;
        if (generation is { Length: > 0 })
            (generationNames, generationValues) = PackKeywords(generation, nameof(parameters.SpectrumGenerationParameters));

        var customPairs = points is { Length: > 0 } ? PackCurve(points) : null;
        return new ResponseSpectrumPacket((int)code, (int)combination,
            primaryNames, primaryValues, generationNames, generationValues, customPairs);
    }

    private static (string[] Names, double[] Values) PackKeywords(
        KeyValuePair<string, double>[] entries, string argument)
    {
        var names = new string[entries.Length];
        var values = new double[entries.Length];
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int index = 0; index < entries.Length; index++)
        {
            var (keyword, value) = entries[index];
            if (string.IsNullOrEmpty(keyword) || !char.IsAsciiLetter(keyword[0]) ||
                keyword.Any(character => !char.IsAsciiLetterOrDigit(character)))
                throw new ArgumentException("Use a STAAD spectrum keyword beginning with an ASCII letter and containing only letters and digits.", argument);
            if (!seen.Add(keyword))
                throw new ArgumentException("Supply each keyword once in a parameter set.", argument);
            if (!double.IsFinite(value))
                throw new ArgumentOutOfRangeException(argument, "Supply finite spectrum parameter values.");
            names[index] = keyword.ToUpperInvariant();
            values[index] = value;
        }
        return (names, values);
    }

    private static double[] PackCurve(SpectrumCurvePoint[] points)
    {
        const string argument = nameof(ResponseSpectrumLoadExParameters.CustomSpectrumData);
        var pairs = new double[checked(points.Length * 2)];
        for (int index = 0; index < points.Length; index++)
        {
            var point = points[index] ?? throw new ArgumentException("The spectrum curve must not contain null.", argument);
            double period = point.Period;
            double value = point.Value;
            if (!double.IsFinite(period) || period < 0 || !double.IsFinite(value))
                throw new ArgumentOutOfRangeException(argument, "Supply finite nonnegative periods and finite spectrum values.");
            pairs[2 * index] = period;
            pairs[2 * index + 1] = value;
        }
        return pairs;
    }
}
