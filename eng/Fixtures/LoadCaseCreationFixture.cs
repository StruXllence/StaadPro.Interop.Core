#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Adapters.Models;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

public sealed class LoadCaseCreationRoot(LoadCaseCreationNative load)
{
    public LoadCaseCreationNative Load { get; } = load;
}

public sealed class LoadCaseCreationNative
{
    public List<int> PrimaryIds { get; } = [3];
    public List<int> ReferenceIds { get; } = [4];
    public List<int> CombinationIds { get; } = [20];
    public List<(LoadCaseType Family, int Id, string Title, int Type)> Creations { get; } = [];
    public int InventoryCalls { get; private set; }
    public int AutomaticPrimaryCalls { get; private set; }
    public int AutomaticPrimaryId { get; set; } = 41;
    public bool PublishCreatedCase { get; set; } = true;
    public Func<int, object> Reply { get; set; } = static id => id;
    public List<(int[] Ids, bool IsReferenceLoad)> Clears { get; } = [];
    public object ClearReply { get; set; } = 1;
    public List<(int Type, int[] Ids)> CreatedLists { get; } = [];
    public object ListReply { get; set; } = 0;
    public List<(int Number, int Type, int[] Ids)> CreatedEnvelopes { get; } = [];
    public object? EnvelopeReply { get; set; } = true;

    public int GetPrimaryLoadCaseCount() => Count(PrimaryIds);
    public int GetReferenceLoadCaseCount() => Count(ReferenceIds);
    public int GetLoadCombinationCaseCount() => Count(CombinationIds);

    public List<(int Combination, int Source, double Factor)> CombinationFactors { get; } = [];
    public Func<int, int, object> FactorReply { get; set; } = static (_, _) => 0;

    public object CreateNewLoadCombination(string title, int id) =>
        Create(LoadCaseType.LoadCombination, CombinationIds, id, title, (int)LoadType.None);

    public object AddLoadAndFactorToCombination(int combination, int source, double factor)
    {
        CombinationFactors.Add((combination, source, factor));
        return FactorReply(combination, source);
    }

    public bool GetPrimaryLoadCaseNumbers(ref object result)
    {
        Copy(PrimaryIds, ref result);
        return true;
    }

    public int GetReferenceLoadCaseNumbers(ref object result) => Copy(ReferenceIds, ref result);
    public int GetLoadCombinationCaseNumbers(ref object result) => Copy(CombinationIds, ref result);

    public object CreateNewPrimaryLoadEx(string title, int loadType)
    {
        AutomaticPrimaryCalls++;
        return Create(LoadCaseType.PrimaryLoad, PrimaryIds, AutomaticPrimaryId, title, loadType);
    }

    public object CreateNewPrimaryLoadEx2(string title, int loadType, int id) =>
        Create(LoadCaseType.PrimaryLoad, PrimaryIds, id, title, loadType);

    public object CreateNewReferenceLoad(int id, string title, int loadType) =>
        Create(LoadCaseType.ReferenceLoad, ReferenceIds, id, title, loadType);

    public object ClearPrimaryLoadCase(int[] ids, bool isReferenceLoad)
    {
        Clears.Add((ids, isReferenceLoad));
        return ClearReply;
    }

    public List<int[]> DedicatedReferenceClears { get; } = new();

    public object ClearReferenceLoadCase(int[] ids)
    {
        DedicatedReferenceClears.Add(ids);
        return ClearReply;
    }

    public object CreateLoadList(int type, int[] ids)
    {
        CreatedLists.Add((type, ids));
        return ListReply;
    }

    public object? CreateLoadEnvelop(int number, int type, int[] ids)
    {
        CreatedEnvelopes.Add((number, type, ids));
        return EnvelopeReply;
    }

    private int Count(List<int> ids)
    {
        InventoryCalls++;
        return ids.Count;
    }

    private int Copy(List<int> ids, ref object result)
    {
        InventoryCalls++;
        result = ids.ToArray();
        return ids.Count;
    }

    private object Create(LoadCaseType family, List<int> inventory, int id, string title, int loadType)
    {
        Creations.Add((family, id, title, loadType));
        if (PublishCreatedCase)
            inventory.Add(id);
        return Reply(id);
    }
}

