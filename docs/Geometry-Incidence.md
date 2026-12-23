# Member and plate incidence

Use `wrapper.Geometry` on the thread that constructed the wrapper. Reacquire the adapter after `RefreshComObjects()`. Incidence is the set of node IDs that defines how a member or plate connects to the model.

| Method | Result |
| --- | --- |
| `GetBeam(int beamNumber)` | A detached analytical beam with start and end nodes in native order. Zero returns `null` without a native call. |
| `GetBeam(int bId, IEnumerable<Node> fromModelNodes)` | A detached analytical beam whose endpoints reference supplied nodes. Zero returns `null` without a native call. |
| `GetPlate(int pId)` | A detached plate with A, B, C and optional D from native incidence and coordinates. |
| `GetPlate(int pId, IEnumerable<Node> fromModelNodes)` | A detached plate whose corner properties reference supplied nodes matched by ID. |
| `GetPlateIncidence(int pId)` | An eager snapshot of distinct nodes in native A/B/C/D order. |

The member query preserves start and end order and requires two distinct positive IDs. The plate queries require a positive plate number and distinct positive A, B and C IDs. The wrapper treats a written zero D as an absent corner. For a repeated positive D, `GetPlate` preserves the incidence slot and `GetPlateIncidence` returns the ID once. Bentley defines triangle connectivity with three nodes. [Bentley plate and shell incidence specification](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.0/Help/en/topics/Commands_TechRef/r-stpst_Plate_and_Shell_Element_Incidence_Specification.html).

The native readers require an integral success code of zero and validate the incidence outputs before resolving coordinates. A native failure or malformed output fails the query. Native coordinate reads use global XYZ in the length units supplied by OpenSTAAD and require three finite values. Each distinct incident node is read once per query. Beam hydration resolves endpoints only. Beta angle and utilization remain at their default values.

The supplied-node overloads take the first caller-supplied reference for each incident ID and leave missing endpoints or corners `null`. They read native incidence and use the supplied coordinates as-is. Edits to returned metadata affect managed objects only. The methods observe current connectivity and do not save or modify the model.

~~~csharp
var beam = wrapper.Geometry.GetBeam(7);
Console.WriteLine(beam.StartNode.Id);

var plateNodes = wrapper.Geometry.GetPlateIncidence(12);
foreach (var node in plateNodes)
    Console.WriteLine($"Node {node.Id} at ({node.X}, {node.Y}, {node.Z})");

var plate = wrapper.Geometry.GetPlate(12, plateNodes);
Console.WriteLine(plate.A?.Id);
~~~

Custom `IOSGeometry` implementations need to supply the five new methods when upgrading. The package verifies its contracts with native-shaped fixtures. Live incidence, coordinate units and COM marshaling remain build-specific.

## Beam and plate connectivity

Beam queries use `GetBeamsConnectedAtNode(Node)` or its `nThreads` overload. Both scan the qualified analytical member inventory on the owning COM thread, keep native order, and hydrate only matching endpoint coordinates. The hint accepts 1 through 512. All COM reads are serial.

`SegregateBeamsByConnectivity`, `SegregateMembersByConnectivity` and `SegregatePlatesByConnectivity` group supplied objects transitively without accessing STAAD. Beam chains are ordered end to end using positive endpoint IDs. Member grouping uses endpoints by default, with an option to include interior nodes. Plate grouping requires an edge that is consecutive on both loops by default. The corner mode accepts one shared corner. For members and plates, matching nodes use a positive ID and a coordinate tolerance of 1e-6 in the supplied length units.

### Plates connected at a node

Pass a positive node ID or a node to find incident plates in the active model. The reader checks the native plate inventory and incidence, then reads coordinates only for matching plates. Results retain native order. Shared node IDs reuse one detached node record per query.

For repeated checks against an existing plate collection, supply a positive ID or a `Node` and the collection. The filter scans up to 1,000,000 entries once. It matches any incidence slot by node ID, skips null entries and keeps duplicate occurrences and original plate references in input order.

The four `GetPlatesConnectedAtNodeAsync` overloads mirror those choices. Model reads run on the wrapper's owning COM thread and can block during invocation. Supplied-collection scans make no COM calls and can run on the thread that owns the supplied data. Each method returns a task that has already completed or faulted. Awaiting rethrows the original error.

