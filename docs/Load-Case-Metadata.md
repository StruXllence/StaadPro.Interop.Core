# Load-case metadata

The Load adapter returns detached metadata through the existing `ILoadCase`, `LoadCase`, `LoadCaseType` and `LoadType` contracts. Metadata queries leave the active case and assignments untouched.

| Method | Return and selection behavior |
| --- | --- |
| `GetAllPrimaryLoadCases()` | Set of all primary metadata records. |
| `GetAllReferenceLoadCases()` | Set of all reference metadata records. |
| `GetPrimaryLoadCaseFromId(lcId)` | One primary record, read directly by positive ID. |
| `GetReferenceLoadCaseFromId(lcId)` | One reference record, read directly by positive ID. |
| `GetPrimaryLoadCasesFromIds(loadCasesIds)` | Ordered list with duplicate IDs preserved as independent records. |
| `GetReferenceLoadCasesFromIds(loadCasesIds)` | Ordered reference list with the same duplicate semantics. |
| `GetLoadCombinationCaseFromId(lcId)` | One combination record after verifying membership in the combination inventory. |
| `GetLoadCombinationCasesFromIds(lcIds)` | Eager set of unique requested combinations; membership checked before reading any titles. |
| `GetAllLoadCombinationCases()` | Set of all combination metadata records. |
| `GetAllLoadCasesOfType(loadCaseType = PrimaryLoad)` | Eager enumeration of exactly one supported family. |
| `GetLoadCase(lcId, loadCaseType)` | Full-family lookup returning null for an absent positive ID. |
| `GetLoadCases(fromId, toId, loadCaseType)` | Owned list of existing cases in an inclusive positive-ID range. |
| `GetLoadCasesFromIds(loadCasesIds, loadCaseType)` | Owned list of existing matching IDs, with repetitions collapsed and absent IDs omitted. |
| `GetLoadCasesOfType(loadCaseType)` | Owned list of all metadata from one supported family. |
| `GetEnvelopeIds()` | Fresh set of qualified positive envelope IDs; empty for zero inventory count. |

`GetLoadCaseTitle(lcId)` remains a separate literal-title query. A title alone does not prove whether an ID belongs to the primary, reference or combination family.

## Create a load case

Pass an `ILoadCase` with a positive number, a title and a defined engineering load type to `CreateNewLoadCase(lc)`. The case family selects primary or reference creation. Use `CreateNewPrimaryLoad(lcId, lcTitle, loadType)` or `CreateNewReferenceLoad(lcId, lcTitle, loadType)` to supply the case fields directly and receive the verified number.

Call `CreateNewPrimaryLoad(lcTitle, loadType)` to use OpenSTAAD's automatic numbering. The wrapper checks that the returned number was free in the primary and combination inventories before creation and that it appears in the primary inventory afterward. [Bentley OpenSTAAD primary load creation](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0112388).

You can also pass a detached `LoadCase`. `CreateNewReferenceLoad(lc)` uses `Id`, `Title` and `Type` to create a reference definition. `CreateNewPrimaryLoadEx(lc)` uses `Title` and `Type` and lets OpenSTAAD assign the primary case number. Use `CreateNewPrimaryLoadEx2(lc)` when the primary case should use the record's `Id`. The method you call determines the family. Each overload leaves the record untouched. Use the returned number for subsequent calls.

Choose a free number for the case family. Primary cases and combinations share their numbers. Reference definitions have their own numbers. The wrapper checks for conflicts before writing and confirms the newly created case in its inventory. If either the native reply or inventory cannot confirm creation, inspect the model before retrying. [Bentley primary load creation](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.0/Help/en/topics/User_Interface/r-stpst-dbox_Create_Primary_Load_Case.html) · [Bentley reference load numbering](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v19/en/GUID-328BD1B9-DC11-4F3F-996B-369645A3CD72.html).

## Create a set of primary load cases

Pass a `HashSet<ILoadCase>` to `CreatePrimaryLoadCases(primaryLoads)` for explicitly numbered primary creation. The method captures each number, title and engineering type and checks for duplicates and conflicts with existing primary cases or combinations. It submits cases by ascending ID and returns the Load adapter after checking the final inventory. A null or empty set makes no writes. Use the automatic numbering overload of `CreateNewPrimaryLoad` when STAAD should assign a number.

