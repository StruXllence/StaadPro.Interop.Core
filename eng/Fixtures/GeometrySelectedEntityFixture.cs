using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;

public sealed class GeometrySelectedEntityNative
{
    public List<string> Calls { get; } = new();
    public List<int> Threads { get; } = new();
    public int[] ModelNodeIds { get; set; } = [11, 12, 13, 14, 15];
    public int[] ModelBeamIds { get; set; } = [43, 42, 44];
    public int[] ModelPlateIds { get; set; } = [8, 7, 9];
    public int[] SelectedNodeIds { get; set; } = [];
    public int[] SelectedBeamIds { get; set; } = [42, 43];
    public int[] SelectedPlateIds { get; set; } = [7, 8];
    public int[] SelectedSolidsIds { get; set; } = [];
    public int[] SelectedPhysicalMembersIds { get; set; } = [];
    public int[] SelectedSurfacesIds { get; set; } = [];
    public Dictionary<int, object[]> BeamIncidence { get; } = new()
    {
        [42] = [11, 12],
        [43] = [12, 13],
        [44] = [13, 15]
    };
    public Dictionary<int, object[]> PlateIncidence { get; } = new()
    {
        [7] = [11, 12, 13, 11],
        [8] = [12, 13, 14, 0],
        [9] = [11, 13, 15, 0]
    };
    public Dictionary<int, object> IncidenceStatus { get; } = new();
    public Queue<object> CountReplies { get; } = new();
    public int? IncompleteNodeId { get; set; }
    public object ZUpReply { get; set; } = false;
    public object SurfaceCountReply { get; set; } = 0;
    public Action<string> OnCall { get; set; }

    public object IsZUp()
    {
        Note(nameof(IsZUp));
        return ZUpReply;
    }

    public object GetParametricSurfaceCount()
    {
        Note(nameof(GetParametricSurfaceCount));
        return SurfaceCountReply;
    }

    public bool RejectGeneratedNodes { get; set; }
    public int[] CreatedIds { get; private set; }
    public double[,] CreatedCoordinates { get; private set; }

    public void CreateMultipleNodes(int[] ids, double[,] coordinates)
    {
        Note(nameof(CreateMultipleNodes));
        CreatedIds = (int[])ids.Clone();
        CreatedCoordinates = (double[,])coordinates.Clone();
        if (!RejectGeneratedNodes)
            ModelNodeIds = ModelNodeIds.Concat(ids).ToArray();
    }


    public object MergeReply { get; set; } = 1;
    public int? RetainedNodeId { get; private set; }
    public int[] MergeNodeIds { get; private set; }
    public bool OmitMergeChanges { get; set; }

    public object MergeNodes(int retainedNodeId, int[] nodeIds)
    {
        Note(nameof(MergeNodes));
        RetainedNodeId = retainedNodeId;
        MergeNodeIds = (int[])nodeIds.Clone();
        if ((Equals(MergeReply, 1) || Equals(MergeReply, true)) && !OmitMergeChanges)
            ModelNodeIds = ModelNodeIds.Where(id => id == retainedNodeId || !nodeIds.Contains(id)).ToArray();
        return MergeReply;
    }

    public object DefinitionReply { get; set; } = 0;
    public object DensityPointReply { get; set; } = 0;
    public object[] DefinitionArguments { get; private set; }
    public object[] DensityPointArguments { get; private set; }

    public object DefineParametricSurface(string name, int type, int origin, int localX, int localY, int count, int[] vertices, int autoGenerate)
    {
        Note(nameof(DefineParametricSurface));
        DefinitionArguments = [name, type, origin, localX, localY, count, (int[])vertices.Clone(), autoGenerate];
        vertices[0] = 0;
        return DefinitionReply;
    }

    public object AddDensityPointToSurface(int id, double x, double y, double z, int density)
    {
        Note(nameof(AddDensityPointToSurface));
        DensityPointArguments = [id, x, y, z, density];
        return DensityPointReply;
    }

    public object DensityLineReply { get; set; } = 0;
    public object RegionReply { get; set; } = 0;
    public object[] DensityLineArguments { get; private set; }
    public object[] RegionArguments { get; private set; }

    public object AddDensityLineToSurface(int id, double x1, double y1, double z1, int density1,
        double x2, double y2, double z2, int density2, int divisions)
    {
        Note(nameof(AddDensityLineToSurface));
        DensityLineArguments = [id, x1, y1, z1, density1, x2, y2, z2, density2, divisions];
        return DensityLineReply;
    }

    public object AddPolygonalRegionToSurface(int id, int count, double[] x, double[] y, double[] z,
        int[] densities, int[] edgeDivisions, int isOpening)
    {
        Note(nameof(AddPolygonalRegionToSurface));
        RegionArguments = [id, count, x.Clone(), y.Clone(), z.Clone(), densities.Clone(), edgeDivisions.Clone(), isOpening];
        x[0] = y[0] = z[0] = double.NaN;
        densities[0] = edgeDivisions[0] = -1;
        return RegionReply;
    }

    public object CircularReply { get; set; } = 0;
    public object[] CircularArguments { get; private set; }

    public object AddCircularRegionToSurface(int id, double x, double y, double z, double radius,
        int divisions, int density, int isOpening)
    {
        Note(nameof(AddCircularRegionToSurface));
        CircularArguments = [id, x, y, z, radius, divisions, density, isOpening];
        return CircularReply;
    }

    public object AdditionReply { get; set; } = 1;
    public object CommitReply { get; set; } = 1;
    public object RemovalReply { get; set; } = 1;

    public object AddParametricSurfaceToModel(int surfaceId)
    {
        Note("AddParametricSurfaceToModel:" + surfaceId);
        return AdditionReply;
    }

    public object CommitParametricSurfaceMesh(int surfaceId)
    {
        Note("CommitParametricSurfaceMesh:" + surfaceId);
        return CommitReply;
    }

    public object RemoveParametricSurfaceMesh(int surfaceId)
    {
        Note("RemoveParametricSurfaceMesh:" + surfaceId);
        return RemovalReply;
    }

    public int[] ModelSolidIds { get; set; } = [];
    public bool RejectSingleCreation { get; set; }
    public bool ReverseNewBeamIncidence { get; set; }
    public object[] CreatedEntityArguments { get; private set; }