~~~csharp
var geometry = wrapper.Geometry;
var node = new StaadPro.Interop.Core.Entities.Node { Id = 12 };
var incident = geometry.GetBeamsConnectedAtNode(node, 2);
foreach (var group in geometry.SegregateBeamsByConnectivity(incident))
    Console.WriteLine(group.Count());

var connected = await geometry.GetPlatesConnectedAtNodeAsync(11);
foreach (var item in connected) Console.WriteLine(item.Id);

// Reuse the first snapshot when examining a second node in the same selection.
var secondNode = new StaadPro.Interop.Core.Entities.Node { Id = 12 };
var alsoAtSecondNode = await geometry.GetPlatesConnectedAtNodeAsync(secondNode, connected);
foreach (var item in alsoAtSecondNode) Console.WriteLine(item.Id);

var physical = geometry.IdentifyPhysicalMembers(incident);
foreach (var group in geometry.GroupPhysicalMembersByPlanAngle(physical.Members))
    Console.WriteLine(group.PlanAngleInDegrees);
Console.WriteLine(geometry.GetGlobalVerticalAxis());
Console.WriteLine(geometry.GetParametricSurfaceCount());
~~~

## Physical-member and model queries

`IdentifyPhysicalMembers` uses the supplied analytical beams. A join requires two uniquely matching opposite directions at the same node within the angular tolerance. This keeps crossing runs independent and leaves an ambiguous or overlapping join split. Member IDs start at one and are local to the result. Each accepted beam appears once. Supply consistent finite endpoint coordinates and positive IDs.

`GroupPhysicalMembersByPlanAngle` measures in the XZ plane from +X toward +Z and folds opposite directions into [0, 180). It groups by the first representative angle within tolerance, including across 0/180. A direction with no XZ projection retains the source convention of zero degrees. Both grouping methods use supplied data without a COM call.