A failure can leave earlier cases in the model. Inspect the inventory before submitting the remaining cases.

## Create a set of reference load cases

Use `CreateReferenceLoadCases(referenceLoads)` for a `HashSet<ILoadCase>` of explicitly numbered reference definitions. Each case needs a positive ID, title and engineering load type. A number can also belong to a primary case or combination in the same model. The method validates all entries and checks the reference inventory, creates cases by ascending ID and checks the final inventory. Use `CreateNewReferenceLoad` when creating one case.

Creating a definition leaves assignments and saving to the caller. If a native call fails during creation or verification, inspect the current reference inventory before retrying because earlier definitions can remain.

## Clear load items

Use `ClearPrimaryLoadCase(loadCase)` for a single `ILoadCase` classified as primary. Use `ClearPrimaryLoadCases(lcIds)` to empty primary cases by number and retain their definitions. Pass `IEnumerable<ILoadCase>` to select from case records instead. This overload skips reference cases and combinations, preserves the order and duplicates of the selected primary cases, and validates their IDs in the current model.

Use `ClearPrimaryLoadCases(lcIds, isReferenceLoad)` to choose the case family for a list of numbers. The single-record `ClearPrimaryLoadCase(loadCase, isReferenceLoad)` and the `ILoadCase` batch overload apply the flag to record selection. Pass `false` to select primary records or `true` to select reference records. The same number can belong to both families. For an empty batch, specify the element type or use the parameter name to select the overload. [Bentley OpenSTAAD load-case operations](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2026.0.1/ReadMe/en/topics/ReadMe/c-stpst_Revision_History_220100.html).

The wrapper validates all IDs in the selected inventory before sending one batch to OpenSTAAD. An empty selection returns `true`. The wrapper maps OpenSTAAD status 1 to `true` and status 0 to `false`. Inspect the affected cases after a failed call before trying again.

Use `ClearReferenceLoadCase(loadCase)` for one reference record, `ClearReferenceLoadCases(lcIds)` to clear reference cases by number or `ClearReferenceLoadCases(loadCases)` to select reference records from an `IEnumerable<ILoadCase>`. These methods check the reference inventory and use the dedicated OpenSTAAD reference clear call. The record overload preserves order and duplicates. For an empty selection, use `Array.Empty<int>()` or `Array.Empty<ILoadCase>()` to select the desired overload.

## Create a load list

Call `CreateLoadList(LoadListType.LoadList, loadCaseIds)` with positive load case or combination numbers. Use `LoadListType.EnvelopList` when the numbers identify load envelopes. The wrapper sends the supplied order and duplicates to OpenSTAAD, which evaluates the list contents. [Bentley load-list documentation](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0115943).

A successful call returns the native integral zero status. A nonzero or malformed status throws `InvalidOperationException`. OpenSTAAD also decides how to handle an empty array. A list can affect subsequent commands that use it.

## IDs, input enumeration and duplicates

IDs must be positive; the native zero/active-case shortcut is not accepted. List input must be non-null and is enumerated once under the Load operation lease. Every ID is validated and captured before native reads. A failing enumerator or invalid ID throws without returning partial data.

Each supplied sequence is limited to **100,000 entries**, including duplicates before deduplication. Empty requested lists return fresh empty collections without native calls.

Primary and reference ID-list methods preserve order and repetitions. Repeated IDs produce distinct `LoadCase` instances. They call the relevant title API followed by the engineering type API, without enumerating the entire family.

Combination-list requests have different semantics: duplicate IDs produce one record, set iteration order is unspecified, and a nonempty request reads the combination inventory once. **All requested IDs must be present before any titles are read.** Single-combination retrieval also verifies membership first and reads only the requested title. An ID present only in another family throws `InvalidOperationException` rather than becoming a falsely labeled combination or null result.

Choose a family-specific ID-list method when the family and IDs are known. Use `GetAllLoadCasesOfType` when all metadata from one family is required. It defaults to PrimaryLoad and supports ReferenceLoad and LoadCombination; RepeatLoad and undefined enum values throw `NotSupportedException` before native access. It never merges families or silently substitutes a supported one.

## Native inventory qualification

All-case and combination-membership queries read a qualified count followed by native case numbers when the count is nonzero. Counts must be integral, nonnegative and at most 100,000. A zero count returns an empty inventory without requesting numbers or metadata; a requested single combination then fails membership.