    public int? SkipDeleteId { get; set; }
    public void DeleteNode(int id)
    {
        Note($"DeleteNode:{id}");
        if (id != SkipDeleteId)
            ModelNodeIds = ModelNodeIds.Where(item => item != id).ToArray();
    }

    public void DeleteBeam(int id)
    {
        Note($"DeleteBeam:{id}");
        if (id != SkipDeleteId)
            ModelBeamIds = ModelBeamIds.Where(item => item != id).ToArray();
    }

    public void DeletePlate(int id)
    {
        Note($"DeletePlate:{id}");
        if (id != SkipDeleteId)
            ModelPlateIds = ModelPlateIds.Where(item => item != id).ToArray();
    }

    public void DeleteSolid(int id)
    {
        Note($"DeleteSolid:{id}");
        if (id != SkipDeleteId)
            ModelSolidIds = ModelSolidIds.Where(item => item != id).ToArray();
    }


    public object GetSolidCount() => ReadCount(nameof(GetSolidCount), ModelSolidIds);
    public void GetSolidList(ref object ids) => WriteIds(nameof(GetSolidList), ref ids, ModelSolidIds);

    public void CreateNode(int nodeId, double x, double y, double z)
    {
        Note(nameof(CreateNode));
        CreatedEntityArguments = [nodeId, x, y, z];
        if (!RejectSingleCreation) ModelNodeIds = ModelNodeIds.Append(nodeId).ToArray();
    }

    public void CreateBeam(int beamId, int start, int end)
    {
        Note(nameof(CreateBeam));
        CreatedEntityArguments = [beamId, start, end];
        if (RejectSingleCreation) return;

        ModelBeamIds = ModelBeamIds.Append(beamId).ToArray();
        BeamIncidence[beamId] = ReverseNewBeamIncidence ? [end, start] : [start, end];
    }

    public void CreatePlate(int plateId, int a, int b, int c, int d)
    {
        Note(nameof(CreatePlate));
        CreatedEntityArguments = [plateId, a, b, c, d];
        if (RejectSingleCreation) return;

        ModelPlateIds = ModelPlateIds.Append(plateId).ToArray();
        PlateIncidence[plateId] = [a, b, c, d == a ? 0 : d];
    }

    public object AddedNodeReply { get; set; } = 61;
    public int ElementBatchLimit { get; set; } = int.MaxValue;
    public int[,] CreatedIncidences { get; private set; }

    public object AddNode(double x, double y, double z)
    {
        Note(nameof(AddNode));
        CreatedEntityArguments = [x, y, z];
        if (!RejectSingleCreation && AddedNodeReply is int id && id > 0)
            ModelNodeIds = ModelNodeIds.Append(id).ToArray();
        return AddedNodeReply;
    }

    public void CreateMultipleBeams(int[] ids, int[,] incidence)
    {
        Note(nameof(CreateMultipleBeams));
        CreatedIds = (int[])ids.Clone();
        CreatedIncidences = (int[,])incidence.Clone();
        for (int i = 0; i < ids.Length && i < ElementBatchLimit; i++)
        {
            int id = ids[i], start = incidence[i, 0], end = incidence[i, 1];
            ModelBeamIds = ModelBeamIds.Append(id).ToArray();
            BeamIncidence[id] = ReverseNewBeamIncidence ? [end, start] : [start, end];
        }
        ids[0] = 0;
        incidence[0, 0] = 0;
    }

    public void CreateMultiplePlates(int[] ids, int[,] incidence)
    {
        Note(nameof(CreateMultiplePlates));
        CreatedIds = (int[])ids.Clone();
        CreatedIncidences = (int[,])incidence.Clone();
        for (int i = 0; i < ids.Length && i < ElementBatchLimit; i++)
        {
            int id = ids[i], a = incidence[i, 0], d = incidence[i, 3];
            ModelPlateIds = ModelPlateIds.Append(id).ToArray();
            PlateIncidence[id] = [a, incidence[i, 1], incidence[i, 2], d == a ? 0 : d];
        }
        ids[0] = 0;
        incidence[0, 0] = 0;
    }

    public object GetNodeCount() => ReadCount(nameof(GetNodeCount), ModelNodeIds);
    public object GetMemberCount() => ReadCount(nameof(GetMemberCount), ModelBeamIds);
    public object GetPlateCount() => ReadCount(nameof(GetPlateCount), ModelPlateIds);
    public void GetNodeList(ref object ids) => WriteIds(nameof(GetNodeList), ref ids, ModelNodeIds);
    public void GetBeamList(ref object ids) => WriteIds(nameof(GetBeamList), ref ids, ModelBeamIds);
    public void GetPlateList(ref object ids) => WriteIds(nameof(GetPlateList), ref ids, ModelPlateIds);

    public object SelectionReply { get; set; } = true;
    public bool ApplySelection { get; set; } = true;
    public int[] LastSelectionPacket { get; private set; }

    public object SelectMultipleNodes(int[] ids) =>
        Select(nameof(SelectMultipleNodes), ids, () => SelectedNodeIds = SelectedNodeIds.Union(ids).ToArray());

    public object SelectMultipleBeams(int[] ids) =>
        Select(nameof(SelectMultipleBeams), ids, () => SelectedBeamIds = SelectedBeamIds.Union(ids).ToArray());

    public object SelectMultiplePlates(int[] ids) =>
        Select(nameof(SelectMultiplePlates), ids, () => SelectedPlateIds = SelectedPlateIds.Union(ids).ToArray());

    public object SolidSelectionStatus { get; set; } = 1;

    public object SelectMultipleSolids(int[] ids)
    {
        Note(nameof(SelectMultipleSolids));
        if (SolidSelectionStatus is int status && status == 1 && !LeaveSelectionUnchanged)
            SelectedSolidsIds = SelectedSolidsIds.Union(ids).ToArray();
        return SolidSelectionStatus;
    }

    public void SelectMultiplePhysicalMembers(int[] ids)
    {
        Note(nameof(SelectMultiplePhysicalMembers));
        if (!LeaveSelectionUnchanged)
            SelectedPhysicalMembersIds = SelectedPhysicalMembersIds.Union(ids).ToArray();
    }

    private object Select(string method, int[] ids, Action apply)
    {
        Note(method);
        LastSelectionPacket = ids;
        if (ApplySelection && (SelectionReply is true or 1 or -1))
            apply();
        return SelectionReply;
    }