`IsZUp` and `GetGlobalVerticalAxis` observe the current Y-up or Z-up model convention. `GetParametricSurfaceCount` reads the number of surface definitions. Call these three queries on the owning COM thread. [STAAD.Pro model orientation](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.1/User%20Manual/en/STAAD.Pro%20User%20Manual.pdf#page=50) and [Bentley parametric surface count notes](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Readme-v16/en/GUID-5E0D4144-D30A-490D-B6E7-7B136DDA6324.html).

## Parametric surface mutations

Use `DefineParametricSurface` with existing planar boundary nodes. Supply them in boundary order without a duplicate closing node. The simplest overload uses the first three IDs to establish local axes. Use the explicit-axis overloads when the first three nodes do not establish suitable axes. The wrapper checks IDs against the active node inventory, and OpenSTAAD evaluates the geometry.

Both `AddDensityPointToSurface` overloads pass global coordinates in native length units. A node argument supplies coordinates only. Put each point in the surface interior, away from edges. With an applicable mesh mode, larger density values refine the mesh around the point. Each call returns a zero-based index or -1 on native rejection. [Bentley density-point guidance](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v20/en/std_dlg_Parametric_Models.html#limitations).

`AddDensityLineToSurface` accepts two node coordinates or two explicit global coordinate triples. It forwards the start and end densities and the line division count in that order. `AddPolygonalRegionToSurface` accepts ordered vertices or parallel X, Y and Z arrays. Use `RegionType.Region` to refine the mesh and `RegionType.Opening` to leave an opening. The default overload supplies one density and one edge division per vertex, each set to 1. The explicit forms require one density and one edge-division value for each vertex in the supplied boundary order.

Use the model's native length units. Supply a simple polygon entirely inside the surface and keep density lines clear of crossings. OpenSTAAD decides whether the geometry is suitable. These operations return a zero-based index, with -1 reporting rejection. [Bentley parametric mesh model reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.1/Help/en/topics/Commands_TechRef/r-stpst_Parametric_Mesh_Models.html).

~~~csharp
var geometry = wrapper.Geometry;
var start = new Node(1, 0, 1);
var end = new Node(2, 0, 2);
int lineIndex = geometry.AddDensityLineToSurface(0, start, end, 2, 3, 4);
var boundary = new[] { new Node(3, 0, 3), new Node(4, 0, 3), new Node(3, 0, 4) };
int openingIndex = geometry.AddPolygonalRegionToSurface(0, boundary, RegionType.Opening);
Console.WriteLine((lineIndex, openingIndex));
~~~

`AddCircularRegionToSurface` provides three routes. Use the coordinates-and-radius overload for a native circular area. Use ordered coordinates to represent an existing polygonal boundary, or pass a center node and a division count to generate an XZ polygon at the center's Y. That overload returns the region index and last virtual boundary node number. It does not create analytical nodes.

`CreateAnnularParametricSurface` uses existing outer node IDs and the inner boundary's global coordinates. It defines the surface and adds the inner opening before returning the surface index. If the opening fails, the exception reports the index of the created surface. Inspect that definition before retrying.

`SlotDofRestraint.Spring(2500.0)` creates an immutable elastic restraint value for one degree of freedom. Supply a finite positive stiffness in the units for that degree. `SlotDofRestraint.Fixed` and `SlotDofRestraint.Released` provide the ordinary alternatives.

The generated `CreateSolidCircularParametricSurface` and `CreateAnnularParametricSurface` overloads create analytical nodes in the global XZ plane at the center's Y. They check that the requested sequential IDs are free, submit one bulk node creation, and verify all IDs are present before defining a surface. The solid workflows add a center density point and register the definition. The annular workflows add a polygonal opening. Merge and save remain separate. Earlier native changes can remain if a later stage is rejected.

`SlotBaseRestraints.GuidedPin` returns a detached six-degree restraint. The selected global translation and all rotations are released. The other two translations remain fixed.

Use the annular overload that takes a generated outer ring and supplied `openingNodes` when the opening is already described by coordinates. Only the outer ring creates analytical nodes. The result returns the generated outer boundary and reports an empty generated-opening list.

Use the ID returned by OpenSTAAD when the surface was defined, including zero for the first definition. Choose `AddParametricSurfaceToModel` to add the definition and `CommitParametricSurfaceMesh` to merge the mesh at a separate time. `AddAndCommitParametricSurfaceToModel` completes both in sequence and returns `AdditionRejected`, `MeshCommitRejected` or `Committed`. A rejected commit can leave the definition added. `RemoveParametricSurfaceMesh` removes a merged mesh while retaining the definition. Use the owning COM thread and inspect model state before retrying a failed mutation. [Bentley parametric model workflow](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v20/en/GUID-902A79C2-02AD-15E1-1603-09173F13E4C5.html).

`GuidedSupportCommands.FormatGuidedPin(17, GlobalAxis.X)` returns `17 FIXED BUT FX MX MY MZ` for use below a `SUPPORTS` header. The pin slides on X, restrains Y and Z, and releases all rotations. This managed formatter can run without a STAAD session. Check model stability before analysis.

## Create individual analytical entities

`CreateNode` takes a detached node with a free positive number and finite global coordinates in native model units. `CreateBeam` and `CreatePlate` take IDs of existing nodes in incidence order. Use three distinct corners with an omitted fourth for triangles or four distinct corners for quadrilaterals. Member and element numbers must be free across beams, plates and solids. The creation calls return the current adapter after native read-back confirms the ID and, for beams and plates, the requested incidence. [Bentley plate and shell incidence reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v2024/en/topics/Commands_TechRef/r-stpst_Plate_and_Shell_Element_Incidence_Specification.html).

## Create analytical entities in batches

Pass a sequence to `wrapper.Geometry.CreateMultipleNodes(nodes)` to create nodes from an array, a list or a generated sequence. The adapter captures the nodes once in input order, requires distinct positive IDs and finite coordinates, then checks the IDs reported by OpenSTAAD. The existing two-argument `HashSet<Node>` overload still accepts its thread-count argument.

Use `AddNode` to let OpenSTAAD choose the node number from finite global coordinates. A positive ID is confirmed against the native inventory. Zero reports native success without a number, and -2004 reports rejection.

`CreateMultipleNodes`, `CreateMultipleBeams` and `CreateMultiplePlates` each take a set with caller-assigned IDs. Validate coordinates or incidence for the complete batch, then submit it on the owning COM thread. The `nThreads` argument accepts 1 through 512 for source compatibility. Each nonempty batch dispatches once and verifies IDs afterward. The beam and plate methods also verify ordered incidence. A failed native operation or read-back can leave a partial change. Inspect the model before retrying, and save explicitly.

`CreateMultipleNodesExtended(wrapper.Root, nodes)` uses the same batch checks and explicitly validates the current Root adapter. Supply nodes whose IDs are available in the model. Prepare the sequence before the call if it reads geometry through OpenSTAAD.

`CreateMultipleBeamsExtended(wrapper.Root, beamCollection)` accepts an ordered sequence of beams and checks the supplied Root binding explicitly. It uses the same integer incidence and read-back checks as `CreateMultipleBeams`. Materialize coordinates and endpoint IDs before calling if they require OpenSTAAD queries.

## Edit node coordinates and groups

`SetNodeCoordinate` takes a positive existing node ID and three finite global coordinates in the model's input length units. It verifies the coordinates after the edit. Save explicitly when you want to keep the change.

Use `CreateGroupFrom` with one `EntityGroup` or a sequence. Set each `GroupName` and `EntityType` and supply the existing node, beam or plate IDs in `Entities`. The adapter checks all definitions before creating a batch and verifies each group's actual members. Check the active model after a failed write or read-back before retrying. [Bentley group creation example](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0115587).

`GetGroupNames` returns a snapshot in native order for the requested `GroupType`, including solid, geometry and floor groups. [Bentley group discovery example](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0111344).

## Read the highest analytical IDs and group names

`GetLastNodeNo`, `GetLastBeamNo` and `GetLastPlateNo` return the respective highest native IDs. A sparse model can have a highest ID greater than its entity count. Check for a positive ID before using it. The methods preserve zero and the native general-error code -1.

`GetAllGroupNames` returns an owned snapshot of node, beam and plate group names in that order. Specify a `GroupType` with `GetGroupNames` for a solid, mixed geometry or floor group.

## Read group members

`GetIdsOfEntitiesInGroup` qualifies the native count and membership array and returns the IDs in native order. `GetIdsOfEntitiesInGroups` concatenates snapshots in the requested group order and retains IDs shared by multiple groups. Pass names as OpenSTAAD reports them. A group of mixed entity types supplies only IDs. [Bentley group membership example](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0112052).

Call `GetEntitiesInGroup<Beam>("_COLUMNS", nThreads: 1)` to confirm the group belongs to the member family and hydrate its beams from the model. The typed query also supports `Node` and `Plate`. Use `GetEntitiesInGroup("_COLUMNS", allEntities, nThreads: 1)` to match by ID against an existing set with the correct family and keep its entity references. Both overloads finish their native work on the wrapper's owning thread. The thread-count parameter accepts 1 through 512 for compatibility.

## Read typed group inventories

Use `GetEntitiesInGroups<Beam>(groupNames, nThreads: 1)` to hydrate a union of named beam groups. Each name must belong to the selected family. Repeated names and overlapping IDs produce one object per entity ID.

`GetEntityGroups<Node>(nThreads: 1)` returns one `EntityGroup<Node>` per native node group, including empty groups. An entity shared between groups is represented by the same detached object in the result. Pass a `HashSet<Node>` to the supplied-entity overload to keep its references and comparer. That overload requests only group names and membership.

Use `GetEntityGroups<Plate>("DECK", nThreads: 1)` to return ID sets for plate group names containing the exact case-sensitive substring. It reads only matching groups and verifies the IDs against the plate inventory. An empty substring matches all groups in the selected family.

## Filter and read groups

Use `GetEntityGroupsStartingWith<Node>("_FRAME", nThreads: 1)` to hydrate groups whose names start with the exact prefix. An empty prefix includes every node group. Use the substring overload of `GetEntityGroups` when you need group IDs instead of hydrated objects.

Use `GetEntitiesInGroupAsync<T>` for one group, with an optional supplied set to retain your objects and comparer. Use `GetEntitiesInGroupsAsync<T>` for the union of several named groups. These return settled tasks after reading on the owning COM thread. Await the task to receive the result or the original exception.

## Open-state sliding supports

Use `StaadInput.FormatSupportDisplacement(slot, state)` to prepare only the displacement load item for a rigid engaged stop. It takes the node and axis from the slot and signs the clearance using the selected contact direction. Use `BuildContact` when you need the enforced restraint with the load item or when the stop is elastic.

Use `StaadInput.FormatLinearSupport(nodeId, definition)` when you have a fixed-but definition and want its `SUPPORTS` declaration at a given node. It preserves the supplied releases and spring stiffnesses. Use `BuildOpen` when the selected sliding translation still needs to be released.

Use `SlotBaseRestraints.FromVerifiedPlainGlobalObservation(support)` to convert the six degrees in a supplied `SupportInformation` snapshot. Supply an ordinary fixed, pinned or fixed-but support whose axes are global and whose units and absence of directional spring overlays you have verified. A fixed or released state requires zero stiffness. A spring state requires positive finite stiffness. Use `WithReleasedAxis` to free the desired translation for a new sliding-support configuration.

Use `SlotBaseRestraints.ToFixedBut(restraints)` to export read-only `ReleaseFlags` and `SpringStiffnesses` in FX, FY, FZ, MX, MY and MZ order. Pass the exported definition and a target node number directly to `SlotBaseRestraints.FromFixedBut(nodeId, definition)` to restore the six degrees. Use the list overload when the release flags and stiffnesses are already separate.

Use `SlotBaseRestraints.FromFixedBut(nodeId, releaseFlags, springStiffnesses)` to convert six global degrees from an existing fixed-but definition. Pass both lists in FX, FY, FZ, MX, MY and MZ order. Zero stiffness leaves a degree fixed or released according to its flag. A positive stiffness is recorded as a spring. The method rejects conflicting releases and springs and preserves the supplied units. Use `WithReleasedAxis` to free the intended translation when preparing the open state.

`StaadInput.BuildOpen(support, GlobalAxis.X)` emits a SUPPORTS fragment that leaves X translation free. It preserves the other five degrees and their spring values and creates no contact or auxiliary entities. Use `ApplyToTemplate` with the matching SUPPORT_LINES marker. Check model stability before analysis.

## Group inventory tasks and plate group nodes

The three `GetEntityGroupsAsync` overloads return settled tasks. Choose the model overload for hydrated groups, the supplied-entity overload to retain caller-owned references, or the substring overload for analytical IDs. Each call finishes on the owning COM thread. Validation and native errors fault the task.

`GetUniqueNodesFromPlateGroup` checks that the group contains plates and returns their distinct corners in first-seen plate and incidence order. It validates incidence before reading coordinates and reads each positive node ID once. A zero fourth ID is skipped. Coordinates use the native model length unit.

## Find ungrouped entities and clear selections

`GetBeamsWithNoGroupAssignment(nThreads: 1)` and `GetPlatesWithNoGroupAssignment(nThreads: 1)` subtract IDs from the corresponding beam-member or plate group family before hydrating the remaining entities. Floor groups and mixed geometry groups are outside these family checks. [Bentley group families](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0111344).

`ClearNodeSelection()` and `ClearMemberSelection()` update the corresponding selection in the active model. Each command dispatches once and verifies that the count is zero. A verification error can occur after the selection changed. The returned Geometry adapter can be used to continue the operation chain.

`ClearPlateSelection()`, `ClearSolidSelection()`, `ClearPhysicalMemberSelection()` and `ClearSurfaceSelection()` use the same verification for their corresponding selection families. Each uses the connected server's command and counts that family immediately afterward.

## Check and populate selection

`AnyItemsSelected` checks six count queries and returns as soon as a family is selected. Use `SelectMultipleNodes`, `SelectMultipleBeams` or `SelectMultiplePlates` with positive analytical IDs to select that family. An empty request succeeds without dispatch. A successful native acknowledgement is checked against the selected IDs. These commands use the owning COM thread. Inspect the active selection before retrying a rejected command or failed read-back.

`SelectMultipleSolids` returns native status 0 for rejection and 1 after ID verification. `SelectMultiplePhysicalMembers` returns the Geometry adapter after verifying the physical-member selection. Pass detached `Node` or `Beam` objects to their respective overloads to select by ID. The objects' coordinates and incidence are unused.

## Check a solved sliding-support state


`SlotAnalysis.CheckState` uses signed displacement and support reaction on the structure along the sliding axis. Use tolerances in the same units as the supplied result. The check distinguishes exceeded clearance and reactions that pull away from a stop. An elastic stop must match its stiffness times the travel beyond contact. Use the returned suggested state to decide which model to check next.

Use `SelectMultiplePlates(IEnumerable<Plate>)` when you already have plate objects. It reads their positive IDs once, deduplicates them, and verifies the IDs after an accepted selection. An empty sequence completes without dispatch.

## Select physical members and remove elements

Pass physical-member objects to `SelectMultiplePhysicalMembers` when you already have their IDs on `Member` instances. The adapter reads and deduplicates IDs, then checks the native selected IDs. This is separate from analytical-member selection.

`DeleteAllBeams`, `DeleteAllPlates` and `DeleteAllSolids` remove the entire named analytical family, regardless of selection. Each operation captures the family inventory, dispatches single-ID native deletions on the owning COM thread, and verifies that the final count is zero. Failed calls can leave partial changes. Review the edited model before saving. [Bentley analytical model editing](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.1/Help/en/topics/Fundamentals/t-to_view_details_of_an_analytical_object.html).

`SlotSupport.GetContactStop` returns the existing negative or positive stop for an engaged state. Unrestricted travel has no stop. Use the returned clearance and optional stiffness to prepare or inspect the appropriate contact branch.

## Delete analytical nodes

`DeleteAllNodes(nThreads: 1)` captures the active model's node IDs and deletes them sequentially on the owning COM thread. The adapter returns after it verifies that the node count is zero. Remove dependent analytical elements before their nodes. Partial changes may remain if a deletion or verification fails, and saving is explicit.

## Delete existing analytical geometry

`DeleteExistingGeometry()` deletes solids, plates, analytical members and nodes in that order. Each stage verifies the inventory before advancing, and all four counts are checked at the end. OpenSTAAD calls stay on the owning thread. If a stage fails, earlier deletions may remain. Inspect the active model before saving.

## Format a sliding contact state

`StaadInput.BuildContact(slot, state, anchor)` prepares input for one assumed state. Open travel uses the released support. A rigid stop enforces the signed gap. An elastic stop uses an `AxialStopAnchor` to place an auxiliary truss member and yields its node as the reaction location. Supply consistent units and available auxiliary IDs. Insert the fragments with `ApplyToTemplate` and check the solved contact state separately.

## Calculate an elastic stop's auxiliary member area

Use `StaadInput.CalculateAxialStopArea(stopStiffness: 2000, memberLength: 4, elasticModulus: 80000)` to inspect the required area independently of the command builder. The example yields `0.1` in squared length units. Use consistent force and length units and the auxiliary member's represented length. `BuildContact` computes the same area from its placed coordinates and prepares the complete elastic contact branch.

## Merge existing nodes and assign a linear support

Use `MergeNodesExtended` with the current `wrapper.Root`, a retained node, and the distinct nodes to merge, including the retained ID. The adapter checks the input IDs before the merge and verifies the node inventory after it. STAAD.Pro updates connectivity. Review the affected members, elements and assignments before saving.

For a configured `SlotSupport`, call `AssignOpenSlidingSupport(slot)` to assign its open restraints to its unsupported node. It preserves the free sliding translation and the other five restraints. It returns the verified support reference. Prepare engaged stops separately.

`AssignNewLinearSupport` takes the target node and six global restraints in `SlotBaseRestraints`. Use a node that has no support. Supply translational springs in force per length and rotational springs in moment per rotation, using the units expected by the model. The returned number is the definition reference OpenSTAAD reports on the target node. If assignment or verification fails, look for a definition created before the failure.

~~~csharp
var retained = wrapper.Geometry.GetNode(11);
var redundant = wrapper.Geometry.GetNode(12);
wrapper.Geometry.MergeNodesExtended(wrapper.Root, retained, new[] { retained, redundant });

var pin = SlotBaseRestraints.GuidedPin(retained.Id, GlobalAxis.X);
int supportReference = wrapper.Support.AssignNewLinearSupport(pin);
Console.WriteLine(supportReference);
~~~

## Triangulate a planar boundary

Pass 3 to 512 distinct nodes in contour order to `wrapper.Geometry.GeneratePolygonMesh(outline, 100, 200, maximumEdgeLength: 2.5)`. Use one simple polygon without holes, and omit the repeated closing node. The method measures coplanarity relative to the polygon's extent. It returns the supplied boundary node references in order and triangles with the same winding.

Refinement preserves the original vertices. A new point that divides a boundary edge lies along the original segment and appears in `InteriorNodes`. The result assigns new node IDs from `startingNodeId` and plate IDs from `startingPlateId`. Confirm those IDs are available before creating native entities.

`ReachedTargetQuality` reports whether the triangles met the requested angle and, when enabled, edge-length targets. `AchievedMinimumAngleDegrees` comes from the returned plate coordinates. The routine returns the best mesh it found within its insertion and precision limits. [Ruppert's refinement method](https://www.wias-berlin.de/people/si/course/files/Ruppert95.pdf).

## Distribute torque over a node group

Use `wrapper.Geometry.DistributeTorque("_TORSION", 100.0, nThreads: 1)` to calculate detached `TorqueNodalForce` values. Each result contains the node ID, `Fx`, and `Fz`. Supply torque in force-times-model-length units. A positive input produces a positive right-hand global Y moment. The calculation uses `z * Fx - x * Fz` relative to the X-Z centroid. Forces are tangential and weighted by distance from the centroid, so the X and Z forces balance even when the radii differ.

Choose a group at a common elevation if you need the force system to produce only a global Y moment. The adapter reads geometry and returns force values for you to use. [Engineering Statics moment reference](https://engineeringstatics.org/pdf/statics.pdf#page=142).

Use `await wrapper.Geometry.DistributeTorqueAsync("_TORSION", 100.0, nThreads: 1)` when composing task-based calls. The Geometry read and computation finish on the owning COM thread before the task is returned. Await the task to observe validation and native failures.

## Format a multilinear spring point

`StaadInput.FormatMultilinearSpringPoint(-0.125, 2500)` returns `-0.125 2500`. Include the pair in the `SPRINGS` entry of a `MULTILINEAR SPRINGS` block. Use the active model units and supply at least two pairs ordered from smallest to largest displacement. Import `StaadPro.Interop.Core.Models.Support`. [Bentley multilinear spring syntax](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v20/en/STD_MULTILINEAR_SPRINGS.html).

Use `StaadInput.FormatMultilinearSpringPoint(slot, state)` to format an individual breakpoint from an elastic sliding support. A negative breakpoint sets the following open interval to zero stiffness. The positive breakpoint sets the positive stop's stiffness. When both stops have zero clearance, either direction gives the shared zero-displacement breakpoint with the positive stiffness. Use `BuildMultilinear` for the leading breakpoint and complete spring command.

## Format a support displacement entry

`StaadInput.FormatSupportDisplacement(17, GlobalAxis.Y, -0.125)` returns `17 FY -0.125`. Place the fragment under the `SUPPORT DISPL` header in the intended primary load case. Use the active input length unit and a supported direction. Import `StaadPro.Interop.Core.Enums` and `StaadPro.Interop.Core.Models.Support`. [STAAD support joint displacement syntax](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.0/Help/en/topics/Commands_TechRef/r-stpst_Support_Joint_Displacement_Specification.html).

## Assign one-way spring behavior

Use `wrapper.Support.SetOneWaySpring2026(11, GlobalAxis.X, compressionOnly: true)` to apply compression-only behavior to the existing global X spring at node 11. Pass `false` for tension-only behavior. The method checks that the selected direction of an ordinary FIXED BUT support has positive finite stiffness and submits one axis flag. The call requires STAAD.Pro 2026.0.1 or later with the native setter available.

The setter uses the existing stiffness and acknowledges the requested behavior. Save and analyze separately. Check that the active model is suitable for one-way springs, including its interaction with multilinear springs. [Bentley one-way spring guidance](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2026.0.0/Help/en/topics/Modeling_Mode/t-stpst_Assign_Tension-Only_Compression-Only_Spring_Supports.html).

The typed overload accepts `OneWaySpringBehavior.CompressionOnly` or `OneWaySpringBehavior.TensionOnly` as `behavior`. Both overloads use the same server version, spring stiffness and native acknowledgement checks.
