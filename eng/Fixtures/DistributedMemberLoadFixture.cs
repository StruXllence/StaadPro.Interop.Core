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
    public object GetUDLLoadCount(int member) => ReadCount("uniform force", member);
    public object GetUNIMomentCount(int member) => ReadCount("uniform moment", member);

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

    public object GetUDLLoads(int member, ref object direction, ref object force, ref object d1, ref object d2, ref object d3)
    {
        Calls.Add($"uniform force values {member}");
        Copy(ref direction, 0, new[] { 8, 3 });
        Copy(ref force, 1, new[] { -4.75, 1.5 });
        Copy(ref d1, 2, new[] { 0.375, 0d });
        Copy(ref d2, 3, new[] { 5.25, 0d });
        Copy(ref d3, 4, new[] { -0.125, 0d });
        return AfterFetch();
    }

    public object GetUNIMoments(int member, ref object direction, ref object moment, ref object d1, ref object d2, ref object d3)
    {
        Calls.Add($"uniform moment values {member}");
        Copy(ref direction, 0, new[] { 9, 4 });
        Copy(ref moment, 1, new[] { -7.5, 2d });
        Copy(ref d1, 2, new[] { 1.25, 0.5 });
        Copy(ref d2, 3, new[] { 3.75, 0d });
        Copy(ref d3, 4, new[] { 0.0625, -0.25 });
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

    internal static void VerifyPopulation()
    {
        var native = new DistributedMemberLoadNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var beam = new Beam { Id = 13 };
        var existing = new MemberConcentratedLoad();
        var assignments = beam.MemberLoadItems;
        assignments.Add(existing);
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);

        load.PopulateMemberLinearVaryingLoads(forBeams: new[] { beam }, fromLoadCases: new[] { primary });
        if (native.ReferenceActive || native.ActiveCase != 7 || assignments.Count != 3 ||
            assignments[1] is not MemberLinearVaryingLoad { Direction: LoadDirection.GlobalY, WStart: -2.5, WEnd: 7 } linear ||
            assignments[2] is not MemberLinearVaryingLoad { WStart: 0, WMiddle: -3.5, WEnd: 0 } triangular ||
            !ReferenceEquals(linear.LoadCase, primary) || !ReferenceEquals(triangular.LoadCase, primary))
            throw new InvalidOperationException("The installed linear population changed the case, direction or intensities.");

        ((OSLoadAdapter)load).PopulateMemberTrapezoidalLoads(forBeams: new[] { beam }, fromLoadCases: new[] { reference });
        if (!native.ReferenceActive || native.ActiveCase != 7 || !ReferenceEquals(beam.MemberLoadItems, assignments) ||
            assignments.Count != 5 || !ReferenceEquals(assignments[0], existing) || !ReferenceEquals(assignments[1], linear) ||
            assignments[3] is not MemberTrapezoidalLoad { Direction: LoadDirection.ProjectedZ, WStart: -4, WEnd: 8, SPosition: 0.75, EPosition: 4.25 } partial ||
            assignments[4] is not MemberTrapezoidalLoad { SPosition: 0, EPosition: 0 } fullSpan ||
            !ReferenceEquals(partial.LoadCase, reference) || !ReferenceEquals(fullSpan.LoadCase, reference))
            throw new InvalidOperationException("The installed trapezoidal population changed the case, span or existing assignments.");

        var parameters = new[] { typeof(IEnumerable<Beam>), typeof(IEnumerable<ILoadCase>) };
        string[] populationMethods =
        [
            nameof(IOSLoad.PopulateMemberLinearVaryingLoads),
            nameof(IOSLoad.PopulateMemberTrapezoidalLoads),
            nameof(IOSLoad.PopulateMemberUniformlyDistributedLoads),
            nameof(IOSLoad.PopulateMemberUniformMoments)
        ];
        foreach (Type owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            foreach (string name in populationMethods)
            {
                var method = owner.GetMethod(name, parameters);
                if (method?.ReturnType != typeof(void) ||
                    !method.GetParameters().Select(parameter => parameter.Name).SequenceEqual(new[] { "forBeams", "fromLoadCases" }) ||
                    method.GetParameters().Any(parameter => parameter.IsOptional))
                    throw new InvalidOperationException($"Unexpected installed signature for {owner.Name}.{name}.");
            }
        }
    }

    internal static void VerifyUniform()
    {
        var native = new DistributedMemberLoadNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        List<MemberUniformlyDistributedLoad> forces = load.GetMemberUniformlyDistributedLoads(primary, mId: 31);
        if (native.ReferenceActive || native.ActiveCase != 7 || forces.Count != 2 ||
            !forces.All(item => ReferenceEquals(item.LoadCase, primary)) ||
            forces[0].Direction != LoadDirection.ProjectedY || forces[0].Magnitude != -4.75 ||
            forces[0].SPosition != 0.375 || forces[0].EPosition != 5.25 || forces[0].Eccentricity != -0.125 ||
            forces[1].Direction != LoadDirection.LocalZ || forces[1].Magnitude != 1.5 ||
            forces[1].SPosition != 0 || forces[1].EPosition != 0 || forces[1].Eccentricity != 0 ||
            native.Calls.Count(call => call == "uniform force count 31") != 2 ||
            !native.Calls.Contains("uniform force values 31"))
            throw new InvalidOperationException("The installed uniform force query changed the family, dispatch, direction, span, intensity or eccentricity.");

        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
        List<MemberUniformMoment> moments = ((OSLoadAdapter)load).GetMemberUniformMoments(reference, mId: 32);
        if (!native.ReferenceActive || native.ActiveCase != 7 || moments.Count != 2 ||
            !moments.All(item => ReferenceEquals(item.LoadCase, reference)) ||
            moments[0].Direction != LoadDirection.ProjectedZ || moments[0].Magnitude != -7.5 ||
            moments[0].SPosition != 1.25 || moments[0].EPosition != 3.75 || moments[0].Eccentricity != 0.0625 ||
            moments[1].Direction != LoadDirection.GlobalX || moments[1].Magnitude != 2 ||
            moments[1].SPosition != 0.5 || moments[1].EPosition != 0 || moments[1].Eccentricity != -0.25 ||
            native.Calls.Count(call => call == "uniform moment count 32") != 2 ||
            !native.Calls.Contains("uniform moment values 32"))
            throw new InvalidOperationException("The installed uniform moment query changed the family, dispatch, direction, span, intensity or eccentricity.");

        foreach (Type owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            VerifySignature(owner, nameof(IOSLoad.GetMemberUniformlyDistributedLoads), typeof(List<MemberUniformlyDistributedLoad>));
            VerifySignature(owner, nameof(IOSLoad.GetMemberUniformMoments), typeof(List<MemberUniformMoment>));
        }
    }

    internal static void VerifyUniformPopulation()
    {
        var native = new DistributedMemberLoadNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var beam = new Beam { Id = 13 };
        var existing = new MemberConcentratedMoment();
        var assignments = beam.MemberLoadItems;
        assignments.Add(existing);
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);

        load.PopulateMemberUniformlyDistributedLoads(forBeams: new[] { beam }, fromLoadCases: new[] { primary });
        if (native.ReferenceActive || native.ActiveCase != 7 || assignments.Count != 3 ||
            assignments[1] is not MemberUniformlyDistributedLoad
            {
                Direction: LoadDirection.ProjectedY, Magnitude: -4.75,
                SPosition: 0.375, EPosition: 5.25, Eccentricity: -0.125
            } partialForce ||
            assignments[2] is not MemberUniformlyDistributedLoad { SPosition: 0, EPosition: 0 } fullSpanForce ||
            !ReferenceEquals(partialForce.LoadCase, primary) || !ReferenceEquals(fullSpanForce.LoadCase, primary))
            throw new InvalidOperationException("The installed uniform force population changed the case, direction, intensity or span.");

        ((OSLoadAdapter)load).PopulateMemberUniformMoments(forBeams: new[] { beam }, fromLoadCases: new[] { reference });
        if (!native.ReferenceActive || native.ActiveCase != 7 || !ReferenceEquals(beam.MemberLoadItems, assignments) ||
            assignments.Count != 5 || !ReferenceEquals(assignments[0], existing) || !ReferenceEquals(assignments[1], partialForce) ||
            assignments[3] is not MemberUniformMoment
            {
                Direction: LoadDirection.ProjectedZ, Magnitude: -7.5,
                SPosition: 1.25, EPosition: 3.75, Eccentricity: 0.0625
            } partialMoment ||
            assignments[4] is not MemberUniformMoment { SPosition: 0.5, EPosition: 0, Eccentricity: -0.25 } endMoment ||
            !ReferenceEquals(partialMoment.LoadCase, reference) || !ReferenceEquals(endMoment.LoadCase, reference))
            throw new InvalidOperationException("The installed uniform moment population changed the case, fields or existing assignments.");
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
