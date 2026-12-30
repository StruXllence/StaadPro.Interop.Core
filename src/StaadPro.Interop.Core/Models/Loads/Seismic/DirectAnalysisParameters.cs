#nullable enable

using System;
using System.Collections.Generic;

namespace StaadPro.Interop.Core.Models.Loads.Seismic;

/// <summary>Describes the analytical members and stiffness parameter in a STAAD.Pro Direct Analysis definition.</summary>
/// <remarks>Keep the editable request stable during validation and submission. Submit it through
/// <see cref="StaadPro.Interop.Core.Adapters.Interfaces.IOSLoad.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameters)"/>.</remarks>
public class DirectAnalysisParameters
{
    /// <summary>Gets or sets the FLEX or AXIAL parameter. The default is FLEX.</summary>
    public DirectAnalysisParameterType ParameterType { get; set; } = DirectAnalysisParameterType.Flex;

    /// <summary>Gets or sets the finite FLEX factor. The default is 0.8. Use zero for AXIAL.</summary>
    public double ParameterValue { get; set; } = 0.8;

    /// <summary>Gets or sets the ordered list of positive analytical member IDs from the target model.</summary>
    /// <remarks>The list starts empty. Populate at least one ID before validation or submission.</remarks>
    public List<int> MemberIds { get; set; } = [];

    /// <summary>Creates a FLEX request with the default factor of 0.8 and an empty selection.</summary>
    public DirectAnalysisParameters() { }

    /// <summary>Creates a request and copies the supplied member IDs.</summary>
    /// <param name="type">The Direct Analysis parameter to submit.</param>
    /// <param name="value">The FLEX factor. AXIAL stores zero for the unused native scalar.</param>
    /// <param name="memberIds">The ordered member IDs to copy. Null leaves the selection empty.</param>
    public DirectAnalysisParameters(DirectAnalysisParameterType type, double value, IEnumerable<int>? memberIds)
    {
        ParameterType = type;
        ParameterValue = type == DirectAnalysisParameterType.Axial ? 0.0 : value;
        if (memberIds != null)
            MemberIds.AddRange(memberIds);
    }

    /// <summary>Creates a FLEX request for a copied selection of analytical members.</summary>
    /// <param name="flexFactor">The finite factor to send to OpenSTAAD.</param>
    /// <param name="memberIds">The member IDs to copy. Supply at least one positive ID before submission.</param>
    /// <returns>A new editable FLEX request.</returns>
    public static DirectAnalysisParameters CreateFlex(double flexFactor, IEnumerable<int> memberIds) =>
        new(DirectAnalysisParameterType.Flex, flexFactor, memberIds);

    /// <summary>Creates an AXIAL request with the unused scalar set to zero.</summary>
    /// <param name="memberIds">The member IDs to copy. Supply at least one positive ID before submission.</param>
    /// <returns>A new editable AXIAL request.</returns>
    public static DirectAnalysisParameters CreateAxial(IEnumerable<int> memberIds) =>
        new(DirectAnalysisParameterType.Axial, 0.0, memberIds);

    /// <summary>Checks the parameter type, scalar and member selection without accessing STAAD.Pro.</summary>
    /// <exception cref="InvalidOperationException">The selection is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The type is undefined, the scalar is nonfinite, or a member ID is nonpositive.</exception>
    /// <exception cref="ArgumentException">The unused AXIAL scalar is nonzero.</exception>
    public void Validate() => ValidateRequest(ParameterType, MemberIds, ParameterValue);

    internal static void ValidateRequest(DirectAnalysisParameterType type, IReadOnlyList<int>? ids, double value)
    {
        if (ids == null || ids.Count == 0)
            throw new InvalidOperationException("Direct Analysis requires at least one member ID.");

        ValidateValues(type, ids, value, nameof(ParameterType), nameof(MemberIds), nameof(ParameterValue));
    }

    internal static void ValidateValues(DirectAnalysisParameterType type, IReadOnlyList<int> ids, double value,
        string typeParameter, string selectionParameter, string valueParameter)
    {
        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(typeParameter, "Supply FLEX or AXIAL.");
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(valueParameter, "Supply a finite direct analysis parameter.");
        if (type == DirectAnalysisParameterType.Axial && value != 0)
            throw new ArgumentException("AXIAL requires a zero unused scalar.", valueParameter);
        foreach (int id in ids)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(selectionParameter, "Supply positive analytical member numbers.");
        }
    }
}