Number buffers start as unwritten Int32 sentinels. Native arrays must have one dimension, exactly the expected length and Int32 elements; every ID must be positive and unique. Replacement arrays and nonzero lower bounds are accepted. Null, unwritten, duplicate, nonpositive or wrongly shaped buffers throw.

Primary and combination number retrieval accept **Boolean true or an integral count equal to the separate inventory count**. False fails; true is never coerced to one. Boolean success requires a count recheck after array qualification, before metadata retrieval. An integral zero is not success for a nonempty inventory. Reference number retrieval retains its integral-count contract and rejects Boolean values.

Rechecks detect some concurrent changes but cannot make sequential COM observations atomic. Model edits can change membership or titles between reads even when the count stays the same.

## Titles, types and detached records

Primary records use `GetLoadCaseTitle` then `GetLoadType`. References use `GetReferenceLoadCaseTitle` then `GetReferenceLoadType`. Exact string titles—including empty text, whitespace, Unicode and literal `NONE`—are preserved. Null/non-string responses are errors. Primary/reference IDs may overlap; their metadata is read from the specified family. Engineering types must be defined `LoadType` codes 0–23.

Combinations use `GetLoadCaseTitle` after membership qualification. Their `CaseType` is LoadCombination and `Type` is always **LoadType.None (23)**. No `GetLoadType` call is made, and no primary engineering classification is inferred. Factors, constituent cases, repeat-load definitions and result availability are not loaded.

`ILoadCase` exposes read-only metadata properties. Returned objects are concrete, editable `LoadCase` records; modifying a concrete record does not submit native changes. Their existing managed property store supplies notifications without JSON or UI-framework dependencies. Records are independent of native buffers and previous calls.

Equality and hashing use **Id, CaseType and Type**, not Title. Remove an object from a HashSet before changing those identity fields, or rebuild the set. Returned sets have unspecified iteration order. Re-enumerating a returned collection performs no COM work; call the method again for a new observation.

## Family lookup, range and ID filters

All four convenience methods require an explicit supported family and eagerly read its complete inventory and metadata. `GetLoadCase` requires a positive ID and returns null when that ID is absent. A malformed or failing metadata response for another case still propagates. `GetLoadCasesOfType` copies the family metadata set to a fresh editable list. It has no optional family default.

`GetLoadCases` validates positive inclusive bounds and rejects a reversed range. It filters existing metadata without generating every integer between the bounds, so an upper bound of `int.MaxValue` does not create a huge range allocation. Equal bounds select at most one existing case. Empty matches return an empty list.

`GetLoadCasesFromIds` is a family filter. It captures non-null positive IDs exactly once under the operation lease, validates every input and limits the sequence to 100,000 entries before deduplication. Duplicate IDs select one existing record and missing IDs are omitted. Input ordering does not determine output ordering. Empty valid input returns a fresh empty list without native calls. Unsupported families are rejected even for empty input. The direct primary/reference ID-list methods retain their request-order/repetition contracts, while combination requests retain their membership-error contract.

Results are eager and independently owned. Re-enumeration makes no native calls, and later list/input edits do not recompute selection. Family iteration order is unspecified. Coordinate external model edits with the owning thread because the sequence of native reads is not atomic.

## Envelope identifiers

`GetEnvelopeIds` reads `GetEnvelopeCount` as an integral number between zero and 100,000. Zero returns a fresh empty set without fetching IDs. For a positive count it initializes an Int32 sentinel buffer and calls `GetEnvelopeIDs`. Bentley's documented long return requires **integer 1** for success. Boolean true, an ID count greater than one, zero, negative values and unsupported scalar shapes throw.

A successful response must provide exactly the reported number of positive, distinct, written Int32 IDs in one array dimension. Replacement buffers and nonzero lower bounds are supported. The method rechecks the count after validating the buffer and throws if it changed. Count rechecking cannot detect every external model edit. The returned HashSet owns independent storage and has unspecified iteration order. Envelope identifiers have their own namespace; this method does not retrieve classifications, case membership or factors. A valid empty inventory returns an empty set, while malformed outputs and native failures throw.

## Activate a case and read nodal loads

