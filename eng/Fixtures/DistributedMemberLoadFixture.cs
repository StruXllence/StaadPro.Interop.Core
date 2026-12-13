#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Adapters.Models;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

public sealed class DistributedMemberLoadNative : NodalLoadNative
{
    private bool fetched;

    public object[]? Columns { get; set; }

    public object GetLinearVaryingLoadCount(int member) => ReadCount("linear", member);
    public object GetTrapLoadCount(int member) => ReadCount("trapezoidal", member);

    public object GetLinearVaryingLoads(int member, ref object direction, ref object w1, ref object w2, ref object w3)
    {
        Calls.Add($"linear values {member}");
        Copy(ref direction, 0, new[] { 5, 3 });
        Copy(ref w1, 1, new[] { -2.5, 0d });
        Copy(ref w2, 2, new[] { 7d, 0d });
        Copy(ref w3, 3, new[] { 0d, -3.5 });
        return AfterFetch();
    }

    public object GetTrapLoads(int member, ref object direction, ref object w1, ref object w2, ref object d1, ref object d2)
    {
        Calls.Add($"trapezoidal values {member}");
        Copy(ref direction, 0, new[] { 9, 1 });
        Copy(ref w1, 1, new[] { -4d, 3d });
        Copy(ref w2, 2, new[] { 8d, -6d });
        Copy(ref d1, 3, new[] { 0.75, 0d });
        Copy(ref d2, 4, new[] { 4.25, 0d });
        return AfterFetch();
    }

    private object ReadCount(string name, int member)
    {
        Calls.Add($"{name} count {member}");
        OnCount?.Invoke();
        return fetched ? CountAfterFetch ?? Count : Count;
    }

    private void Copy<T>(ref object buffer, int index, T[] values)
    {
        object unwritten = typeof(T) == typeof(double) ? (object)double.NaN : 0;
        if (buffer is not T[] destination || destination.Length != values.Length ||
            !destination.All(value => Equals(value, unwritten)))
            throw new InvalidOperationException("Expected a correctly sized native output buffer with unwritten markers.");

        if (Columns is { } columns)
            buffer = columns[index];
        else
            values.CopyTo(destination, 0);
    }

    private object AfterFetch()
    {
        fetched = true;
        if (SwitchAfterFetch.HasValue)
            ActiveNumberOverride = SwitchAfterFetch.Value;
        return FetchStatus;
    }
}

internal static class DistributedMemberLoadFixture
{
    internal static void Verify()
    {
        var native = new DistributedMemberLoadNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        List<MemberLinearVaryingLoad> linear = load.GetMemberLinearVaryingLoads(primary, mId: 13);
        if (native.ReferenceActive || native.ActiveCase != 7 || linear.Count != 2 ||
            !linear.All(item => ReferenceEquals(item.LoadCase, primary)) ||
            linear[0].Direction != LoadDirection.GlobalY || linear[1].Direction != LoadDirection.LocalZ ||
            linear[0].WStart != -2.5 || linear[0].WEnd != 7 || linear[0].WMiddle != 0 ||
            linear[1].WStart != 0 || linear[1].WEnd != 0 || linear[1].WMiddle != -3.5 ||
            !native.Calls.Contains("linear values 13"))
            throw new InvalidOperationException("The installed linear query changed the family, direction or start/end/midspan values.");

        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
        List<MemberTrapezoidalLoad> trap = ((OSLoadAdapter)load).GetMemberTrapezoidalLoads(reference, mId: 24);
        if (!native.ReferenceActive || native.ActiveCase != 7 || trap.Count != 2 ||
            !trap.All(item => ReferenceEquals(item.LoadCase, reference)) ||
            trap[0].Direction != LoadDirection.ProjectedZ || trap[1].Direction != LoadDirection.LocalX ||
            trap[0].WStart != -4 || trap[0].WEnd != 8 || trap[0].SPosition != 0.75 || trap[0].EPosition != 4.25 ||
            trap[1].WStart != 3 || trap[1].WEnd != -6 || trap[1].SPosition != 0 || trap[1].EPosition != 0 ||
            !native.Calls.Contains("trapezoidal values 24"))
            throw new InvalidOperationException("The installed trapezoidal query changed the family, direction, intensities or span distances.");

        foreach (Type owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            VerifySignature(owner, nameof(IOSLoad.GetMemberLinearVaryingLoads), typeof(List<MemberLinearVaryingLoad>));
            VerifySignature(owner, nameof(IOSLoad.GetMemberTrapezoidalLoads), typeof(List<MemberTrapezoidalLoad>));
        }
    }

    private static void VerifySignature(Type owner, string name, Type returnType)
    {
        var method = owner.GetMethod(name, new[] { typeof(ILoadCase), typeof(int) });
        if (method?.ReturnType != returnType ||
            !method.GetParameters().Select(parameter => parameter.Name).SequenceEqual(new[] { "lc", "mId" }) ||
            method.GetParameters().Any(parameter => parameter.IsOptional))
            throw new InvalidOperationException($"Unexpected installed signature for {owner.Name}.{name}.");
    }
}
