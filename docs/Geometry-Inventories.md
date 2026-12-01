# Geometry inventories and node coordinates

The five queries below cover model-wide inventories and direct coordinate lookup. [Selected nodes and supplied-node lookup](Geometry-Node-Selection.md). Call them on the same COM thread that acquired the wrapper. Reacquire the adapter after `RefreshComObjects()`.

| Method | Scope | Native calls |
| --- | --- | --- |
| `GetAllBeamsList()` | Analytical member IDs | `GetMemberCount`, `GetBeamList` |
| `GetAllNodesList()` | Node IDs | `GetNodeCount`, `GetNodeList` |
| `GetAllPlatesList()` | Plate element IDs | `GetPlateCount`, `GetPlateList` |
| `GetAllSolidsList()` | Solid element IDs | `GetSolidCount`, `GetSolidList` |
| `GetNode(int nId)` | One detached node with global XYZ | `GetNodeCoordinates` |

The four lists read the entire model and preserve the native order. Each call returns its own eager ID snapshot, so re-enumerating it makes no extra COM calls. A valid zero count returns an empty sequence. Positive counts up to 1,000,000 must match the length of a one-dimensional Int32 output array with unique positive IDs. The limit bounds allocation and covers Bentley’s published model counts. [Bentley model size limits](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0112809).

After a positive list read, Core checks the count again. A changed count or malformed list throws `InvalidOperationException` without returning a partial result. Two separate native calls can still observe different model states if an external edit leaves the count unchanged. Coordinate model edits through the owner thread.

`GetNode` reads a positive ID directly and requires three finite Double outputs. The returned `Node` uses the global coordinates and length units supplied by OpenSTAAD. Zero returns `null` without native dispatch, and negative IDs throw `ArgumentOutOfRangeException`. Edits to the detached `Node` affect its managed values only. Native failures preserve their original exception.

~~~csharp
foreach (int id in wrapper.Geometry.GetAllNodesList())
{
    var node = wrapper.Geometry.GetNode(id);
    Console.WriteLine($"{node.Id}: ({node.X}, {node.Y}, {node.Z})");
}
~~~

## Generic model and ID queries

Choose exactly `Node`, `Beam` or `Plate` as `T`. Other types throw `NotSupportedException` before native dispatch. All five methods return sets with unspecified iteration order.

| Method | Reads |
| --- | --- |
| `GetAllEntitiesIdsAsync<T>()` | The full ID inventory for the requested family, with no incidence or coordinate reads. |
| `GetAllEntities<T>(int nThreads)` and `GetAllEntitiesAsync<T>(int nThreads)` | The full inventory and detached entities, including entities outside the current selection. |
| `GetEntities<T>(IEnumerable<int> entitiesIds, int nThreads)` and `GetEntitiesAsync<T>(IEnumerable<int> entitiesIds, int nThreads)` | Detached entities for the supplied IDs, without an inventory or selection lookup. |

The ID-filtered overloads enumerate up to 1,000,000 input IDs once. They validate the complete request before performing native work and dispatch each positive ID only once. Zero contributes one `null` entry for nodes or beams. Negative IDs and zero plate IDs fail. Empty requests return empty sets without native reads.

Hydration reads node coordinates in the length units supplied by OpenSTAAD. For beams and plates, the call qualifies incidence before reading coordinates and shares one detached node per incident ID across the result. It preserves native endpoint and corner order, including the null fourth slot for a plate whose native D value is zero. Member beta angles and other metadata retain their defaults. Failed reads yield no partial set.

Use the wrapper's owning COM thread. All validation and reads finish before the task is returned. Await the task to observe validation, binding and native errors. `nThreads` accepts 1 through 512 for compatibility. Core reads sequentially on the owning thread. Native count changes at the ID-list step fail the read, and external model edits can still affect later native observations.

~~~csharp
var geometry = wrapper.Geometry;
var beamIds = geometry.GetAllEntitiesIdsAsync<Beam>().GetAwaiter().GetResult();
Console.WriteLine($"Model members: {beamIds.Count}");

var beams = geometry.GetEntitiesAsync<Beam>(
    entitiesIds: new[] { 42, 43, 42 }, nThreads: 1).GetAwaiter().GetResult();
foreach (var beam in beams)
    Console.WriteLine($"{beam.Id}: {beam.StartNode.Id} to {beam.EndNode.Id}");

var plates = geometry.GetAllEntities<Plate>(nThreads: 1);
Console.WriteLine($"Model plates: {plates.Count}");
~~~

## Supplied-node hydration and inventory tasks

`GetAllEntitiesIds<T>()` returns the full ID set for `Node`, `Beam` or `Plate`. The set has no ordering contract. `GetAllBeamsListAsync()` and `GetAllNodesListAsync()`, together with `GetAllPlatesListAsync()` and `GetAllSolidsListAsync()`, return detached Int32 arrays in native order. The inventory tasks settle on the wrapper's owning COM thread and fault on invalid native output or a binding failure.

Pass `allNodes` to `GetAllEntities<T>` to hydrate a model-wide inventory or to `GetEntities<T>` to hydrate explicit IDs. Each ID uses the first matching node reference. Node lookups return the supplied references with their stored coordinates. Missing node IDs add one `null` entry to the set. Beam and plate lookups qualify native incidence and leave unmatched endpoints or corners `null`. The supplied-node overloads make no native coordinate reads.

Explicit node requests match exact managed IDs, including zero and negative IDs. For explicit beam requests, zero contributes one `null` entry and negative IDs fail. Explicit plate IDs must be positive. The reader captures at most 1,000,000 requested IDs before dispatch and keeps one occurrence of each ID. It enumerates the node sequence at most once and stops after all required IDs match. Empty requests skip the node sequence. `nThreads` accepts 1 through 512 for compatibility. Use the wrapper's owning COM thread.

~~~csharp
var geometry = wrapper.Geometry;
var plateIds = geometry.GetAllEntitiesIds<Plate>();
var orderedBeams = geometry.GetAllBeamsListAsync().GetAwaiter().GetResult();
var orderedNodes = geometry.GetAllNodesListAsync().GetAwaiter().GetResult();
Console.WriteLine($"Plates: {plateIds.Count}, members: {orderedBeams.Length}, nodes: {orderedNodes.Length}");

var known = new[] { new Node(11, 0, 0, 0), new Node(12, 2, 0, 0) };
var beams = geometry.GetAllEntities<Beam>(allNodes: known, nThreads: 1);
var nodes = geometry.GetEntities<Node>(entitiesIds: new[] { 11, 12, 99 }, allNodes: known, nThreads: 1);
foreach (var node in nodes) Console.WriteLine(node?.Id);
Console.WriteLine(beams.Count);
~~~

Custom implementations of `IOSGeometry` must implement the five new methods when upgrading to this preview. `wrapper.Geometry` already provides them.

The installed consumer verifies the managed array and coordinate contracts with COM-shaped fixtures. Live STAAD.Pro compatibility remains build-specific. Bentley documents a VB.NET limitation for these list methods in STAAD.Pro 2025.0.1. [Bentley STAAD.Pro known issues](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.1/ReadMe/en/topics/ReadMe/r-stpst_SPRO_Known_Issues.html).