Call `SetLoadCaseActive(lc)` to explicitly activate a primary or reference case by positive ID. It checks the ID in the requested family, uses that family's activation method and confirms the active number. The method returns the current Load adapter. The requested case remains active after a successful switch. [Bentley OpenSTAAD reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.0/Help/en/topics/OpenSTAAD/General/t-stpst_OpenSTAAD_API_Documentation.html).

Call `GetNodalLoads(lc, nId)` with the positive analytical node number. It activates the case as part of the call and reads assigned loads in native record order. Each `NodalLoad` retains the supplied case reference and owns six editable global force and moment components. Values preserve native signs and read-back units. For solved reactions use the Output adapter.

The adapter checks the active number and assignment count around a positive fetch. A zero assignment count returns an empty list. The component fetch requires integral status zero and six complete finite Double arrays. The query keeps the activated case when a later read fails. Serialize access to the shared STAAD session on the owning COM thread.

## Read concentrated member loads

Call `GetMemberConcentratedLoads(lc, mId)` for assigned concentrated forces or `GetMemberConcentratedMoments(lc, mId)` for assigned concentrated moments. Supply the positive analytical member number and an existing primary or reference case. Each call activates that case and returns a new list in the order reported by OpenSTAAD. Each record retains the supplied case object and preserves the direction, signed magnitude, position along the member from its starting end, and perpendicular shear-center offset. The adapter retains the units returned by OpenSTAAD. [Bentley member load specification](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.0/Help/en/topics/Commands_TechRef/r-stpst_Member_Load_Specification.html).

Direction codes 1 through 6 map to the local and global axes. The adapter also preserves the defined projected direction codes 7 through 9 when a binding reports them. A zero count yields an empty list. A positive count requires integral status zero and complete direction, magnitude, position and eccentricity arrays. The adapter rechecks the count and active case after fetching the arrays. The selected case remains active after activation, including if the fetch fails. For solved member forces use the Output adapter.

## Read distributed member loads

Use `GetMemberLinearVaryingLoads(lc, mId)` for a linearly varying or triangular distribution along the member. OpenSTAAD returns the signed start, end and midspan intensities as `W1`, `W2` and `W3`. Read those values from `WStart`, `WEnd` and `WMiddle`, respectively. For a trapezoidal distribution, `GetMemberTrapezoidalLoads(lc, mId)` returns `WStart` and `WEnd` at the loading limits and `SPosition` and `EPosition` for the associated distances along the member. Both distances start at the member's starting end or start offset. Zero distance markers for full-span loads are preserved. [Bentley member load specification](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.0/Help/en/topics/Commands_TechRef/r-stpst_Member_Load_Specification.html).

Supply an existing primary or reference case and a positive analytical member number. The queries retain the supplied case, all returned signs and defined direction codes, and the native force-per-length and length units. Each query returns detached records in native assignment order and leaves the supplied case active. A zero count returns an empty list. A positive count requires integral status zero, complete arrays and matching count and active number at read-back.

## Read uniform member forces and moments

Use `GetMemberUniformlyDistributedLoads(lc, mId)` for assigned uniform forces or `GetMemberUniformMoments(lc, mId)` for assigned uniform moments. Both return the local, global or projected `Direction`, signed `Magnitude`, `SPosition` and `EPosition` along the member, and signed shear-center `Eccentricity`. Force magnitude is force per length. Uniform moment magnitude is moment per length. Span distances and eccentricity use the server's length units. The queries preserve a zero end distance as the native end-of-member marker. [Bentley uniform member loads](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v2024/en/topics/Modeling_Mode/t-stpst_Add_Member_Uniform_Loads.html).

The adapter activates the supplied primary or reference case and returns an independent list of assignments in native order. It checks the count and active case around the fetch, requires an integral zero status and reads complete finite value columns. A verified zero count yields an empty list. Each result retains the supplied case, which stays active after a successful switch.

## Populate concentrated member loads

Use `PopulateMemberConcentratedLoads(forBeams, fromLoadCases)` to append point forces or `PopulateMemberConcentratedMoments(forBeams, fromLoadCases)` to append point moments. Supply beams with positive analytical member numbers and existing primary or reference cases. Each `Beam` owns its `MemberLoadItems` list. The methods retain existing items, append independent records for each occurrence in the input sequences and retain the supplied case object on every new record.