internal static class LoadCaseCreationFixture
{
    internal static void VerifyPrimaryBatchCreation()
    {
        var native = new LoadCaseCreationNative();
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var cases = new HashSet<ILoadCase>
        {
            new CaseDefinition(11, " Wind ", LoadCaseType.PrimaryLoad, LoadType.Wind),
            new LoadCase(4, "Dead", loadType: LoadType.Dead)
        };
        if (!ReferenceEquals(load.CreatePrimaryLoadCases(primaryLoads: cases), load) ||
            !native.Creations.SequenceEqual(new[]
            {
                (LoadCaseType.PrimaryLoad, 4, "Dead", (int)LoadType.Dead),
                (LoadCaseType.PrimaryLoad, 11, " Wind ", (int)LoadType.Wind)
            }) ||
            !native.PrimaryIds.SequenceEqual(new[] { 3, 4, 11 }) || native.AutomaticPrimaryCalls != 0 ||
            !native.ReferenceIds.SequenceEqual(new[] { 4 }) || native.InventoryCalls != 8)
            throw new InvalidOperationException("Primary creation did not preserve explicit numbers and verify the batch inventory.");
    }

    internal static void VerifyReferenceBatchCreation()
    {
        var native = new LoadCaseCreationNative();
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var cases = new HashSet<ILoadCase>
        {
            new CaseDefinition(20, " Live ", LoadCaseType.ReferenceLoad, LoadType.Live),
            new LoadCase(3, "Dead", LoadCaseType.ReferenceLoad, LoadType.Dead)
        };
        if (!ReferenceEquals(load.CreateReferenceLoadCases(referenceLoads: cases), load) ||
            !native.Creations.SequenceEqual(new[]
            {
                (LoadCaseType.ReferenceLoad, 3, "Dead", (int)LoadType.Dead),
                (LoadCaseType.ReferenceLoad, 20, " Live ", (int)LoadType.Live)
            }) ||
            !native.ReferenceIds.SequenceEqual(new[] { 4, 3, 20 }) || native.InventoryCalls != 4 ||
            !native.PrimaryIds.SequenceEqual(new[] { 3 }) || !native.CombinationIds.SequenceEqual(new[] { 20 }))
            throw new InvalidOperationException("Reference creation did not preserve the reference namespace and verify the batch inventory.");
    }

    internal static void VerifyCombinationBatchCreation()
    {
        var native = new LoadCaseCreationNative();
        native.PrimaryIds.Add(7);
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        EditorLoadCombination[] input =
        [
            new(22, " First ", "7 1.5 3 -0.75"),
            new(24, "Skipped", "3 0"),
            new(21, "Second", "3 2")
        ];
        if (!ReferenceEquals(load.CreateLoadCombinations(loadCombinations: input), load) ||
            !native.Creations.SequenceEqual(new[]
            {
                (LoadCaseType.LoadCombination, 22, " First ", (int)LoadType.None),
                (LoadCaseType.LoadCombination, 21, "Second", (int)LoadType.None)
            }) ||
            !native.CombinationFactors.SequenceEqual(new[] { (22, 7, 1.5), (22, 3, -0.75), (21, 3, 2d) }) ||
            !native.CombinationIds.SequenceEqual(new[] { 20, 22, 21 }) || native.InventoryCalls != 7)
            throw new InvalidOperationException("Combination creation did not preserve headers, signed factors and verified numbers.");
    }

    internal static void VerifyDirectCreation()
    {
        var native = new LoadCaseCreationNative();
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;

        int primary = load.CreateNewPrimaryLoad(lcTitle: " Office live load ", loadType: LoadType.Live);
        int reference = concrete.CreateNewReferenceLoad(lcId: 20, lcTitle: string.Empty, loadType: LoadType.Dead);
        var expected = new[]
        {
            (LoadCaseType.PrimaryLoad, 41, " Office live load ", (int)LoadType.Live),
            (LoadCaseType.ReferenceLoad, 20, string.Empty, (int)LoadType.Dead)
        };
        if (primary != 41 || reference != 20 || native.AutomaticPrimaryCalls != 1 ||
            !native.Creations.SequenceEqual(expected) || !native.PrimaryIds.SequenceEqual(new[] { 3, 41 }) ||
            !native.ReferenceIds.SequenceEqual(new[] { 4, 20 }) || !native.CombinationIds.SequenceEqual(new[] { 20 }))
            throw new InvalidOperationException("Direct creation did not preserve native numbering, case families or titles.");
    }

