# Selected beam and plate entities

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

Custom `IOSGeometry` implementations need to supply the five methods when upgrading. Installed-package checks exercise native-shaped fixtures. Live compatibility depends on the connected STAAD.Pro build.
