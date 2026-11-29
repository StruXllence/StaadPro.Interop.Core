# Selected nodes, beams and plates

Use `wrapper.Geometry` on the thread that constructed the wrapper. Each query runs under one operation against the current Geometry adapter. Reacquire the adapter after `RefreshComObjects()`.

| Method | Result |
| --- | --- |
| `GetSelectedBeamsExt()` | Selected analytical beams with native start and end coordinates. |
| `GetSelectedBeamsExt(IEnumerable<Node> fromModelNodes)` | Selected beams with endpoints matched to supplied node objects. |
| `GetSelectedPlatesExt()` | Selected plate elements with native A/B/C/D corner coordinates. |
| `GetSelectedPlatesExt(IEnumerable<Node> fromModelNodes)` | Selected plates with corners matched to supplied node objects. |
| `GetBeam(int bId, IEnumerable<Beam> fromModelNodes)` | The first supplied beam with the requested ID or `null`. This lookup makes no native calls. |

The selection methods read the current selected IDs through the validated [beam and plate ID queries](Geometry-Beam-Plate-Selection.md) and return eager sets with unspecified iteration order. An empty selection yields an empty set. Beam ends follow native start-to-end order. Plate corners follow native A/B/C/D order, with a zero D represented by `null`. A repeated D shares the earlier node reference.

The parameterless overloads read qualified incidence and finite global XYZ values in the length units reported by OpenSTAAD. Each distinct node ID is read once per call. Entities that share a node ID also share that detached node object in the returned set. Beta angle and design metadata are left at their defaults on newly created beams. Native status failures or malformed incidence and coordinate outputs abort the query. Coordinate access with the STAAD automation thread because external model or selection changes can affect the observations.

The supplied-node overloads read incidence first and scan the sequence at most once. Each incident ID uses the first matching supplied object. Unmatched slots remain `null`, and the query makes no native coordinate reads. The supplied-beam `GetBeam` overload returns the original object, including any metadata it carries. A zero ID returns `null` without enumerating, and a negative ID throws `ArgumentOutOfRangeException`.

A bare `null` is ambiguous for the two-argument `GetBeam` and one-argument `GetSelectedBeamsExt` overloads. Use a typed sequence. To select between the `GetSelectedBeamsExt` overloads by name, use `fromModelNodes` or `fromModelBeams`.

~~~csharp
var beams = wrapper.Geometry.GetSelectedBeamsExt();
foreach (var item in beams)
{
    var sameBeam = wrapper.Geometry.GetBeam(item.Id, beams);
    if (sameBeam != null) Console.WriteLine(sameBeam.StartNode.Id);
}

var suppliedNodes = wrapper.Geometry.GetPlateIncidence(12);
foreach (var plate in wrapper.Geometry.GetSelectedPlatesExt(suppliedNodes))
    Console.WriteLine($"Plate {plate.Id}, first corner {plate.A?.Id}");
~~~

## Generic selection

All five methods use `where T : class, IEntity` and accept the exact entity types `Node`, `Beam` and `Plate`. Other types, including `IEntity` itself or a derived type, fail with `NotSupportedException` before native dispatch.

| Method | Result |
| --- | --- |
| `GetSelectedEntitiesIds<T>()` | Validated selected IDs as a `HashSet<int>`. |
| `GetSelectedEntities<T>()` | Selected entities populated with finite global coordinates in native length units. |
| `GetSelectedEntities<T>(IEnumerable<Node> fromModelNodes)` | Selected entities matched to supplied node references. |
| `GetSelectedEntitiesIdsAsync<T>()` | A completed or faulted task for the same selected ID set. |
| `GetSelectedEntitiesAsync<T>(int nThreads)` | A completed or faulted task for the same native-coordinate entity set. |

Each call returns an eager set with unspecified iteration order. An empty selection yields an empty set. The supplied-node query requires a non-null sequence, enumerates it at most once and keeps the first matching reference for each ID. It reads no native coordinates. A missing selected node contributes one `null` entry for `Node` queries. A missing member endpoint or plate corner leaves that slot `null`.

Call both task-returning queries on the wrapper's owning COM thread. Validation and any native reads finish before the task is returned. The entity task accepts `nThreads` from 1 through 512 for source compatibility and always reads sequentially on that thread. Invalid values fault the task with `ArgumentOutOfRangeException`. Validation, binding and native errors in either task overload are visible when observing the returned task.

~~~csharp
var beamIds = wrapper.Geometry.GetSelectedEntitiesIds<Beam>();
var selectedBeams = wrapper.Geometry.GetSelectedEntities<Beam>();
Console.WriteLine($"{beamIds.Count} member IDs and {selectedBeams.Count} members");

var modelNodes = new[] { new Node(11, 1.25, 0, 0), new Node(12, 2.5, 0, 0) };
foreach (var plate in wrapper.Geometry.GetSelectedEntities<Plate>(modelNodes))
    Console.WriteLine($"Plate {plate.Id}, supplied first corner {plate.A?.Id}");

var plateIds = wrapper.Geometry.GetSelectedEntitiesIdsAsync<Plate>().GetAwaiter().GetResult();
var plates = wrapper.Geometry.GetSelectedEntitiesAsync<Plate>(nThreads: 1).GetAwaiter().GetResult();
Console.WriteLine($"{plateIds.Count} plate IDs and {plates.Count} hydrated plates");
~~~

Custom `IOSGeometry` implementations need to implement the five generic methods when upgrading to this preview. Installed-package checks exercise native-shaped fixtures. Live compatibility depends on the connected STAAD.Pro build.