    public object GetNoOfSelectedBeams() => ReadCount("GetNoOfSelectedBeams", SelectedBeamIds);
    public object GetNoOfSelectedNodes() => ReadCount("GetNoOfSelectedNodes", SelectedNodeIds);
    public object GetNoOfSelectedPlates() => ReadCount("GetNoOfSelectedPlates", SelectedPlateIds);
    public object GetNoOfSelectedSolids() => ReadCount(nameof(GetNoOfSelectedSolids), SelectedSolidsIds);
    public object GetNoOfSelectedPhysicalMembers() => ReadCount(nameof(GetNoOfSelectedPhysicalMembers), SelectedPhysicalMembersIds);
    public object GetNoOfSelectedSurfaces() => ReadCount(nameof(GetNoOfSelectedSurfaces), SelectedSurfacesIds);
    public void GetSelectedNodes(ref object ids, object sorted) => ReadList("GetSelectedNodes", ref ids, sorted, SelectedNodeIds);
    public void GetSelectedBeams(ref object ids, object sorted) => ReadList("GetSelectedBeams", ref ids, sorted, SelectedBeamIds);
    public void GetSelectedPlates(ref object ids, object sorted) => ReadList("GetSelectedPlates", ref ids, sorted, SelectedPlateIds);
    public void GetSelectedSolids(ref object ids, object sorted) => ReadList("GetSelectedSolids", ref ids, sorted, SelectedSolidsIds);
    public void GetSelectedPhysicalMembers(ref object ids, object sorted) => ReadList("GetSelectedPhysicalMembers", ref ids, sorted, SelectedPhysicalMembersIds);

    public bool LeaveSelectionUnchanged { get; set; }

    public void ClearNodeSelection()
    {
        Note(nameof(ClearNodeSelection));
        if (!LeaveSelectionUnchanged)
            SelectedNodeIds = [];
    }

    public int ClearMemberSelection()
    {
        Note(nameof(ClearMemberSelection));
        if (!LeaveSelectionUnchanged)
            SelectedBeamIds = [];
        return 1;
    }

    public void ClearPlateSelection()
    {
        Note(nameof(ClearPlateSelection));
        if (!LeaveSelectionUnchanged)
            SelectedPlateIds = [];
    }

    public int ClearSolidSelection()
    {
        Note(nameof(ClearSolidSelection));
        if (!LeaveSelectionUnchanged)
            SelectedSolidsIds = [];
        return 1;
    }

    public void ClearPhysicalMemberSelection()
    {
        Note(nameof(ClearPhysicalMemberSelection));
        if (!LeaveSelectionUnchanged)
            SelectedPhysicalMembersIds = [];
    }

    public int ClearSurfaceSelection()
    {
        Note(nameof(ClearSurfaceSelection));
        if (!LeaveSelectionUnchanged)
            SelectedSurfacesIds = [];
        return 1;
    }

    public object GetMemberIncidence(int beamId, ref object start, ref object end)
    {
        Note("GetMemberIncidence:" + beamId);
        var slots = BeamIncidence[beamId];
        if (slots.Length > 0) start = slots[0];
        if (slots.Length > 1) end = slots[1];
        return IncidenceStatus.TryGetValue(beamId, out object status) ? status : 0;
    }

    public object GetPlateIncidence(int plateId, ref object a, ref object b, ref object c, ref object d)
    {
        Note("GetPlateIncidence:" + plateId);
        var slots = PlateIncidence[plateId];
        if (slots.Length > 0) a = slots[0];
        if (slots.Length > 1) b = slots[1];
        if (slots.Length > 2) c = slots[2];
        if (slots.Length > 3) d = slots[3];
        return IncidenceStatus.TryGetValue(plateId, out object status) ? status : 0;
    }

    public readonly Dictionary<string, (int Type, int[] Ids)> Groups = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, (double X, double Y, double Z)> movedNodes = new();
    public bool RejectNodeMove { get; set; }
    public int CreateGroupStatus { get; set; }
    public bool OmitGroupNames { get; set; }
    public bool CorruptGroupMembership { get; set; }

    public void SetNodeCoordinate(int id, double x, double y, double z)
    {
        Note(nameof(SetNodeCoordinate));
        if (!RejectNodeMove)
            movedNodes[id] = (x, y, z);
    }

    public object LastNodeId { get; set; } = 15;
    public object LastBeamId { get; set; } = 44;
    public object LastPlateId { get; set; } = 9;
    public int? FailedGroupFamily { get; set; }

    public object GetLastNodeNo()
    {
        Note(nameof(GetLastNodeNo));
        return LastNodeId;
    }

    public object GetLastBeamNo()
    {
        Note(nameof(GetLastBeamNo));
        return LastBeamId;
    }

    public object GetLastPlateNo()
    {
        Note(nameof(GetLastPlateNo));
        return LastPlateId;
    }

    public object GetGroupCount(int type)
    {
        Note(nameof(GetGroupCount));
        return Groups.Values.Count(g => g.Type == type);
    }

    public object GetGroupNames(int type, ref object names)
    {
        Note(nameof(GetGroupNames));
        if (type == FailedGroupFamily)
            return -107;
        if (!OmitGroupNames)
        {
            string[] found = Groups.Where(item => item.Value.Type == type).Select(item => item.Key).ToArray();
            var array = Array.CreateInstance(typeof(string), new[] { found.Length }, new[] { 1 });
            for (int i = 0; i < found.Length; i++)
                array.SetValue(found[i], i + 1);
            names = array;
        }
        return 0;
    }

    public object CreateGroupEx(int type, string name, int count, int[] ids)
    {
        Note(nameof(CreateGroupEx));
        if (CreateGroupStatus != 0)
            return CreateGroupStatus;
        if (count != ids.Length)
            return -100;
        string key = (name.StartsWith('_') ? name : "_" + name).ToUpperInvariant();
        Groups.Add(key, (type, ids.Reverse().ToArray()));
        ids[0] = 0;
        return 0;
    }

    public int? GroupMemberStatus { get; set; }

    public object GetGroupEntityCount(string name)
    {
        Note(nameof(GetGroupEntityCount));
        return Groups.TryGetValue(name, out var group) ? group.Ids.Length : -1;
    }

