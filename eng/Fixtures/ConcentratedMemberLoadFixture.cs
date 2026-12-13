#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Adapters.Models;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

public sealed class ConcentratedMemberLoadNative : NodalLoadNative
{
    private bool fetched;

    public object[]? MemberColumns { get; set; }
    public bool LeaveDirectionUnwritten { get; set; }
    public bool LeaveOffsetUnwritten { get; set; }

    public object GetConcForceCount(int id) => ReadCount("force", id);
    public object GetConcMomentCount(int id) => ReadCount("moment", id);

    public object GetConcForces(int id, ref object axes, ref object values, ref object positions, ref object offsets) =>
        Fetch("force", id, [2, 6], [-5, 0], [0, 2.5], [-0.25, 0], ref axes, ref values, ref positions, ref offsets);

    public object GetConcMoments(int id, ref object axes, ref object values, ref object positions, ref object offsets) =>
        Fetch("moment", id, [4, 1], [-8, 9], [3, 1.25], [0.125, -0.4], ref axes, ref values, ref positions, ref offsets);

    private object ReadCount(string kind, int id)
    {
        Calls.Add($"{kind} count {id}");
        OnCount?.Invoke();
        return fetched ? CountAfterFetch ?? Count : Count;
    }

    private object Fetch(string kind, int id, int[] directions, double[] magnitudes, double[] distances, double[] eccentricities,
        ref object axes, ref object values, ref object positions, ref object offsets)
    {
        Calls.Add($"{kind} values {id}");
        fetched = true;
        if (MemberColumns is { } columns)
        {
            axes = columns[0];
            values = columns[1];
            positions = columns[2];
            offsets = columns[3];
        }
        else
        {
            if (axes is not int[] axisBuffer || axisBuffer.Length != 2 || axisBuffer.Any(axis => axis != 0))
                throw new InvalidOperationException("The directions buffer must be sized to the count and initialized to zero.");
            if (!LeaveDirectionUnwritten)
                directions.CopyTo(axisBuffer, 0);
            Fill((double[])values, magnitudes);
            Fill((double[])positions, distances);
            if (!LeaveOffsetUnwritten)
                Fill((double[])offsets, eccentricities);
        }
        if (SwitchAfterFetch.HasValue)
            ActiveNumberOverride = SwitchAfterFetch.Value;
        return FetchStatus;
    }

    private static void Fill(double[] buffer, double[] values)
    {
        if (buffer.Length != values.Length || !buffer.All(double.IsNaN))
            throw new InvalidOperationException("The Double buffer must be sized to the count and initialized with unwritten markers.");
        values.CopyTo(buffer, 0);
    }
}

internal static class ConcentratedMemberLoadFixture
{
    internal static void Verify()
    {
        var native = new ConcentratedMemberLoadNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        var forces = load.GetMemberConcentratedLoads(primary, mId: 13);
        if (native.ReferenceActive || native.ActiveCase != 7 || forces.Count != 2 ||
            !forces.All(force => ReferenceEquals(force.LoadCase, primary)) ||
            forces[0].Direction != LoadDirection.LocalY || forces[1].Direction != LoadDirection.GlobalZ ||
            forces[0].Magnitude != -5 || forces[1].Magnitude != 0 ||
            forces[0].Position != 0 || forces[1].Position != 2.5 || forces[0].Eccentricity != -0.25 ||
            !native.Calls.Contains("force values 13") || native.Calls.Contains("moment values 13"))
            throw new InvalidOperationException("The installed force query changed the family, assignment values or native dispatch.");

        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
        var moments = ((OSLoadAdapter)load).GetMemberConcentratedMoments(reference, mId: 13);
        if (!native.ReferenceActive || native.ActiveCase != 7 || moments.Count != 2 ||
            !moments.All(moment => ReferenceEquals(moment.LoadCase, reference)) ||
            moments[0].Direction != LoadDirection.GlobalX || moments[1].Direction != LoadDirection.LocalX ||
            moments[0].Magnitude != -8 || moments[1].Magnitude != 9 ||
            moments[0].Position != 3 || moments[1].Position != 1.25 || moments[1].Eccentricity != -0.4 ||
            !native.Calls.Contains("moment values 13"))
            throw new InvalidOperationException("The installed moment query changed the family, assignment values or native dispatch.");

        foreach (Type owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            VerifySignature(owner, nameof(IOSLoad.GetMemberConcentratedLoads), typeof(List<MemberConcentratedLoad>));
            VerifySignature(owner, nameof(IOSLoad.GetMemberConcentratedMoments), typeof(List<MemberConcentratedMoment>));
        }
    }

    internal static void VerifyPopulation()
    {
        var native = new ConcentratedMemberLoadNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var first = new Beam { Id = 13 };
        var second = new Beam { Id = 13 };
        var existing = new MemberUniformMoment();
        var firstList = first.MemberLoadItems;
        firstList.Add(existing);
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);

        load.PopulateMemberConcentratedLoads(forBeams: new[] { first, second }, fromLoadCases: new ILoadCase[] { primary, reference });
        if (!ReferenceEquals(first.MemberLoadItems, firstList) || firstList.Count != 5 || second.MemberLoadItems.Count != 4 ||
            !ReferenceEquals(firstList[0], existing) || ReferenceEquals(firstList[1], second.MemberLoadItems[0]) ||
            firstList[1] is not MemberConcentratedLoad { Magnitude: -5, Eccentricity: -0.25 } force ||
            !ReferenceEquals(force.LoadCase, primary) || !ReferenceEquals(firstList[3].LoadCase, reference))
            throw new InvalidOperationException("The installed force population changed list ownership, case order or assignment data.");

        ((OSLoadAdapter)load).PopulateMemberConcentratedMoments(forBeams: new[] { first }, fromLoadCases: new[] { reference });
        if (firstList.Count != 7 || second.MemberLoadItems.Count != 4 ||
            firstList[5] is not MemberConcentratedMoment { Magnitude: -8, Position: 3 } moment ||
            !ReferenceEquals(moment.LoadCase, reference) || native.ActiveCase != 7 || !native.ReferenceActive)
            throw new InvalidOperationException("The installed moment population changed assignments or the selected case.");

        var parameterTypes = new[] { typeof(IEnumerable<Beam>), typeof(IEnumerable<ILoadCase>) };
        foreach (Type owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            foreach (string name in new[] { nameof(IOSLoad.PopulateMemberConcentratedLoads), nameof(IOSLoad.PopulateMemberConcentratedMoments) })
            {
                var method = owner.GetMethod(name, parameterTypes);
                if (method?.ReturnType != typeof(void) ||
                    !method.GetParameters().Select(parameter => parameter.Name).SequenceEqual(new[] { "forBeams", "fromLoadCases" }) ||
                    method.GetParameters().Any(parameter => parameter.IsOptional))
                    throw new InvalidOperationException($"Unexpected installed signature for {owner.Name}.{name}.");
            }
        }
    }

    private static void VerifySignature(Type owner, string name, Type result)
    {
        var method = owner.GetMethod(name, new[] { typeof(ILoadCase), typeof(int) });
        if (method?.ReturnType != result ||
            !method.GetParameters().Select(parameter => parameter.Name).SequenceEqual(new[] { "lc", "mId" }) ||
            method.GetParameters().Any(parameter => parameter.IsOptional))
            throw new InvalidOperationException($"Unexpected installed signature for {owner.Name}.{name}.");
    }
}
