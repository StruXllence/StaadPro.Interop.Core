#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Adapters.Models;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

public sealed class NodalLoadRoot
{
    public NodalLoadRoot(NodalLoadNative load) => Load = load;
    public NodalLoadNative Load { get; }
}

public sealed class NodalLoadNative
{
    public List<string> Calls { get; } = [];
    public object PrimaryStatus { get; set; } = true;
    public object? ReferenceStatusOverride { get; set; }
    public object? ActiveNumberOverride { get; set; }
    public object Count { get; set; } = 2;
    public object? CountAfterFetch { get; set; }
    public object FetchStatus { get; set; } = 0;
    public int ActiveCase { get; private set; } = 3;
    public bool ReferenceActive { get; private set; }
    public int? SwitchAfterFetch { get; set; }
    public bool LeaveLastColumnUnwritten { get; set; }
    public Action? OnCount { get; set; }
    public object[]? Replacement { get; set; }
    private bool fetched;

    public int GetPrimaryLoadCaseCount() { Calls.Add("primary count"); return 2; }
    public int GetReferenceLoadCaseCount() { Calls.Add("reference count"); return 2; }
    public bool GetPrimaryLoadCaseNumbers(ref object ids) { Calls.Add("primary IDs"); ids = new[] { 3, 7 }; return true; }
    public int GetReferenceLoadCaseNumbers(ref object ids) { Calls.Add("reference IDs"); ids = new[] { 7, 17 }; return 2; }

    public object SetLoadActive(int id)
    {
        Calls.Add("activate primary " + id);
        if (PrimaryStatus is true or 1 or -1)
        {
            ActiveCase = id;
            ReferenceActive = false;
        }
        return PrimaryStatus;
    }

    public object SetReferenceLoadActive(int id)
    {
        Calls.Add("activate reference " + id);
        object status = ReferenceStatusOverride ?? id;
        if (Equals(status, id))
        {
            ActiveCase = id;
            ReferenceActive = true;
        }
        return status;
    }

    public object GetActiveLoad()
    {
        Calls.Add("active number");
        return ActiveNumberOverride ?? ActiveCase;
    }

    public object GetNodalLoadCount(int id)
    {
        Calls.Add("nodal count " + id);
        OnCount?.Invoke();
        return fetched ? CountAfterFetch ?? Count : Count;
    }

    public object GetNodalLoads(int id, ref object fx, ref object fy, ref object fz, ref object mx, ref object my, ref object mz)
    {
        Calls.Add("nodal values " + id);
        fetched = true;
        if (Replacement != null)
        {
            fx = Replacement[0];
            fy = Replacement[1];
            fz = Replacement[2];
            mx = Replacement[3];
            my = Replacement[4];
            mz = Replacement[5];
        }
        else
        {
            Fill((double[])fx, 1.25, -2.5);
            Fill((double[])fy, -3, 4);
            Fill((double[])fz, 5, -6);
            Fill((double[])mx, -7, 8);
            Fill((double[])my, 9, -10);
            if (!LeaveLastColumnUnwritten)
                Fill((double[])mz, -11, 12);
        }
        if (SwitchAfterFetch.HasValue)
            ActiveCase = SwitchAfterFetch.Value;
        return FetchStatus;
    }

    private static void Fill(double[] column, double first, double second)
    {
        if (column.Length != 2 || !column.All(double.IsNaN))
            throw new InvalidOperationException("The nodal buffer must be sized to the count and initialized with unwritten markers.");
        column[0] = first;
        column[1] = second;
    }
}

internal static class NodalLoadFixture
{
    internal static void Verify()
    {
        var native = new NodalLoadNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad adapter = wrapper.Load;
        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
        if (!ReferenceEquals(adapter.SetLoadCaseActive(reference), adapter) || !native.ReferenceActive)
            throw new InvalidOperationException("Installed reference activation did not preserve family and adapter identity.");
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        var results = adapter.GetNodalLoads(primary, nId: 11);
        if (native.ActiveCase != 7 || native.ReferenceActive || results.Count != 2 ||
            !ReferenceEquals(results[0].LoadCase, primary) || results[0].Forces.Fx != 1.25 ||
            results[0].Forces.Fy != -3 || results[0].Forces.Fz != 5 || results[0].Forces.Mx != -7 ||
            results[0].Forces.My != 9 || results[0].Forces.Mz != -11 || results[1].Forces.Mz != 12)
            throw new InvalidOperationException("Installed nodal load query changed the family, case identity or component order.");

        foreach (Type owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            var activate = owner.GetMethod("SetLoadCaseActive", new[] { typeof(ILoadCase) });
            var read = owner.GetMethod("GetNodalLoads", new[] { typeof(ILoadCase), typeof(int) });
            if (activate?.ReturnType != typeof(IOSLoad) || activate.GetParameters()[0].Name != "lc" ||
                read?.ReturnType != typeof(List<NodalLoad>) ||
                !read.GetParameters().Select(parameter => parameter.Name).SequenceEqual(new[] { "lc", "nId" }) ||
                activate.GetParameters().Concat(read.GetParameters()).Any(parameter => parameter.IsOptional))
                throw new InvalidOperationException("Unexpected installed load activation or assignment query signature.");
        }
    }
}