    public object GetGroupEntities(string name, ref object ids)
    {
        Note(nameof(GetGroupEntities));
        if (GroupMemberStatus.HasValue)
            return GroupMemberStatus.Value;
        var values = Groups[name].Ids.ToArray();
        if (CorruptGroupMembership)
            values[0] = int.MaxValue;
        var array = Array.CreateInstance(typeof(int), new[] { values.Length }, new[] { 1 });
        for (int index = 0; index < values.Length; index++)
            array.SetValue(values[index], index + 1);
        ids = array;
        return values.Length;
    }

    public void GetNodeCoordinates(int nodeId, ref object x, ref object y, ref object z)
    {
        Note("GetNodeCoordinates:" + nodeId);
        var point = movedNodes.TryGetValue(nodeId, out var updated) ? updated : ((double)nodeId, -0.5d, 3d);
        x = point.Item1;
        y = point.Item2;
        if (nodeId != IncompleteNodeId) z = point.Item3;
    }

    private object ReadCount(string operation, int[] ids)
    {
        Note(operation);
        return CountReplies.TryDequeue(out object count) ? count : ids.Length;
    }

    private void ReadList(string operation, ref object buffer, object sorted, int[] selected)
    {
        if (sorted is not int order || order != 0)
            throw new InvalidOperationException("Expected the integer selection-order flag zero.");
        WriteIds(operation, ref buffer, selected);
    }

    private void WriteIds(string operation, ref object buffer, int[] ids)
    {
        Note(operation);
        if (buffer is not int[] reserved || reserved.Any(id => id != 0) || reserved.Length != ids.Length)
            throw new InvalidOperationException("Expected an unwritten array sized to the reported IDs.");
        ids.CopyTo(reserved, 0);
    }

    private void Note(string operation)
    {
        Calls.Add(operation);
        Threads.Add(Environment.CurrentManagedThreadId);
        OnCall?.Invoke(operation);
    }
}

public sealed class GeometrySelectedEntityRoot
{
    public GeometrySelectedEntityRoot(GeometrySelectedEntityNative geometry, object support = null)
    {
        Geometry = geometry;
        Support = support;
    }

    public GeometrySelectedEntityNative Geometry { get; }
    public object Support { get; }
    public object Load { get; init; }
    public int Major { get; init; } = 26;
    public int Revision { get; init; } = 1;
    public object GetApplicationVersion(ref object major, ref object update, ref object revision, ref object build)
    { major = Major; update = 0; revision = Revision; build = 491; return $"{Major}.0.{Revision}.491"; }
    public int GetBaseUnit() => 2;
    public int GetInputUnitForForce(ref object text) { text = "kN"; return 5; }
    public int GetInputUnitForLength(ref object text) { text = "m"; return 4; }
    public int GetMainWindowHandle() => 12345;
}


public sealed class LinearSupportNative
{
    public List<string> Calls { get; } = new();
    public int Type { get; set; }
    public int? ReadBackReference { get; set; }
    public object AssignReply { get; set; } = 0;
    public double[] Releases { get; private set; }
    public double[] Stiffnesses { get; private set; }
    public int[] AssignedNodes { get; private set; }
    public int AssignedReference { get; private set; }

    public int GetSupportType(int node)
    {
        Calls.Add(nameof(GetSupportType));
        return Type;
    }

    public int CreateSupportFixedBut(double[] releases, double[] springs)
    {
        Calls.Add(nameof(CreateSupportFixedBut));
        Releases = (double[])releases.Clone();
        Stiffnesses = (double[])springs.Clone();
        return 31;
    }

    public object AssignSupportToNode(int[] nodes, int reference)
    {
        Calls.Add(nameof(AssignSupportToNode));
        AssignedNodes = (int[])nodes.Clone();
        AssignedReference = reference;
        if (Equals(AssignReply, 0))
            Type = 3;
        return AssignReply;
    }

    public int GetSupportInformationEx(int node, ref object reference, ref object type, ref object states, ref object springs)
    {
        Calls.Add(nameof(GetSupportInformationEx));
        reference = ReadBackReference ?? AssignedReference;
        type = Type;
        states = new int[6];
        springs = new double[6];
        return Type;
    }
}

public sealed class PrescribedDisplacementNative
{
    public List<string> Calls { get; } = new();
    public int[] PrimaryIds { get; set; } = [17];
    public int SupportType { get; set; } = 5;
    public int[] Degrees { get; set; } = [0, 1, 0, 0, 0, 0];
    public object ActivationResult { get; set; } = true;
    public object AddResult { get; set; } = 0;
    public int? ActiveOverride { get; set; }
    public bool SwitchAfterWrite { get; set; }
    public int ActiveCase { get; private set; }
    public int[] Nodes { get; private set; }
    public int Direction { get; private set; }
    public double Displacement { get; private set; }

    public int GetSupportType(int node)
    {
        Calls.Add(nameof(GetSupportType));
        return SupportType;
    }

    public int GetSupportInformation(int node, ref object states, ref object springs)
    {
        Calls.Add(nameof(GetSupportInformation));
        states = (int[])Degrees.Clone();
        springs = new double[6];
        return SupportType;
    }

    public int GetPrimaryLoadCaseCount() => PrimaryIds.Length;
    public bool GetPrimaryLoadCaseNumbers(ref object ids)
    {
        ids = (int[])PrimaryIds.Clone();
        return true;
    }

    public object SetLoadActive(int id)
    {
        Calls.Add(nameof(SetLoadActive));
        ActiveCase = ActiveOverride ?? id;
        return ActivationResult;
    }
    public int GetActiveLoad() => ActiveCase;

    public object AddSupportDisplacement(int[] nodes, int direction, double displacement)
    {
        Calls.Add(nameof(AddSupportDisplacement));
        Nodes = (int[])nodes.Clone();
        Direction = direction;
        Displacement = displacement;
        if (SwitchAfterWrite)
            ActiveCase++;
        return AddResult;
    }
}

public class LinearSpringDefinitionNative
{
    public List<string> Calls { get; } = new();
    public int Type { get; set; } = 3;
    public int[] States { get; set; } = [-1, -1, -1, 0, 0, 0];
    public double[] Stiffnesses { get; set; } = [25, 40, 55, 0, 0, 0];

    public int GetSupportInformation(int node, ref object states, ref object stiffnesses)
    {
        Calls.Add(nameof(GetSupportInformation));
        states = (int[])States.Clone();
        stiffnesses = (double[])Stiffnesses.Clone();
        return Type;
    }
}