The adapter reads cases in input order, then beams in input order within each case. It appends records in the order OpenSTAAD returns them, after verifying all reads and the captured member and case identities. A failed read leaves the lists intact. An empty beam or case sequence skips native reads. The last successfully activated case stays active.

## Assign a joint load to nodes

Pass an existing primary or reference case, a node sequence and a `Forces` value to `wrapper.Load.AddNodalLoad(loadCase, nodes, forces)`. The method sends one batch with the same six global components for every selected node in the model's input units. It keeps the case active. Call `PopulateNodalLoads` to refresh managed node lists after the write. After a failed acknowledgement, inspect the model before trying again. [Bentley OpenSTAAD nodal load reference](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0112421).

Pass a single `Node` as the second argument to assign the six components to one node. The overload uses the same activation and acknowledgement checks as the batch method.

## Assign a load to one member

Call `AddMemberLoad(lc, beam, ml)` with an existing primary or reference case, a beam with a positive analytical ID, and a member load definition. Use `MemberConcentratedLoad` or `MemberConcentratedMoment` for point assignments, `MemberLinearVaryingLoad` or `MemberTrapezoidalLoad` for varying forces, and `MemberUniformlyDistributedLoad` or `MemberUniformMoment` for uniform assignments. The adapter passes the finite values in the model's input units, including zero span markers and signed eccentricities. OpenSTAAD validates direction compatibility and interprets span distances for the chosen load type. [Bentley member load specification](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2026.0.1/Help/en/topics/Commands_TechRef/r-stpst_Member_Load_Specification.html).

The adapter checks the active case around one native write. Call `PopulateMemberLoads` to refresh the managed lists. Inspect the model before retrying a write whose native status or active case could not be confirmed.

## Assign loads to a batch of members

Pass a beam sequence to `AddMemberLoad(lc, beams, ml)` to append one shared definition to those members. The method captures the selection and writes once with distinct beam IDs in first-seen order.

Pass the typed results of `GetMemberLoadsGroupedByLoadCase` to `AddMemberLoadsFromGroupsByLoadCase(grouped)` to append all the groups. Use a target model with matching case numbers, case families and analytical beam IDs. The method validates the definitions and case inventories before writing, then processes cases and groups in order. Repeated assignments across groups are preserved. Inspect the model before retrying after a failure because previous writes can persist.

## Assign grouped joint loads

Pass the typed results of `GetNodalLoadsGroupedByLoadCase` to `AddNodalLoadsFromGroupsByLoadCase(grouped)`. Use compatible input units and matching case families, case numbers and node IDs in the target model. The method validates all groups before the first write and appends each group in order. A write failure can leave earlier groups applied. Check the model before retrying.

## Append a repeat load

Call `wrapper.Load.AddRepeatLoadsTo(targetPrimaryCaseId, factorsByPrimaryCaseId)` with the previously defined primary case numbers and their dimensionless factors. The adapter validates the case inventory, activates the target, sends aligned ID and factor arrays and verifies the native success code. This operation appends a repeat load to the existing target. Saving and analysis are separate operations. [Bentley repeat-load workflow](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0041763).

## Assign reference loads to a primary case

Call `AddReferenceLoadsTo(loadCaseId, loadCaseNumberFactorPairs)` with a primary case number and a dictionary keyed by reference load definition number. Each value is that definition's scale factor. The method verifies each definition, activates the primary case and adds one reference load item. [Bentley reference load application](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.1/Help/en/topics/User_Interface/r-stpst-dbox_Create_New_Load_Items15_Repeat_Load.html).

## Populate and group load assignments

Use `PopulateMemberLoads(beams, cases)` to replace each beam's managed load items with the six supported member families. Use `PopulateNodalLoads(nodes, cases)` to replace each node's managed force and moment assignments. Both return an eager collection containing the supplied entity references in input order. They update list contents in place after all reads succeed. Passing an empty case selection clears the selected managed lists without contacting OpenSTAAD. Use the per-family member methods when you want to append one family.

Use `GetMemberLoadsGroupedByLoadCase` or `GetNodalLoadsGroupedByLoadCase` to refresh the same managed lists and also obtain case groups. Each case group contains a load definition and the entities sharing it. A repeated identical load on an entity produces an additional group, preserving the number of assignments. Matching uses exact native values and the case number and family. The representative load also belongs to one entity's managed list.

