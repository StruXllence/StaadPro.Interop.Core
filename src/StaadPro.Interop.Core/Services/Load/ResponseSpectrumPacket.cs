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
        ValidateCodes((int)code, (int)combination, nameof(parameters.Code), nameof(parameters.CombinationMethod));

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

    internal static ResponseSpectrumPacket Capture(int rsaCode, int rsaCombination, string[] set1Names,
        double[] set1Vals, string[]? set2Names, double[]? set2Vals, double[]? customDataPairs)
    {
        ValidateCodes(rsaCode, rsaCombination, nameof(rsaCode), nameof(rsaCombination));
        ArgumentNullException.ThrowIfNull(set1Names);
        ArgumentNullException.ThrowIfNull(set1Vals);
        if (set1Names.Length == 0)
            throw new ArgumentException("Supply at least one primary spectrum parameter.", nameof(set1Names));

        bool hasGenerationNames = set2Names is { Length: > 0 };
        bool hasGenerationValues = set2Vals is { Length: > 0 };
        if (hasGenerationNames != hasGenerationValues)
            throw new ArgumentException("Supply both spectrum generation arrays.",
                hasGenerationNames ? nameof(set2Vals) : nameof(set2Names));

        var curve = customDataPairs is { Length: > 0 } ? (double[])customDataPairs.Clone() : null;
        if (hasGenerationNames && curve != null)
            throw new ArgumentException("Use generated spectrum parameters or custom spectrum data.", nameof(customDataPairs));
        if (curve != null)
            ValidateCurve(curve, nameof(customDataPairs));

        var primaryNames = (string[])set1Names.Clone();
        var primaryValues = (double[])set1Vals.Clone();
        ValidateKeywords(primaryNames, primaryValues, nameof(set1Names), nameof(set1Vals));

        var generationNames = hasGenerationNames ? (string[])set2Names!.Clone() : null;
        var generationValues = hasGenerationValues ? (double[])set2Vals!.Clone() : null;
        if (generationNames != null)
            ValidateKeywords(generationNames, generationValues!, nameof(set2Names), nameof(set2Vals));

        return new ResponseSpectrumPacket(rsaCode, rsaCombination, primaryNames, primaryValues,
            generationNames, generationValues, curve);
    }

    private static void ValidateCodes(int code, int combination, string codeArgument, string combinationArgument)
    {
        if (!Enum.IsDefined((ResponseSpectrumCode)code))
            throw new ArgumentOutOfRangeException(codeArgument, "Supply a documented response spectrum code.");
        if (!Enum.IsDefined((ModalCombinationMethod)combination))
            throw new ArgumentOutOfRangeException(combinationArgument, "Supply a documented modal combination method.");
    }

    private static (string[] Names, double[] Values) PackKeywords(
        KeyValuePair<string, double>[] entries, string argument)
    {
        var names = new string[entries.Length];
        var values = new double[entries.Length];
        for (int index = 0; index < entries.Length; index++)
            (names[index], values[index]) = entries[index];
        ValidateKeywords(names, values, argument, argument);
        return (names, values);
    }

    private static void ValidateKeywords(string[] names, double[] values, string namesArgument, string valuesArgument)
    {
        if (names.Length != values.Length)
            throw new ArgumentException("Supply one value for each spectrum keyword.", valuesArgument);

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int index = 0; index < names.Length; index++)
        {
            string keyword = names[index];
            if (string.IsNullOrEmpty(keyword) || !char.IsAsciiLetter(keyword[0]) ||
                keyword.Any(character => !char.IsAsciiLetterOrDigit(character)))
                throw new ArgumentException("Use a STAAD spectrum keyword beginning with an ASCII letter and containing only letters and digits.", namesArgument);
            if (!seen.Add(keyword))
                throw new ArgumentException("Supply each keyword once in a parameter set.", namesArgument);
            if (!double.IsFinite(values[index]))
                throw new ArgumentOutOfRangeException(valuesArgument, "Supply finite spectrum parameter values.");
            names[index] = keyword.ToUpperInvariant();
        }
    }

    private static double[] PackCurve(SpectrumCurvePoint[] points)
    {
        const string argument = nameof(ResponseSpectrumLoadExParameters.CustomSpectrumData);
        var pairs = new double[checked(points.Length * 2)];
        for (int index = 0; index < points.Length; index++)
        {
            var point = points[index] ?? throw new ArgumentException("The spectrum curve must not contain null.", argument);
            pairs[2 * index] = point.Period;
            pairs[2 * index + 1] = point.Value;
        }
        ValidateCurve(pairs, argument);
        return pairs;
    }

    private static void ValidateCurve(double[] pairs, string argument)
    {
        if (pairs.Length % 2 != 0)
            throw new ArgumentException("Supply a spectral value for each period.", argument);
        for (int index = 0; index < pairs.Length; index += 2)
            if (!double.IsFinite(pairs[index]) || pairs[index] < 0 || !double.IsFinite(pairs[index + 1]))
                throw new ArgumentOutOfRangeException(argument, "Supply finite nonnegative periods and finite spectrum values.");
    }
}