    internal static void VerifyCreationFromCases()
    {
        var native = new LoadCaseCreationNative();
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        var reference = new LoadCase(20, string.Empty, LoadCaseType.PrimaryLoad, LoadType.Dead);
        var primary = new LoadCase(20, " Office live load ", LoadCaseType.ReferenceLoad, LoadType.Live);

        int referenceNumber = load.CreateNewReferenceLoad(lc: reference);
        int primaryNumber = concrete.CreateNewPrimaryLoadEx(lc: primary);
        var numberedPrimary = new LoadCase(4, " Roof wind ", LoadCaseType.ReferenceLoad, LoadType.Wind);
        int numberedPrimaryNumber = load.CreateNewPrimaryLoadEx2(lc: numberedPrimary);
        var expected = new[]
        {
            (LoadCaseType.ReferenceLoad, 20, string.Empty, (int)LoadType.Dead),
            (LoadCaseType.PrimaryLoad, 41, " Office live load ", (int)LoadType.Live),
            (LoadCaseType.PrimaryLoad, 4, " Roof wind ", (int)LoadType.Wind)
        };
        if (referenceNumber != 20 || primaryNumber != 41 || numberedPrimaryNumber != 4 || native.AutomaticPrimaryCalls != 1 ||
            !native.Creations.SequenceEqual(expected))
            throw new InvalidOperationException("Creation from a case did not use the fields and native numbering for the requested family.");

        if ((reference.Id, reference.Title, reference.CaseType, reference.Type) !=
            (20, string.Empty, LoadCaseType.PrimaryLoad, LoadType.Dead) ||
            (primary.Id, primary.Title, primary.CaseType, primary.Type) !=
            (20, " Office live load ", LoadCaseType.ReferenceLoad, LoadType.Live) ||
            (numberedPrimary.Id, numberedPrimary.Title, numberedPrimary.CaseType, numberedPrimary.Type) !=
            (4, " Roof wind ", LoadCaseType.ReferenceLoad, LoadType.Wind))
            throw new InvalidOperationException("Creation changed the supplied load cases.");
    }

