#nullable enable

using System;
using System.Linq;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Adapters.Models;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

public sealed class SingleLoadAssignmentNative : NodalLoadNative
{
    public int Writes { get; private set; }
    public string? Operation { get; private set; }
    public int[] Ids { get; private set; } = [];
    public int? Direction { get; private set; }
    public double[] Values { get; private set; } = [];
    public object Reply { get; set; } = 0;
    public int? SwitchAfterWrite { get; set; }

    public object AddMemberConcForce(int[] ids, int direction, double magnitude, double position, double eccentricity) =>
        Record(nameof(AddMemberConcForce), ids, direction, [magnitude, position, eccentricity]);

    public object AddMemberConcMoment(int[] ids, int direction, double magnitude, double position, double eccentricity) =>
        Record(nameof(AddMemberConcMoment), ids, direction, [magnitude, position, eccentricity]);

    public object AddMemberLinearVari(int[] ids, int direction, double start, double end, double middle) =>
        Record(nameof(AddMemberLinearVari), ids, direction, [start, end, middle]);

    public object AddMemberTrapezoidal(int[] ids, int direction, double start, double end, double startPosition, double endPosition) =>
        Record(nameof(AddMemberTrapezoidal), ids, direction, [start, end, startPosition, endPosition]);

    public object AddMemberUniformForce(int[] ids, int direction, double magnitude, double start, double end, double eccentricity) =>
        Record(nameof(AddMemberUniformForce), ids, direction, [magnitude, start, end, eccentricity]);

    public object AddMemberUniformMoment(int[] ids, int direction, double magnitude, double start, double end, double eccentricity) =>
        Record(nameof(AddMemberUniformMoment), ids, direction, [magnitude, start, end, eccentricity]);

    public object AddNodalLoad(int[] ids, double fx, double fy, double fz, double mx, double my, double mz) =>
        Record(nameof(AddNodalLoad), ids, null, [fx, fy, fz, mx, my, mz]);

    private object Record(string operation, int[] ids, int? direction, double[] values)
    {
        Writes++;
        Operation = operation;
        Ids = ids;
        Direction = direction;
        Values = values;
        Calls.Add(operation);
        if (SwitchAfterWrite is int changedCase)
            ActiveNumberOverride = changedCase;
        return Reply;
    }
}

internal static class SingleLoadAssignmentFixture
{
    internal static void Verify()
    {
        var native = new SingleLoadAssignmentNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad adapter = wrapper.Load;
        var concrete = (OSLoadAdapter)adapter;
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
        var node = new Node { Id = 11 };
        var beam = new Beam { Id = 13 };
        var forces = new Forces(1, -2, 3, 0, -5, 6);

        Check(adapter.AddNodalLoad(loadCase: primary, node: node, forces: forces), adapter, native,
            "AddNodalLoad", 11, null, [1, -2, 3, 0, -5, 6], reference: false);
        Check(concrete.AddNodalLoad(loadCase: reference, node: node, forces: forces), adapter, native,
            "AddNodalLoad", 11, null, [1, -2, 3, 0, -5, 6], reference: true);

        (MemberLoad Load, string Operation, double[] Values)[] cases =
        [
            (new MemberConcentratedLoad(LoadDirection.GlobalY, -3, 1.2, -0.25), "AddMemberConcForce", [-3, 1.2, -0.25]),
            (new MemberConcentratedMoment(LoadDirection.GlobalZ, 8, 0, 0.125), "AddMemberConcMoment", [8, 0, 0.125]),
            (new MemberLinearVaryingLoad(LoadDirection.LocalY, -4, 3, 7), "AddMemberLinearVari", [-4, 7, 3]),
            (new MemberTrapezoidalLoad(LoadDirection.LocalX, -4, 2, 0.15, 1.1), "AddMemberTrapezoidal", [-4, 2, 0.15, 1.1]),
            (new MemberUniformlyDistributedLoad(LoadDirection.ProjectedY, -4, 0, 0, -0.2), "AddMemberUniformForce", [-4, 0, 0, -0.2]),
            (new MemberUniformMoment(LoadDirection.LocalZ, 10, 0.1, 1.2, 0.3), "AddMemberUniformMoment", [10, 0.1, 1.2, 0.3])
        ];

        MemberLoad existing = cases[0].Load;
        beam.MemberLoadItems.Add(existing);
        foreach (var (assignment, operation, values) in cases)
        {
            assignment.LoadCase = reference;
            Check(adapter.AddMemberLoad(lc: primary, beam: beam, ml: assignment), adapter, native,
                operation, 13, (int)assignment.Direction, values, reference: false);
            assignment.LoadCase = primary;
            Check(concrete.AddMemberLoad(lc: reference, beam: beam, ml: assignment), adapter, native,
                operation, 13, (int)assignment.Direction, values, reference: true);
            if (!ReferenceEquals(assignment.LoadCase, primary))
                throw new InvalidOperationException("The managed member load case was changed.");
        }

        if (native.Writes != 2 + 2 * cases.Length || node.NodalLoadItems.Count != 0 ||
            beam.MemberLoadItems.Count != 1 || !ReferenceEquals(beam.MemberLoadItems[0], existing))
            throw new InvalidOperationException("An assignment was repeated or a managed load list was changed.");
    }

    private static void Check(IOSLoad result, IOSLoad adapter, SingleLoadAssignmentNative native,
        string operation, int id, int? direction, double[] values, bool reference)
    {
        string activation = reference ? "activate reference 7" : "activate primary 7";
        if (!ReferenceEquals(result, adapter) || native.Operation != operation ||
            !native.Ids.SequenceEqual(new[] { id }) || native.Direction != direction ||
            !native.Values.SequenceEqual(values) || native.ReferenceActive != reference ||
            native.ActiveCase != 7 || !native.Calls.TakeLast(4).SequenceEqual(
                new[] { activation, "active number", operation, "active number" }))
            throw new InvalidOperationException($"Unexpected {operation} arguments, activation or acknowledgement.");
    }
}