public sealed class OneWaySpringNative : LinearSpringDefinitionNative
{
    public object Reply { get; set; } = 0;
    public int Mode { get; private set; }
    public int[] Nodes { get; private set; }
    public int[] Axes { get; private set; }

    public object SetSupportSpringBehavior(int mode, int[] nodes, int[] axes)
    {
        Calls.Add(nameof(SetSupportSpringBehavior));
        Mode = mode;
        Nodes = (int[])nodes.Clone();
        Axes = (int[])axes.Clone();
        return Reply;
    }
}

internal static class GeometrySelectedEntityFixture
{

    internal static void VerifyPolygonMeshAndSpringPoint()
    {
        var native = new GeometrySelectedEntityNative();
        using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
        var outline = new[] { new Node(1, 0, 0, 0), new Node(2, 4, 0, 0), new Node(3, 4, 0, 4), new Node(4, 0, 0, 4) };
        var mesh = wrapper.Geometry.GeneratePolygonMesh(outline, 100, 200, maximumEdgeLength: 2.5);
        if (!mesh.ReachedTargetQuality || mesh.Plates.Count < 3 || mesh.Plates[0].Id != 200 ||
            !ReferenceEquals(mesh.BoundaryNodes[0], outline[0]) || mesh.InteriorNodes[0].Id != 100 || native.Calls.Count != 0)
            throw new InvalidOperationException("Installed polygon mesh did not preserve the detached boundary and quality contract.");

        string pair = StaadPro.Interop.Core.Models.Support.StaadInput.FormatMultilinearSpringPoint(-0.125, 2500.5);
        if (pair != "-0.125 2500.5")
            throw new InvalidOperationException("Installed multilinear spring pair did not preserve signed displacement and stiffness.");
    }