```csharp
var cases = new[] { wrapper.Load.GetPrimaryLoadCaseFromId(7) };
var nodes = new[] { new StaadPro.Interop.Core.Entities.Node { Id = 11 } };
var groups = wrapper.Load.GetNodalLoadsGroupedByLoadCase(nodes, cases);
foreach (var loadCase in groups)
    foreach (var group in loadCase.Groups)
        Console.WriteLine($"{loadCase.LoadCase.Id}: {group.Load.Forces.Fy} at {group.Entities.Count} nodes");
```

`GetRepeatLoadCases()` finds primary cases with a positive count of reported `REPEAT LOAD` commands. It returns detached metadata classified as `LoadCaseType.RepeatLoad`. Use the underlying primary case when activating the case for assignment reads. The scan leaves the last inspected primary case active. OpenSTAAD also documents zero as a general error, so a zero count cannot establish that a case lacks repeat loads. [Bentley repeat-load specification](https://prd-aws-docs.bentley.com/LiveContent/web/STAAD.Pro-v2026.0.1/Help/en/topics/Commands_TechRef/r-stpst_Repeat_Load_Specification.html).

## Populate distributed member loads

Call `PopulateMemberLinearVaryingLoads(forBeams, fromLoadCases)` for linear and triangular assignments or `PopulateMemberTrapezoidalLoads(forBeams, fromLoadCases)` for trapezoidal assignments. Both accept beams with positive analytical member numbers and existing primary or reference cases. The records preserve the direction and signed intensities reported by OpenSTAAD. Trapezoidal records also preserve both span distances, including any zero markers.

Call `PopulateMemberUniformlyDistributedLoads(forBeams, fromLoadCases)` for uniform forces or `PopulateMemberUniformMoments(forBeams, fromLoadCases)` for uniform moments. These records preserve direction, span distances, any zero end marker, and signed shear-center eccentricity. Force intensity is force per unit length. Moment intensity is moment per unit length.

Each call appends to the original `Beam.MemberLoadItems` lists after reading all requested beam and case pairs. The new records retain the supplied case objects and native assignment order. Existing items stay in place if the batch succeeds or a read fails.

## C# example

~~~csharp
var load = wrapper.Load;
var references = load.GetReferenceLoadCasesFromIds(new[] { 7, 3, 7 });
Console.WriteLine(references.Count); // three independent records, including repeated ID 7

var combination = load.GetLoadCombinationCaseFromId(201);
Console.WriteLine(combination.Title + ": " + combination.Type); // None

var requested = load.GetLoadCombinationCasesFromIds(new[] { 201, 301, 201 });
foreach (var item in requested)
    Console.WriteLine(item.Id + ": " + item.Title); // two unique combinations

foreach (var item in load.GetAllLoadCombinationCases())
    Console.WriteLine(item.Id);

var primary = load.GetAllLoadCasesOfType(); // defaults to PrimaryLoad
var referenceFamily = load.GetAllLoadCasesOfType(
    StaadPro.Interop.Core.Enums.LoadCaseType.ReferenceLoad);
Console.WriteLine(System.Linq.Enumerable.Count(primary) + " / " +
    System.Linq.Enumerable.Count(referenceFamily));

var found = load.GetLoadCase(7, StaadPro.Interop.Core.Enums.LoadCaseType.PrimaryLoad);
if (found != null) Console.WriteLine(found.Title);
var ranged = load.GetLoadCases(1, int.MaxValue, StaadPro.Interop.Core.Enums.LoadCaseType.PrimaryLoad);
var filtered = load.GetLoadCasesFromIds(new[] { 7, 3, 7 }, StaadPro.Interop.Core.Enums.LoadCaseType.PrimaryLoad);
var listed = load.GetLoadCasesOfType(StaadPro.Interop.Core.Enums.LoadCaseType.ReferenceLoad);
Console.WriteLine(System.Linq.Enumerable.Count(ranged) + System.Linq.Enumerable.Count(filtered) + listed.Count);
foreach (int id in load.GetEnvelopeIds()) Console.WriteLine("Envelope " + id);

var currentCase = load.GetPrimaryLoadCaseFromId(7);
load.SetLoadCaseActive(currentCase);
foreach (var assignment in load.GetNodalLoads(currentCase, nId: 11))
    Console.WriteLine(assignment.Forces.Fy);

foreach (var force in load.GetMemberConcentratedLoads(currentCase, mId: 13))
    Console.WriteLine($"{force.Direction} {force.Magnitude} at {force.Position}, offset {force.Eccentricity}");

var referenceCase = load.GetReferenceLoadCaseFromId(17);
foreach (var moment in load.GetMemberConcentratedMoments(referenceCase, mId: 13))
    Console.WriteLine($"{moment.Direction} {moment.Magnitude} at {moment.Position}, offset {moment.Eccentricity}");

foreach (var varying in load.GetMemberLinearVaryingLoads(currentCase, mId: 13))
    Console.WriteLine($"{varying.Direction} {varying.WStart}, {varying.WMiddle}, {varying.WEnd}");

foreach (var trapezoidal in load.GetMemberTrapezoidalLoads(referenceCase, mId: 13))
    Console.WriteLine($"{trapezoidal.Direction} {trapezoidal.WStart} at {trapezoidal.SPosition}, {trapezoidal.WEnd} at {trapezoidal.EPosition}");

foreach (var force in load.GetMemberUniformlyDistributedLoads(currentCase, mId: 13))
    Console.WriteLine($"{force.Direction} {force.Magnitude} from {force.SPosition} to {force.EPosition}, offset {force.Eccentricity}");

foreach (var distributedMoment in load.GetMemberUniformMoments(referenceCase, mId: 13))
    Console.WriteLine($"{distributedMoment.Direction} {distributedMoment.Magnitude} from {distributedMoment.SPosition} to {distributedMoment.EPosition}, offset {distributedMoment.Eccentricity}");

var beam = new StaadPro.Interop.Core.Entities.Beam { Id = 13 };
var selectedBeams = new[] { beam };
var selectedCases = new[] { currentCase, referenceCase };
load.PopulateMemberConcentratedLoads(selectedBeams, selectedCases);
load.PopulateMemberConcentratedMoments(selectedBeams, selectedCases);
load.PopulateMemberLinearVaryingLoads(selectedBeams, selectedCases);
load.PopulateMemberTrapezoidalLoads(selectedBeams, selectedCases);
load.PopulateMemberUniformlyDistributedLoads(selectedBeams, selectedCases);
load.PopulateMemberUniformMoments(selectedBeams, selectedCases);
Console.WriteLine(beam.MemberLoadItems.Count);
~~~

## Lifetime, failures and validation limits

Each call runs on the constructing COM thread under one current Load lease spanning enumeration, input validation, inventory/membership checks, dispatch and output qualification. Disposed wrappers, stale adapters retained after refresh, manually constructed noncurrent adapters, other threads and reentrant Root/Load/Output/refresh/disposal calls are rejected before native work. Reacquire `wrapper.Load` after `RefreshComObjects()`.

The guard cannot coordinate raw native access, other wrappers or the STAAD.Pro UI. Coordinate shared-session edits. Synchronous calls can block. Native errors retain their original exceptions/HRESULTs, with no retry or fallback instance. The metadata methods only observe the session. Case activation and assignment reads change its active case.

Offline tests and the installed-package consumer verify Boolean/count separation, malformed inventories, membership, ordered references versus deduplicated combinations, independent records, exact signatures/defaults, expanded matching XML and examples. The installed 2024/2025/2026 help declares matching combination count/number signatures, but this is not native runtime or engineering qualification. No live metadata retrieval or model mutation was performed for this increment.

Envelope classification/membership and ordinary combination coefficients are covered by the [load definitions guide](Load-Definitions.md).

## Prescribe an enforced support displacement

Call `wrapper.Load.AddDisplacementToEnforcedSupport(11, 17, GlobalAxis.X, -0.002)` to add a prescribed global X translation at node 11 in existing primary case 17. Use the active model's input length units and a node with an Enforced or Enforced But support. For Enforced But, the chosen translation must be enforced.

The adapter verifies the support and primary-case inventory and checks the active case before and after assignment. The target remains active after activation. Inspect the active model before retrying after a dispatch or verification failure. Save and analyze separately. [Bentley support displacement specification](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v20/en/STD_SUPPORT_DISPLACEMENT.html).

## Assign self-weight to selected entities

The overload `AddSelfweightInXYZTo(17, new[] { 101, 102 }, nThreads: 4)` targets an existing primary case. It accepts a positive thread count for compatibility and submits one selected-entity call on the owning COM thread. A null or empty selection leaves the active case alone.

Use `AddSelfweightInXYZTo(17, LoadCaseType.PrimaryLoad, new[] { 101, 102 })` to assign self-weight along global Y with factor −1 to the selected analytical entities. Use `LoadCaseType.ReferenceLoad` for a reference case and `SelfWeightDirection` to select a different global axis. The multiplier is dimensionless. Supply positive beam, plate or solid numbers that OpenSTAAD accepts in the current model. [Bentley OpenSTAAD notes](https://docs.bentley.com/LiveContent/web/STAAD.Pro_2024_ReadMe_EN/topics/ReadMe/c-stpst_Revision_History_240000.html).

The adapter validates the selection before activating the existing case and confirms the native assignment. An empty selection leaves the active case alone. A nonempty assignment leaves the selected case active after activation. Save separately and inspect the model before retrying after a dispatched failure.

## Assign a uniform temperature change

Use `AddAxialThermalGradientTo(17, new[] { 101, 102 }, -12.5)` to apply a signed uniform temperature change in primary case 17. The `ILoadCase` overload uses the record's primary or reference case family. Supply the temperature change in units consistent with the material's thermal expansion coefficient. The two transverse temperature differences are zero. [Bentley temperature-load specification](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v17/en/STD_TEMPERATURE_LOAD.html).

The adapter validates and snapshots selected beam or plate numbers before activation, then sends one native assignment. An empty selection leaves the active case alone. Inspect the model before retrying after a failed dispatched call and save explicitly.

The overload `AddAxialThermalGradientTo(17, new[] { 101, 102 }, -12.5, nThreads: 4)` keeps the thread-count signature. Any positive count sends one native assignment on the owning COM thread.

## Assign support settlement to one node

Call `AddSupportSettlement` with a primary or reference case, a positive analytical node number and a `SettlementDirection`. For a translation using native metre units, supply the settlement in millimetres. The adapter sends the value divided by 1,000, so a settlement of −2.5 mm sends −0.0025. The rotation direction codes retain the same scaling. OpenSTAAD decides whether the support and native version accept the selected direction.

~~~csharp
var settlementCase = new StaadPro.Interop.Core.Entities.LoadCase(17, "Settlement", LoadCaseType.PrimaryLoad);
wrapper.Load.AddSupportSettlement(settlementCase, nodeId: 11, direction: SettlementDirection.Fy, mmSettlement: -2.5);
~~~

The adapter qualifies and activates the requested case, verifies one native write and checks that the requested case is still active. Save separately. Inspect the model before retrying a dispatched failure. [Bentley support displacement specification](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v20/en/STD_SUPPORT_DISPLACEMENT.html).

## Assign support settlement to a node selection

Use the node-record overload when you already have an `IEnumerable<Node>`. It reads each ID once and validates the full selection before activating the case. Pass the IDs directly when node records are unavailable.

Pass a `Node` to apply the displacement at the record's ID. Pass `IEnumerable<int>` to apply the same displacement at each selected node in one native call. Both overloads use the load case's primary or reference family and the same settlement scale as the single-number overload.

~~~csharp
var settlementCase = new StaadPro.Interop.Core.Entities.LoadCase(17, "Settlement", LoadCaseType.PrimaryLoad);
var supportedNode = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
wrapper.Load.AddSupportSettlement(settlementCase, node: supportedNode, direction: SettlementDirection.Fy, mmSettlement: -2.5);
wrapper.Load.AddSupportSettlement(settlementCase, nodeIds: new[] { 19, 23 }, direction: SettlementDirection.Fy, mmSettlement: -2.5);
wrapper.Load.AddSupportSettlement(settlementCase, nodes: new[] { supportedNode, new Node { Id = 23 } }, direction: SettlementDirection.Fy, mmSettlement: -2.5);
~~~

The adapter snapshots the ID sequence once and preserves its order and repetitions. Supply positive analytical node numbers with supports eligible for the selected direction. An empty sequence leaves the active case alone. For native metre units, −2.5 mm again sends −0.0025. [Single-node scale and native direction details](#assign-support-settlement-to-one-node).