    internal static void VerifyPrimaryOnlyClearing()
    {
        var native = new LoadCaseCreationNative();
        native.PrimaryIds.Add(7);
        native.ReferenceIds.Add(3);
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));

        if (!wrapper.Load.ClearPrimaryLoadCases(new[] { 7, 3, 7 }))
            throw new InvalidOperationException("Primary ID clearing failed.");

        ILoadCase[] records =
        [
            new LoadCase(3, "Reference", LoadCaseType.ReferenceLoad),
            new LoadCase(20, "Combination", LoadCaseType.LoadCombination),
            new CaseDefinition(7, "Primary", LoadCaseType.PrimaryLoad, LoadType.None),
            new LoadCase(3),
            new LoadCase(7)
        ];
        if (!wrapper.Load.ClearPrimaryLoadCases(records) ||
            native.Clears.Count != 2 || native.DedicatedReferenceClears.Count != 0 ||
            native.Clears.Any(batch => batch.IsReferenceLoad || !batch.Ids.SequenceEqual(new[] { 7, 3, 7 })) ||
            native.InventoryCalls != 6)
            throw new InvalidOperationException("Both primary clearing overloads must use the same ordered primary batch.");
    }

    internal static void VerifyReferenceClearing()
    {
        var native = new LoadCaseCreationNative();
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        native.ReferenceIds.Add(7);
        if (!wrapper.Load.ClearReferenceLoadCases(new[] { 7, 4, 7 }) ||
            !native.DedicatedReferenceClears.Single().SequenceEqual(new[] { 7, 4, 7 }) ||
            native.Clears.Count != 0 || native.InventoryCalls != 2)
            throw new InvalidOperationException("Reference clearing did not use the dedicated native route.");
    }

    internal static void VerifyClearingFromCaseRecords()
    {
        var native = new LoadCaseCreationNative();
        native.PrimaryIds.Add(4);
        native.ReferenceIds.Add(3);
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        ILoadCase primary = new CaseDefinition(3, "Primary", LoadCaseType.PrimaryLoad, LoadType.None);
        ILoadCase reference = new CaseDefinition(4, "Reference", LoadCaseType.ReferenceLoad, LoadType.None);
        ILoadCase[] records = [reference, primary, new LoadCase(3, "Reference", LoadCaseType.ReferenceLoad), reference];

        bool primaryCleared = load.ClearPrimaryLoadCase(loadCase: primary);
        bool referencesCleared = concrete.ClearReferenceLoadCases(loadCases: records);

        var primaryBatch = native.Clears.Single();
        var referenceBatch = native.DedicatedReferenceClears.Single();
        if (!primaryCleared || !referencesCleared ||
            primaryBatch.IsReferenceLoad || !primaryBatch.Ids.SequenceEqual(new[] { 3 }) ||
            !referenceBatch.SequenceEqual(new[] { 4, 3, 4 }))
            throw new InvalidOperationException("Case record clearing selected the wrong family or changed the submission order.");
    }

    internal static void VerifyFlaggedAndSingleReferenceClearing()
    {
        var native = new LoadCaseCreationNative();
        native.PrimaryIds.Add(4);
        native.ReferenceIds.Add(3);
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        ILoadCase primary = new CaseDefinition(3, "Primary", LoadCaseType.PrimaryLoad, LoadType.None);
        ILoadCase reference = new CaseDefinition(4, "Reference", LoadCaseType.ReferenceLoad, LoadType.None);
        ILoadCase[] records = [reference, primary, new LoadCase(3, "Reference", LoadCaseType.ReferenceLoad), reference, primary];

        bool primaryCleared = load.ClearPrimaryLoadCases(lcs: records, isReferenceLoad: false);
        bool referencesCleared = concrete.ClearPrimaryLoadCases(loadCases: records, isReferenceLoad: true);
        bool referenceCleared = load.ClearReferenceLoadCase(loadCase: reference);

        if (!primaryCleared || !referencesCleared || !referenceCleared || native.Clears.Count != 2 ||
            native.Clears[0].IsReferenceLoad || !native.Clears[0].Ids.SequenceEqual(new[] { 3, 3 }) ||
            !native.Clears[1].IsReferenceLoad || !native.Clears[1].Ids.SequenceEqual(new[] { 4, 3, 4 }) ||
            !native.DedicatedReferenceClears.Single().SequenceEqual(new[] { 4 }))
            throw new InvalidOperationException("Clearing did not select the requested case family and native operation.");
    }

    internal static void VerifySingleCaseClearingByFamily()
    {
        var native = new LoadCaseCreationNative();
        native.ReferenceIds.Add(3);
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        ILoadCase primary = new CaseDefinition(3, "Primary", LoadCaseType.PrimaryLoad, LoadType.None);
        ILoadCase reference = new CaseDefinition(3, "Reference", LoadCaseType.ReferenceLoad, LoadType.None);

        if (!load.ClearPrimaryLoadCase(loadCase: primary, isReferenceLoad: false) ||
            !concrete.ClearPrimaryLoadCase(loadCase: reference, isReferenceLoad: true) ||
            native.Clears.Count != 2 || native.Clears[0].IsReferenceLoad || !native.Clears[1].IsReferenceLoad ||
            native.Clears.Any(batch => !batch.Ids.SequenceEqual(new[] { 3 })) ||
            native.DedicatedReferenceClears.Count != 0)
            throw new InvalidOperationException("Single-case clearing did not use the selected family and flag.");
    }

    internal static void VerifyEnvelopeCreation()
    {
        var native = new LoadCaseCreationNative();
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        int[] numbers = [17, 41, 17];
        int enumerations = 0;
        var existing = new EditorLoadCombination(201, "Strength combination", "17 1.5\r\n41 -0.75");

        IOSLoad first = load.CreateLoadEnvelopExt(envelopId: 7, envelopType: LoadEnvelopType.Serviceability, loadCaseList: numbers);
        native.EnvelopeReply = (short)-1;
        IOSLoad second = concrete.CreateLoadEnvelopExt(envelopId: 8, envelopType: LoadEnvelopType.Strength, loadCombinations: Combinations());

        if (!ReferenceEquals(first, load) || !ReferenceEquals(second, load) || enumerations != 1 ||
            native.CreatedEnvelopes.Count != 2 || native.InventoryCalls != 0 || native.Creations.Count != 0)
            throw new InvalidOperationException("Envelope creation must use the current binding and submit one command per request.");

        var (firstNumber, firstType, firstIds) = native.CreatedEnvelopes[0];
        var (secondNumber, secondType, secondIds) = native.CreatedEnvelopes[1];
        if (firstNumber != 7 || firstType != 2 || ReferenceEquals(firstIds, numbers) || !firstIds.SequenceEqual(numbers) ||
            secondNumber != 8 || secondType != 5 || !secondIds.SequenceEqual(new[] { 201, 305, 201 }))
            throw new InvalidOperationException("Envelope creation must preserve the selected IDs, order, duplication and native codes.");

        IEnumerable<EditorLoadCombination> Combinations()
        {
            enumerations++;
            yield return existing;
            yield return null!;
            yield return new EditorLoadCombination(202, "Blank", " ");
            yield return new EditorLoadCombination(203, "Zero factor", "17 0");
            yield return new EditorLoadCombination(204, "Zero case", "0 0.5");
            yield return new EditorLoadCombination(305, "Another combination", "41 1");
            yield return existing;
        }
    }

    internal static void VerifyLoadListCreation()
    {
        var native = new LoadCaseCreationNative { ListReply = (short)0 };
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        int[] numbers = [20, 3, 20];
        object standardReply = load.CreateLoadList(loadListType: LoadListType.LoadList, loadCaseIds: numbers);

        native.ListReply = 0L;
        int[] envelopes = [7, 4];
        object envelopeReply = concrete.CreateLoadList(loadListType: LoadListType.EnvelopList, loadCaseIds: envelopes);

        if (standardReply is not short standard || standard != 0 ||
            !ReferenceEquals(envelopeReply, native.ListReply) || native.CreatedLists.Count != 2 ||
            native.CreatedLists[0].Type != 0 || native.CreatedLists[1].Type != 1 ||
            !native.CreatedLists[0].Ids.SequenceEqual(numbers) || !native.CreatedLists[1].Ids.SequenceEqual(envelopes) ||
            ReferenceEquals(native.CreatedLists[0].Ids, numbers) || ReferenceEquals(native.CreatedLists[1].Ids, envelopes) ||
            native.InventoryCalls != 0)
            throw new InvalidOperationException("Load list creation did not preserve the selector, input snapshot or native result.");
    }

    internal static void VerifyClearing()
    {
        var native = new LoadCaseCreationNative();
        native.PrimaryIds.Add(4);
        native.ReferenceIds.Add(3);
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        int[] selection = [4, 3, 4];

        bool primaryCleared = load.ClearPrimaryLoadCases(lcIds: selection, isReferenceLoad: false);
        native.ClearReply = true;
        bool referenceCleared = concrete.ClearPrimaryLoadCases(lcIds: selection, isReferenceLoad: true);

        if (!primaryCleared || !referenceCleared || native.Clears.Count != 2 ||
            native.Clears[0].IsReferenceLoad || !native.Clears[1].IsReferenceLoad ||
            native.Clears.Any(call => !call.Ids.SequenceEqual(selection) || ReferenceEquals(call.Ids, selection)))
            throw new InvalidOperationException("Clearing did not preserve the selected family and ordered ID snapshot.");
    }

    internal static void Verify()
    {
        var native = new LoadCaseCreationNative();
        using var wrapper = new OpenStaadWrapper(new LoadCaseCreationRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        var primary = new LoadCase(11, " Wind roof ", LoadCaseType.PrimaryLoad, LoadType.Wind);
        ILoadCase reference = new CaseDefinition(20, "Equipment dead load", LoadCaseType.ReferenceLoad, LoadType.Dead);

        if (!ReferenceEquals(load.CreateNewLoadCase(lc: primary), load) ||
            !ReferenceEquals(concrete.CreateNewLoadCase(lc: reference), load) ||
            concrete.CreateNewPrimaryLoad(lcId: 4, lcTitle: string.Empty, loadType: LoadType.None) != 4)
            throw new InvalidOperationException("Load creation did not return the expected adapter or case number.");

        var expected = new[]
        {
            (LoadCaseType.PrimaryLoad, 11, " Wind roof ", (int)LoadType.Wind),
            (LoadCaseType.ReferenceLoad, 20, "Equipment dead load", (int)LoadType.Dead),
            (LoadCaseType.PrimaryLoad, 4, string.Empty, (int)LoadType.None)
        };
        if (!native.Creations.SequenceEqual(expected) || !native.PrimaryIds.SequenceEqual(new[] { 3, 11, 4 }) ||
            !native.ReferenceIds.SequenceEqual(new[] { 4, 20 }) || !native.CombinationIds.SequenceEqual(new[] { 20 }) ||
            primary.Title != " Wind roof " || reference.CaseType != LoadCaseType.ReferenceLoad)
            throw new InvalidOperationException("Load creation changed the dispatch order, titles, case families or input records.");
    }

    private sealed class CaseDefinition(int id, string title, LoadCaseType caseType, LoadType loadType) : ILoadCase
    {
        public int Id { get; } = id;
        public string Title { get; } = title;
        public LoadCaseType CaseType { get; set; } = caseType;
        public LoadType Type { get; set; } = loadType;
    }
}