    internal static void VerifyTorqueDistributionAndTypedSpring()
    {
        var native = new GeometrySelectedEntityNative();
        var support = new OneWaySpringNative();
        native.Groups["_TORSION"] = (1, [11, 12]);
        native.SetNodeCoordinate(11, 0, 0, 0);
        native.SetNodeCoordinate(12, 2, 0, 0);
        using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native, support));

        var forces = wrapper.Geometry.DistributeTorque("_TORSION", 60, 1).ToDictionary(force => force.NodeId);
        if (forces.Count != 2 || forces[11].Fz != 30 || forces[12].Fz != -30)
            throw new InvalidOperationException("Installed signed torque distribution changed.");

        var torqueTask = wrapper.Geometry.DistributeTorqueAsync("_TORSION", 60, 1);
        if (!torqueTask.IsCompletedSuccessfully || torqueTask.GetAwaiter().GetResult().Any(force =>
            force.Fz != forces[force.NodeId].Fz || force.Fx != forces[force.NodeId].Fx))
            throw new InvalidOperationException("Installed torque task changed the force projection.");

        string entry = StaadPro.Interop.Core.Models.Support.StaadInput.FormatSupportDisplacement(
            17, StaadPro.Interop.Core.Enums.GlobalAxis.Y, -0.125);
        if (entry != "17 FY -0.125")
            throw new InvalidOperationException("Installed support displacement formatter changed the signed translation.");

        wrapper.Support.SetOneWaySpring2026(11, StaadPro.Interop.Core.Enums.GlobalAxis.Y,
            StaadPro.Interop.Core.Models.Support.OneWaySpringBehavior.TensionOnly);
        if (support.Mode != 1 || !support.Nodes.SequenceEqual(new[] { 11 }) || !support.Axes.SequenceEqual(new[] { 0, 1, 0 }))
            throw new InvalidOperationException("Installed typed spring behavior changed.");
    }

    internal static void VerifyRootBoundBeamsAndOneWaySpring()
    {
        var geometry = new GeometrySelectedEntityNative();
        var support = new OneWaySpringNative();
        using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(geometry, support));
        var beam = new Beam(102, new Node { Id = 11 }, new Node { Id = 12 });
        if (!ReferenceEquals(wrapper.Geometry.CreateMultipleBeamsExtended(wrapper.Root, new[] { beam }), wrapper.Geometry) ||
            !geometry.ModelBeamIds.Contains(102) || !geometry.BeamIncidence[102].SequenceEqual(new object[] { 11, 12 }))
            throw new InvalidOperationException("Installed Root-bound beam creation changed.");

        wrapper.Support.SetOneWaySpring2026(11, StaadPro.Interop.Core.Enums.GlobalAxis.X, compressionOnly: true);
        if (support.Mode != 0 || !support.Nodes.SequenceEqual(new[] { 11 }) || !support.Axes.SequenceEqual(new[] { 1, 0, 0 }))
            throw new InvalidOperationException("Installed one-way spring assignment changed.");
    }

    internal static void VerifyRootBoundNodesAndDisplacement()
    {
        var geometry = new GeometrySelectedEntityNative();
        var native = new PrescribedDisplacementNative();
        using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(geometry, native) { Load = native });
        var node = new Node(100, 0, 0, 0);
        if (!ReferenceEquals(wrapper.Geometry.CreateMultipleNodesExtended(wrapper.Root, new[] { node }), wrapper.Geometry) ||
            !geometry.ModelNodeIds.Contains(100))
            throw new InvalidOperationException("Installed Root-bound node creation changed.");

        wrapper.Load.AddDisplacementToEnforcedSupport(11, 17, StaadPro.Interop.Core.Enums.GlobalAxis.X, -0.002);
        if (native.ActiveCase != 17 || !native.Nodes.SequenceEqual(new[] { 11 }) ||
            native.Direction != 1 || native.Displacement != -0.002)
            throw new InvalidOperationException("Installed enforced support displacement changed.");
    }

    internal static void VerifyOpenSlidingSupport()
    {
        var support = new LinearSupportNative();
        using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(new GeometrySelectedEntityNative(), support));
        var axis = StaadPro.Interop.Core.Enums.GlobalAxis.X;
        var open = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(11, axis);
        var slot = new StaadPro.Interop.Core.Models.Support.SlotSupport(open, axis, null, new StaadPro.Interop.Core.Models.Support.SlotEnd(0.02, 100));
        if (wrapper.Support.AssignOpenSlidingSupport(slot) != 31 ||
            !support.AssignedNodes.SequenceEqual(new[] { 11 }) ||
            !support.Releases.SequenceEqual(new[] { 1d, 0, 0, 1, 1, 1 }) ||
            support.Stiffnesses.Any(value => value != 0d))
            throw new InvalidOperationException("Installed open sliding support did not use the open-state restraints.");
    }

    internal static void VerifyNodeMergeAndSupport()
    {
        var native = new GeometrySelectedEntityNative();
        var support = new LinearSupportNative();
        using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native, support));
        var retain = wrapper.Geometry.GetNode(11);
        var merge = wrapper.Geometry.GetNode(12);
        var result = wrapper.Geometry.MergeNodesExtended(wrapper.Root, retain, new[] { retain, merge });
        var definition = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(11, StaadPro.Interop.Core.Enums.GlobalAxis.X);
        if (!ReferenceEquals(result, wrapper.Geometry) || native.RetainedNodeId != 11 ||
            !native.ModelNodeIds.SequenceEqual(new[] { 11, 13, 14, 15 }) ||
            wrapper.Support.AssignNewLinearSupport(definition) != 31 ||
            !support.AssignedNodes.SequenceEqual(new[] { 11 }) || !support.Releases.SequenceEqual(new[] { 1d, 0, 0, 1, 1, 1 }))
            throw new InvalidOperationException("Installed node merge or linear support assignment changed.");
    }

    internal static void Verify()
    {
        var native = new GeometrySelectedEntityNative();
        using var wrapper = new OpenStaadWrapper(new GeometrySelectedEntityRoot(native));
        var geometry = wrapper.Geometry;
        native.Groups["_PORT_A"] = (1, new[] { 11, 12 });
        native.Groups["_PORT_B"] = (1, new[] { 12, 13 });
        native.Groups["_OTHER"] = (1, new[] { 14 });
        var prefixed = geometry.GetEntityGroupsStartingWith<Node>("_PORT", 1);
        var groupTask = geometry.GetEntitiesInGroupsAsync<Node>(new[] { "_PORT_A", "_PORT_B" }, 1);
        if (prefixed.Count != 2 || !groupTask.IsCompletedSuccessfully || groupTask.Result.Count != 3)
            throw new InvalidOperationException("Installed prefix filtering or settled union changed.");
        var axis = StaadPro.Interop.Core.Enums.GlobalAxis.X;
        var openPin = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(17, axis);
        var open = StaadPro.Interop.Core.Models.Support.StaadInput.BuildOpen(openPin, axis);
        if (open.Sections.Count != 1 || open.Sections["SUPPORT_LINES"] != "17 FIXED BUT FX MX MY MZ")
            throw new InvalidOperationException("Installed open-state support commands changed.");
        native.Groups.Clear();
        native.Calls.Clear();

        native.ZUpReply = -1;
        native.SurfaceCountReply = 4;
        if (!geometry.IsZUp() || geometry.GetGlobalVerticalAxis() != StaadPro.Interop.Core.Enums.GlobalVerticalAxis.Z ||
            geometry.GetParametricSurfaceCount() != 4)
            throw new InvalidOperationException("Installed model orientation or surface count was not decoded.");
        native.Calls.Clear();
        var status = geometry.AddAndCommitParametricSurfaceToModel(0);
        if (status != StaadPro.Interop.Core.Enums.ParametricSurfaceCommitStatus.Committed ||
            !geometry.RemoveParametricSurfaceMesh(0) ||
            !native.Calls.SequenceEqual(new[] { "AddParametricSurfaceToModel:0", "CommitParametricSurfaceMesh:0", "RemoveParametricSurfaceMesh:0" }))
            throw new InvalidOperationException("Installed parametric surface workflow changed dispatch or status.");
        if (StaadPro.Interop.Core.Models.Support.GuidedSupportCommands.FormatGuidedPin(17, StaadPro.Interop.Core.Enums.GlobalAxis.Z)
            != "17 FIXED BUT FZ MX MY MZ")
            throw new InvalidOperationException("Installed guided pin formatter produced an unexpected line.");
        native.Calls.Clear();
        var surfaceId = geometry.DefineParametricSurface("Deck", new[] { new Node { Id = 11 }, new Node { Id = 12 }, new Node { Id = 13 } });
        if (surfaceId != 0 || !(native.DefinitionArguments[6] is int[] vertexIds) || !vertexIds.SequenceEqual(new[] { 11, 12, 13 }) ||
            geometry.AddDensityPointToSurface(surfaceId, new Node(0.5, 0, 0.5), 2) != 0)
            throw new InvalidOperationException("Installed surface definition or density point contract changed.");
        var boundary = new[] { new Node(1, 0, 1), new Node(2, 0, 1), new Node(1, 0, 2) };
        native.DensityLineReply = 0L;
        native.RegionReply = -1;
        if (geometry.AddDensityLineToSurface(surfaceId, boundary[0], boundary[1], 2, 3, 4) != 0 ||
            !native.DensityLineArguments.SequenceEqual(new object[] { 0, 1d, 0d, 1d, 2, 2d, 0d, 1d, 3, 4 }) ||
            geometry.AddPolygonalRegionToSurface(surfaceId, boundary, StaadPro.Interop.Core.Enums.RegionType.Opening) != -1 ||
            !((double[])native.RegionArguments[4]).SequenceEqual([1d, 1d, 2d]) ||
            !((int[])native.RegionArguments[5]).SequenceEqual([1, 1, 1]) ||
            !((int[])native.RegionArguments[6]).SequenceEqual([1, 1, 1]) ||
            (int)native.RegionArguments[7] != 1)
            throw new InvalidOperationException("Installed density line or polygonal region argument and index contract changed.");
        native.CircularReply = 0L;
        if (geometry.AddCircularRegionToSurface(0, 4, 2, 5, 1, 16, 3, StaadPro.Interop.Core.Enums.RegionType.Region) != 0 ||
            !native.CircularArguments.SequenceEqual(new object[] { 0, 4d, 2d, 5d, 1d, 16, 3, 0 }))
            throw new InvalidOperationException("Installed circular region changed native coordinates or status.");
        var spring = StaadPro.Interop.Core.Models.Support.SlotDofRestraint.Spring(3.25);
        if (spring.Stiffness != 3.25 || spring.Kind != StaadPro.Interop.Core.Models.Support.SlotDofKind.Spring)
            throw new InvalidOperationException("Installed elastic restraint changed its kind or stiffness.");
        var guided = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(11, StaadPro.Interop.Core.Enums.GlobalAxis.Y);
        if (guided.Degrees[0].Kind != StaadPro.Interop.Core.Models.Support.SlotDofKind.Fixed ||
            guided.Degrees[1].Kind != StaadPro.Interop.Core.Models.Support.SlotDofKind.Released)
            throw new InvalidOperationException("Installed guided pin changed restraint order.");
        var solid = geometry.CreateSolidCircularParametricSurface("Circle", new Node(0, 0, 0), 2, 4, 50);
        if (solid.SurfaceId != 0 || !solid.GeneratedNodes.Select(node => node.Id).SequenceEqual(new[] { 51, 52, 53, 54 }))
            throw new InvalidOperationException("Installed generated circular surface changed contract.");
        native.Calls.Clear();
        var beamsAtNode = geometry.GetBeamsConnectedAtNode(new Node { Id = 12 }, 2).ToArray();
        if (!beamsAtNode.Select(beam => beam.Id).SequenceEqual(new[] { 43, 42 }) ||
            !ReferenceEquals(beamsAtNode[0].StartNode, beamsAtNode[1].EndNode))
            throw new InvalidOperationException("Installed member connectivity changed incidence, order or node ownership.");
        var identified = geometry.IdentifyPhysicalMembers(beamsAtNode);
        if (identified.Members.Count != 1 || identified.Members[0].Beams.Count != 2 ||
            geometry.GroupPhysicalMembersByPlanAngle(identified.Members).Single().Members.Count != 1)
            throw new InvalidOperationException("Installed physical member queries changed grouping.");
        var groups = geometry.SegregateBeamsByConnectivity(beamsAtNode).ToArray();
        if (groups.Length != 1 || groups[0].Count() != 2)
            throw new InvalidOperationException("Installed beam grouping changed membership.");
        native.Calls.Clear();
        var connected = geometry.GetPlatesConnectedAtNode(11).ToArray();
        if (!connected.Select(plate => plate.Id).SequenceEqual(new[] { 7, 9 }) ||
            !ReferenceEquals(connected[0].A, connected[1].A) ||
            !geometry.GetPlatesConnectedAtNode(new Node { Id = 11 }).Select(plate => plate.Id).SequenceEqual(new[] { 7, 9 }))
            throw new InvalidOperationException("Installed plate connectivity changed incidence, order or node ownership.");
        native.Calls.Clear();
        var cached = geometry.GetPlatesConnectedAtNode(11, new[] { connected[0], null, connected[0] }).ToArray();
        if (cached.Length != 2 || cached.Any(plate => !ReferenceEquals(plate, connected[0])) || native.Calls.Count != 0)
            throw new InvalidOperationException("Installed cached plate connectivity changed reference or dispatch behavior.");

        var liveTask = geometry.GetPlatesConnectedAtNodeAsync(11);
        if (!liveTask.IsCompletedSuccessfully || !liveTask.Result.Select(plate => plate.Id).SequenceEqual(new[] { 7, 9 }) ||
            native.Threads.Any(thread => thread != Environment.CurrentManagedThreadId))
            throw new InvalidOperationException("Installed live plate connectivity task changed order or dispatch thread.");

        native.Calls.Clear();
        var node = new Node { Id = 11 };
        var suppliedNodeMatches = geometry.GetPlatesConnectedAtNode(node, connected);
        var cachedTask = geometry.GetPlatesConnectedAtNodeAsync(node, new[] { connected[0], null, connected[0] });
        if (!suppliedNodeMatches.SequenceEqual(connected) || !cachedTask.IsCompletedSuccessfully ||
            cachedTask.Result.Count() != 2 || cachedTask.Result.Any(plate => !ReferenceEquals(plate, connected[0])) ||
            native.Calls.Count != 0)
            throw new InvalidOperationException("Installed supplied-plate overloads changed reference or dispatch behavior.");

        var invalidTask = geometry.GetPlatesConnectedAtNodeAsync((Node)null);
        if (!invalidTask.IsFaulted || invalidTask.Exception?.InnerException is not ArgumentNullException ||
            native.Calls.Count != 0)
            throw new InvalidOperationException("Installed invalid plate connectivity task must fault before dispatch.");

        var members = geometry.GetSelectedBeamsExt().ToDictionary(member => member.Id);
        if (members.Count != 2 || members[42].StartNode.X != 11 || members[43].EndNode.X != 13 ||
            !ReferenceEquals(members[42].EndNode, members[43].StartNode) ||
            native.Calls.Count(call => call.StartsWith("GetNodeCoordinates:", StringComparison.Ordinal)) != 3)
            throw new InvalidOperationException("Installed selected-member hydration changed.");

        native.Calls.Clear();
        var plates = geometry.GetSelectedPlatesExt().ToDictionary(plate => plate.Id);
        if (plates.Count != 2 || !ReferenceEquals(plates[7].A, plates[7].D) || plates[8].D != null ||
            !ReferenceEquals(plates[7].B, plates[8].A) ||
            native.Calls.Count(call => call.StartsWith("GetNodeCoordinates:", StringComparison.Ordinal)) != 4)
            throw new InvalidOperationException("Installed selected-plate hydration changed.");

        native.Calls.Clear();
        var first = new Node(12, 900, 5, 7);
        var supplied = new[] { first, new Node(12, 100, 0, 0) };
        var suppliedMembers = geometry.GetSelectedBeamsExt(fromModelNodes: supplied).ToDictionary(member => member.Id);
        var suppliedPlates = geometry.GetSelectedPlatesExt(fromModelNodes: supplied).ToDictionary(plate => plate.Id);
        if (suppliedMembers.Count != 2 || suppliedMembers[42].StartNode != null ||
            !ReferenceEquals(suppliedMembers[42].EndNode, first) ||
            !ReferenceEquals(suppliedPlates[8].A, first) || suppliedPlates[7].D != null ||
            native.Calls.Any(call => call.StartsWith("GetNodeCoordinates:", StringComparison.Ordinal)))
            throw new InvalidOperationException("Installed selected-entity projection changed supplied identity or missing slots.");

        native.Calls.Clear();
        var detached = geometry.GetBeam(bId: 42, fromModelNodes: members.Values);
        if (!ReferenceEquals(detached, members[42]) || native.Calls.Count != 0 ||
            native.Threads.Any(thread => thread != Environment.CurrentManagedThreadId))
            throw new InvalidOperationException("Installed supplied-beam lookup made unexpected native calls.");

        native.Calls.Clear();
        var selectedIds = geometry.GetSelectedEntitiesIds<Beam>();
        var plateIdsTask = geometry.GetSelectedEntitiesIdsAsync<Plate>();
        var selectedBeams = geometry.GetSelectedEntities<Beam>();
        var suppliedBeams = geometry.GetSelectedEntities<Beam>(fromModelNodes: supplied);
        var plateTask = geometry.GetSelectedEntitiesAsync<Plate>(nThreads: 2);
        if (!selectedIds.SetEquals([42, 43]) || !plateIdsTask.IsCompletedSuccessfully || !plateIdsTask.Result.SetEquals([7, 8]) ||
            selectedBeams.Single(beam => beam.Id == 42).StartNode.Id != 11 ||
            !ReferenceEquals(suppliedBeams.Single(beam => beam.Id == 42).EndNode, first) ||
            !plateTask.IsCompletedSuccessfully || plateTask.Result.Single(plate => plate.Id == 8).D != null ||
            native.Threads.Any(thread => thread != Environment.CurrentManagedThreadId))
            throw new InvalidOperationException("Installed generic Geometry selection changed.");

        native.Calls.Clear();
        var beamIds = geometry.GetAllEntitiesIdsAsync<Beam>();
        var modelBeams = geometry.GetAllEntities<Beam>(nThreads: 512).ToDictionary(beam => beam.Id);
        var modelPlates = geometry.GetAllEntitiesAsync<Plate>(nThreads: 1);
        var requestedNodes = geometry.GetEntities<Node>(entitiesIds: [13, 0, 13], nThreads: 1);
        var requestedBeams = geometry.GetEntitiesAsync<Beam>(entitiesIds: [43, 42, 43], nThreads: 2);
        if (!beamIds.IsCompletedSuccessfully || !beamIds.Result.SetEquals([42, 43, 44]) ||
            modelBeams.Count != 3 || !ReferenceEquals(modelBeams[42].EndNode, modelBeams[43].StartNode) ||
            !modelPlates.IsCompletedSuccessfully || !modelPlates.Result.Any(plate => plate.Id == 9) ||
            requestedNodes.Count != 2 || !requestedNodes.Contains(null) ||
            requestedNodes.Single(node => node != null).Id != 13 ||
            !requestedBeams.IsCompletedSuccessfully || requestedBeams.Result.Count != 2 ||
            native.Calls.Any(call => call.Contains("Selected", StringComparison.Ordinal)) ||
            native.Threads.Any(thread => thread != Environment.CurrentManagedThreadId))
            throw new InvalidOperationException("Installed generic Geometry inventory or ID hydration changed.");

        native.Calls.Clear();
        var allPlateIds = geometry.GetAllEntitiesIds<Plate>();
        var orderedBeams = geometry.GetAllBeamsListAsync();
        var orderedNodes = geometry.GetAllNodesListAsync();
        var projected = geometry.GetAllEntities<Beam>(allNodes: supplied, nThreads: 2).ToDictionary(beam => beam.Id);
        var matched = geometry.GetEntities<Node>(entitiesIds: [12, 99], allNodes: supplied, nThreads: 1);
        if (!allPlateIds.SetEquals(native.ModelPlateIds) || !orderedBeams.IsCompletedSuccessfully ||
            !orderedBeams.Result.SequenceEqual(native.ModelBeamIds) || !orderedNodes.IsCompletedSuccessfully ||
            !orderedNodes.Result.SequenceEqual(native.ModelNodeIds) || projected.Count != 3 ||
            !ReferenceEquals(projected[42].EndNode, first) || projected[42].StartNode != null ||
            !matched.SetEquals(new[] { first, null }) ||
            native.Calls.Any(call => call.StartsWith("GetNodeCoordinates:", StringComparison.Ordinal)) ||
            native.Threads.Any(thread => thread != Environment.CurrentManagedThreadId))
            throw new InvalidOperationException("Installed supplied-node Geometry or inventory tasks changed.");
        if (!ReferenceEquals(geometry.CreateNode(new Node(80, 1, 2, 3)), geometry) ||
            !native.CreatedEntityArguments.SequenceEqual(new object[] { 80, 1d, 2d, 3d }))
            throw new InvalidOperationException("Installed node creation did not confirm the requested ID and input.");
        if (!ReferenceEquals(geometry.SelectMultiplePhysicalMembers(new[] { new Member(41, null, null) }), geometry) ||
            !native.SelectedPhysicalMembersIds.Contains(41))
            throw new InvalidOperationException("Typed physical selection did not confirm the requested ID.");
        native.ModelSolidIds = new[] { 90, 92 };
        native.ModelNodeIds = [11, 12];
        if (!ReferenceEquals(geometry.DeleteAllNodes(1), geometry) || native.ModelNodeIds.Length != 0)
            throw new Exception("Node deletion must verify an empty inventory.");
        if (!ReferenceEquals(geometry.DeleteAllSolids(1), geometry) || native.ModelSolidIds.Length != 0)
            throw new InvalidOperationException("Bulk solid deletion did not verify an empty inventory.");
        var pin = StaadPro.Interop.Core.Models.Support.SlotBaseRestraints.GuidedPin(17, StaadPro.Interop.Core.Enums.GlobalAxis.X);
        var released = pin.WithReleasedAxis(StaadPro.Interop.Core.Enums.GlobalAxis.Y);
        if (released.Degrees[1].Kind != StaadPro.Interop.Core.Models.Support.SlotDofKind.Released ||
            pin.Degrees[1].Kind != StaadPro.Interop.Core.Models.Support.SlotDofKind.Fixed)
            throw new InvalidOperationException("Installed restraint copy changed the source or selected axis.");
        if (!geometry.AnyItemsSelected() || !geometry.SelectMultipleNodes(new[] { 14 }) ||
            !geometry.SelectMultipleBeams(new[] { 44 }) || !geometry.SelectMultiplePlates(new[] { 9 }))
            throw new InvalidOperationException("Installed selection commands did not qualify the selected IDs.");
    }
}
