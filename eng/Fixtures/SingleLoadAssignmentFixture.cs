#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Adapters.Models;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Loads.Seismic;
using StaadPro.Interop.Core.Models.Loads.Wind;

public sealed class SingleLoadAssignmentNative : NodalLoadNative
{
    public int Writes { get; private set; }
    public int WriteThreadId { get; private set; }
    public string? Operation { get; private set; }
    public int[] Ids { get; private set; } = [];
    public int? Direction { get; private set; }
    public double[] Values { get; private set; } = [];
    public object Reply { get; set; } = 0;
    public int? SwitchAfterWrite { get; set; }
    public int? FailOnWrite { get; set; }
    public List<int[]> MemberSelections { get; } = [];
    public List<int[]> NodeSelections { get; } = [];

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

    public object AddReferenceLoad(int[] ids, double[] factors) =>
        Record(nameof(AddReferenceLoad), ids, null, factors);

    public object AddRepeatLoad(int[] ids, double[] factors) =>
        Record(nameof(AddRepeatLoad), ids, null, factors);

    public object AddSelfWeightInXYZToGeometry(int[] ids, int direction, double factor) =>
        Record(nameof(AddSelfWeightInXYZToGeometry), ids, direction, [factor]);

    public object AddTemperatureLoad(int[] ids, double uniformChange, double topToBottom, double sideToSide) =>
        Record(nameof(AddTemperatureLoad), ids, null, [uniformChange, topToBottom, sideToSide]);

    public object AddSupportDisplacement(int[] ids, int direction, double displacement) =>
        Record(nameof(AddSupportDisplacement), ids, direction, [displacement]);

    public string? WindDefinitionName { get; private set; }

    public object AddWindDefinition(int id, string name)
    {
        WindDefinitionName = name;
        return Record(nameof(AddWindDefinition), [id], null, []);
    }

    public int WindExposureTypeNumber { get; private set; }

    public object AddWindExposure(int typeNo, double exposureFactor, int[] ids)
    {
        WindExposureTypeNumber = typeNo;
        return Record(nameof(AddWindExposure), ids, null, [exposureFactor]);
    }

    public int WindIntensityTypeNumber { get; private set; }

    public object AddWindIntensity(int typeNo, double intensity, double height)
    {
        WindIntensityTypeNumber = typeNo;
        return Record(nameof(AddWindIntensity), [], null, [intensity, height]);
    }

    public double[] WindIntensityHeights { get; private set; } = [];

    public object AddWindIntensity(int typeNo, double[] intensities, double[] heights)
    {
        WindIntensityTypeNumber = typeNo;
        WindIntensityHeights = heights;
        return Record(nameof(AddWindIntensity), [], null, intensities);
    }

    public int[] WindUnits { get; private set; } = [];
    public int[] FactorFlags { get; private set; } = [];
    public double[] WindFactors { get; private set; } = [];
    public double[] Terrain { get; private set; } = [];
    public double[] Structure { get; private set; } = [];

    public object AddWindDefinitionASCE7Parameters(int typeNo, int edition, double speed, double elevation,
        int category, int structureType, int exposure, int escarpment, int wall, int flexible,
        double[] terrain, double[] structure, int[] units, int[] flags, double[] factors)
    {
        Terrain = terrain;
        Structure = structure;
        WindUnits = units;
        FactorFlags = flags;
        WindFactors = factors;
        return Record(nameof(AddWindDefinitionASCE7Parameters),
            [typeNo, edition, category, structureType, exposure, escarpment, wall, flexible], null, [speed, elevation]);
    }

    public object ComputeWallWindPressureProfile(int code, double speed, int category, int structureType,
        int exposure, int escarpment, int[] units, double[] terrain, double[] structure, int wall)
    {
        WindUnits = units;
        Terrain = terrain;
        Structure = structure;
        return Record(nameof(ComputeWallWindPressureProfile),
            [code, category, structureType, exposure, escarpment, wall], null, [speed]);
    }

    public object ComputeWallWindPressureProfileASCE72016(double speed, double elevation, int category,
        int structureType, int exposure, int escarpment, int[] units, double[] terrain, double[] structure, int wall)
    {
        WindUnits = units;
        Terrain = terrain;
        Structure = structure;
        return Record(nameof(ComputeWallWindPressureProfileASCE72016),
            [category, structureType, exposure, escarpment, wall], null, [speed, elevation]);
    }

    public object AddSeismicDefinition(object type, object accidental)
    {
        if (type is not int code || accidental is not int torsion || torsion is not (0 or 1))
            throw new ArgumentException("Seismic definition requires an Int32 code and torsion flag.");
        return Record(nameof(AddSeismicDefinition), [code, torsion], null, []);
    }

    public object AddSeismicDefSelfWeight(object factor)
    {
        if (factor is not double multiplier)
            throw new ArgumentException("Seismic self-weight requires a boxed Double factor.", nameof(factor));
        return Record(nameof(AddSeismicDefSelfWeight), [], null, [multiplier]);
    }

    public object AddSeismicDefJointWeight(object weight, object nodeArray)
    {
        if (weight is not double amount || nodeArray is not int[] ids || ids.Length == 0)
            throw new ArgumentException("Seismic joint weight requires a boxed Double and a nonempty Int32 array.");
        return Record(nameof(AddSeismicDefJointWeight), ids, null, [amount]);
    }

    public int SeismicMemberCode { get; private set; }
    public int SeismicWallType { get; private set; }
    public string? SeismicWallDirection { get; private set; }
    public int SpectrumCode { get; private set; }
    public int SpectrumCombination { get; private set; }
    public string[] SpectrumPrimaryNames { get; private set; } = [];
    public double[] SpectrumPrimaryValues { get; private set; } = [];
    public string[]? SpectrumGenerationNames { get; private set; }
    public double[]? SpectrumGenerationValues { get; private set; }
    public double[]? SpectrumPairs { get; private set; }

    public object AddSeismicDefWallArea(object typeNo, object direction, object dimensions)
    {
        if (typeNo is not int type || direction is not string axis || dimensions is not double[] pairs)
            throw new ArgumentException("Wall area requires an Int32 type, a string direction and a Double array.");

        SeismicWallType = type;
        SeismicWallDirection = axis;
        return Record(nameof(AddSeismicDefWallArea), [], null, pairs);
    }

    public object AddResponseSpectrumLoadEx(object code, object combination, object primaryNames,
        object primaryValues, object? generationNames, object? generationValues, object? curve)
    {
        SpectrumCode = (int)code;
        SpectrumCombination = (int)combination;
        SpectrumPrimaryNames = (string[])primaryNames;
        SpectrumPrimaryValues = (double[])primaryValues;
        SpectrumGenerationNames = (string[]?)generationNames;
        SpectrumGenerationValues = (double[]?)generationValues;
        SpectrumPairs = (double[]?)curve;
        return Record(nameof(AddResponseSpectrumLoadEx), [], null, []);
    }

    public object AddDirectAnalysisDefinitionParameter(object type, object selection, object parameter)
    {
        if (type is not int code || selection is not int[] ids || parameter is not double value)
            throw new ArgumentException("Direct Analysis requires an Int32 code, an Int32 array and a Double scalar.");

        return Record(nameof(AddDirectAnalysisDefinitionParameter), ids, code, [value]);
    }

    public object DeleteDirectAnalysisDefinitionParameter(object parameterType)
    {
        if (parameterType is not int code || code is not (0 or 2))
            throw new ArgumentException("The definition parameter selector must be an Int32 FLEX or AXIAL code.");
        return Record(nameof(DeleteDirectAnalysisDefinitionParameter), [], code, []);
    }

    public object DeleteDirectAnalysisDefinition() =>
        Record(nameof(DeleteDirectAnalysisDefinition), [], null, []);

    public object AddSeismicDefMemberWeight(object seismicCode, object loadType, object weight,
        object startDistance, object endDistance, object memberArray)
    {
        if (seismicCode is not int code || loadType is not int distribution || weight is not double amount ||
            startDistance is not double start || endDistance is not double end ||
            memberArray is not int[] ids || ids.Length == 0)
            throw new ArgumentException("Member weight requires Int32 code and distribution, Double values and an Int32 ID array.");

        SeismicMemberCode = code;
        return Record(nameof(AddSeismicDefMemberWeight), ids, distribution, [amount, start, end]);
    }

    public string? SeismicParameterName { get; private set; }
    public List<KeyValuePair<string, double>> SeismicUpdates { get; } = [];
    public Action? OnSeismicParameterUpdate { get; set; }

    public object ModifySeismicDefinitionParams(object name, object value)
    {
        if (name is not string keyword || value is not double number)
            throw new ArgumentException("A seismic parameter update requires a string keyword and a Double value.");
        SeismicParameterName = keyword;
        SeismicUpdates.Add(new KeyValuePair<string, double>(keyword, number));
        OnSeismicParameterUpdate?.Invoke();
        return Record(nameof(ModifySeismicDefinitionParams), [], null, [number]);
    }

    public List<int> DeletedWindTypes { get; } = [];

    public object DeleteWindDefinition(object typeNo)
    {
        if (typeNo is not int number)
            throw new ArgumentException("Wind definition deletion requires a boxed Int32 type number.", nameof(typeNo));
        DeletedWindTypes.Add(number);
        return Record(nameof(DeleteWindDefinition), [number], null, []);
    }

    public int[]? PrimaryCaseIds { get; set; }
    public new int GetPrimaryLoadCaseCount() =>
        PrimaryCaseIds?.Length ?? base.GetPrimaryLoadCaseCount();
    public new bool GetPrimaryLoadCaseNumbers(ref object ids)
    {
        if (PrimaryCaseIds == null)
            return base.GetPrimaryLoadCaseNumbers(ref ids);
        ids = PrimaryCaseIds;
        return true;
    }

    public int GetConcForceCount(int id) => id == 13 ? 2 : 1;
    public int GetConcMomentCount(int id) => 0;
    public int GetUDLLoadCount(int id) => 0;
    public int GetUNIMomentCount(int id) => 0;
    public int GetLinearVaryingLoadCount(int id) => 0;
    public int GetTrapLoadCount(int id) => 0;

    public int GetConcForces(int id, ref object axes, ref object magnitude, ref object position, ref object eccentricity)
    {
        var axisColumn = (int[])axes;
        for (int index = 0; index < axisColumn.Length; index++)
        {
            axisColumn[index] = (int)LoadDirection.GlobalY;
            ((double[])magnitude)[index] = -3;
            ((double[])position)[index] = 1.2;
            ((double[])eccentricity)[index] = -0.25;
        }
        return 0;
    }

    private object Record(string operation, int[] ids, int? direction, double[] values)
    {
        Writes++;
        WriteThreadId = Environment.CurrentManagedThreadId;
        Operation = operation;
        Ids = ids;
        Direction = direction;
        Values = values;
        if (direction.HasValue)
            MemberSelections.Add(ids);
        if (operation == nameof(AddNodalLoad))
            NodeSelections.Add(ids);
        Calls.Add(operation);
        if (SwitchAfterWrite is int changedCase)
            ActiveNumberOverride = changedCase;
        return Writes == FailOnWrite ? -1 : Reply;
    }
}

internal static class SingleLoadAssignmentFixture
{
    internal static void VerifyAsce2016ProfileAndSeismicDefinition()
    {
        var native = new SingleLoadAssignmentNative { Reply = 8 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var adapter = (OSLoadAdapter)load;
        var profile = new ASCE72016WallWindPressureProfileParameters
        {
            WindSpeed = 42.5, HeightAboveSeaLevel = 140, BuildingClassification = ASCE7BuildingClassification.CategoryIII,
            ExposureCategory = ASCE7ExposureCategory.ExposureD, ConsiderEscarpment = true,
            EscarpmentData = new WindEscarpmentData(EscarpmentTopographyType.TwoDimensionalRidge, 10, 50, -9),
            Units = WindUnitsConfiguration.CreateMetric(), WallType = ASCE7WallType.SideWall,
            StructureData = new ASCE7TrussedTowerData { Height = 60, Width = 6, SolidAreaPercentage = 35, NaturalFrequency = 2, DampingRatio = 0.04 }
        };
        if (adapter.ComputeWallWindPressureProfileASCE72016(parameters: profile) != 8 ||
            !native.Ids.SequenceEqual(new[] { 2, 5, 3, 1, 2 }) ||
            !native.Values.SequenceEqual(new[] { 42.5, 140 }) ||
            !native.WindUnits.SequenceEqual(new[] { 1, 4, 4, 4, 4, 4, 4, 4 }) ||
            !native.Terrain.SequenceEqual(new[] { 0d, 10, 50, -9 }) ||
            !native.Structure.SequenceEqual(new[] { 1d, 60, 6, 2, 0.04, 35, 0 }))
            throw new InvalidOperationException("Unexpected ASCE 7-2016 profile inputs or point count.");

        native.Reply = true;
        if (!load.AddSeismicDefinition(code: SeismicCode.IS1893_2016, considerAccidentalTorsion: true) ||
            !native.Ids.SequenceEqual(new[] { 12, 1 }))
            throw new InvalidOperationException("The seismic code or enabled torsion flag was not passed through.");

        native.Reply = false;
        if (adapter.AddSeismicDefinition(code: SeismicCode.IBC2018) || !native.Ids.SequenceEqual(new[] { 17, 0 }) ||
            !native.Calls.SequenceEqual(new[] { "ComputeWallWindPressureProfileASCE72016", "AddSeismicDefinition", "AddSeismicDefinition" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("Unexpected seismic default torsion, acknowledgement or native dispatch.");

        foreach (Type owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            var optional = owner.GetMethod("AddSeismicDefinition", [typeof(SeismicCode), typeof(bool)])!.GetParameters()[1];
            if (optional.ParameterType != typeof(bool) || optional.Name != "considerAccidentalTorsion" ||
                !optional.IsOptional || !Equals(optional.DefaultValue, false))
                throw new InvalidOperationException("Expected an optional Boolean accidental torsion flag defaulted to false.");
        }
    }

    internal static void VerifyIs1893Batches()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad contract = wrapper.Load;
        var current = new IS1893_2016SeismicParameters
        {
            Zone = 0.24, ResponseReductionFactor = 3, ImportanceFactor = 1.2,
            SoilType = 3, StructureType = 2, Damping = 0.07, PeriodX = 0.8, PeriodZ = 0.9,
            FoundationDepth = 2.5, GroundLevel = -4.5, SpectralAcceleration = 0.66,
            DuctilityFactor = 1.2, Height = 15.5, BaseDimensionX = 8.5, BaseDimensionZ = 10.5
        };
        var currentKeys = new[] { "ZONE", "RF", "I", "SS", "ST", "DM", "PX", "PZ", "DT", "GL", "SA", "DF", "HT", "DX", "DZ" };
        var currentNumbers = new[] { 0.24, 3, 1.2, 3, 2, 0.07, 0.8, 0.9, 2.5, -4.5, 0.66, 1.2, 15.5, 8.5, 10.5 };
        native.OnSeismicParameterUpdate = () => current.BaseDimensionZ = double.NaN;
        if (contract.ModifySeismicDefinitionParams(parameters: current) != 0 ||
            !native.SeismicUpdates.Select(x => x.Key).SequenceEqual(currentKeys) ||
            !native.SeismicUpdates.Select(x => x.Value).SequenceEqual(currentNumbers) ||
            native.Writes != currentKeys.Length)
            throw new InvalidOperationException("The IS 1893-2016 update did not use the captured keyword order and values.");

        var earlier = new IS1893_2002SeismicParameters { PeriodX = 1.75, GroundLevel = -2 };
        native.OnSeismicParameterUpdate = null;
        native.Reply = (short)0;
        var adapter = (OSLoadAdapter)contract;
        if (adapter.ModifySeismicDefinitionParams(parameters: earlier) != 0 ||
            !native.SeismicUpdates.Skip(currentKeys.Length).Select(x => x.Key).SequenceEqual(currentKeys.Take(10)) ||
            !native.SeismicUpdates.Skip(currentKeys.Length).Select(x => x.Value).SequenceEqual(
                new[] { 0.16, 5, 1, 2, 1, 0.05, 1.75, 0, 0, -2 }) ||
            native.Writes != currentKeys.Length + 10 ||
            native.Calls.Any(x => x != "ModifySeismicDefinitionParams") ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The IS 1893-2002/2005 update used an unexpected request.");
    }

    internal static void VerifyConcentratedSeismicMemberWeightAndWallArea()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        int[] members = [22, 21, 22];
        if (!load.AddSeismicDefMemberConcentratedWeight(weight: 6.0, distance: 2.25, memberIds: members) ||
            native.SeismicMemberCode != 0 || native.Direction != 2 ||
            !native.Ids.SequenceEqual(members) || !native.Values.SequenceEqual(new[] { 6.0, 2.25, 0.0 }))
            throw new InvalidOperationException("The concentrated weight did not send the expected offset or defaults.");

        native.Reply = (short)-8034;
        var adapter = (OSLoadAdapter)load;
        double[] dimensions = [3.0, 0.20, 4.0, 0.25];
        if (adapter.AddSeismicDefWallArea(typeNo: 15, direction: " z ", dimensions: dimensions) != -8034 ||
            native.SeismicWallType != 15 || native.SeismicWallDirection != "Z" ||
            !native.Values.SequenceEqual(dimensions) || ReferenceEquals(native.Values, dimensions) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId ||
            !native.Calls.SequenceEqual(new[] { "AddSeismicDefMemberWeight", "AddSeismicDefWallArea" }))
            throw new InvalidOperationException("The wall-area request did not preserve the pairs, code or integer status.");

        foreach (Type type in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            var code = type.GetMethod(nameof(IOSLoad.AddSeismicDefMemberConcentratedWeight))!.GetParameters()[3];
            if (!code.IsOptional || !Equals(code.DefaultValue, 0))
                throw new InvalidOperationException("The concentrated member-weight autodetect default changed.");
        }
    }

    internal static void VerifyTypedWallAreaAndResponseSpectrum()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-8038 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var load = wrapper.Load;
        var wall = new SeismicWallDimension(3.0, 0.20);
        if (load.AddSeismicDefWallArea(typeNo: 15, direction: SeismicWallDirection.Z,
                walls: new[] { wall, new SeismicWallDimension(4.0, 0.25) }) != -8038 ||
            native.SeismicWallType != 15 || native.SeismicWallDirection != "Z" ||
            !native.Values.SequenceEqual(new[] { 3.0, 0.20, 4.0, 0.25 }))
            throw new InvalidOperationException("The typed wall request changed the native direction, pair order or status.");

        var point = new SpectrumCurvePoint(0.10, 0.25);
        var request = new ResponseSpectrumLoadExParameters
        {
            CombinationMethod = ModalCombinationMethod.TEN,
            PrimaryParameters = new() { ["x"] = 0.75, ["DAM"] = 0.05 },
            CustomSpectrumData = new() { point, new SpectrumCurvePoint(0.25, 0.45) }
        };
        native.Reply = (short)1;
        if (!((OSLoadAdapter)load).AddResponseSpectrumLoadEx(parameters: request))
            throw new InvalidOperationException("The native spectrum acknowledgement was lost.");
        point.Value = 1.0;
        request.PrimaryParameters["x"] = 2.0;
        if (native.SpectrumCode != 0 || native.SpectrumCombination != 4 ||
            !native.SpectrumPrimaryNames.SequenceEqual(new[] { "X", "DAM" }) ||
            !native.SpectrumPrimaryValues.SequenceEqual(new[] { 0.75, 0.05 }) ||
            native.SpectrumGenerationNames != null || native.SpectrumGenerationValues != null ||
            native.SpectrumPairs == null || !native.SpectrumPairs.SequenceEqual(new[] { 0.10, 0.25, 0.25, 0.45 }))
            throw new InvalidOperationException("The custom spectrum packet changed its types, values or order.");

        request.Code = ResponseSpectrumCode.IS1893_2016;
        request.CustomSpectrumData.Clear();
        request.SpectrumGenerationParameters = new() { ["SOI"] = 2 };
        native.Reply = false;
        if (load.AddResponseSpectrumLoadEx(request) || native.SpectrumCode != 2 || native.SpectrumPairs != null ||
            native.SpectrumGenerationNames == null || !native.SpectrumGenerationNames.SequenceEqual(new[] { "SOI" }) ||
            native.SpectrumGenerationValues == null || !native.SpectrumGenerationValues.SequenceEqual(new[] { 2.0 }) ||
            !native.Calls.SequenceEqual(new[] { "AddSeismicDefWallArea", "AddResponseSpectrumLoadEx", "AddResponseSpectrumLoadEx" }))
            throw new InvalidOperationException("The generated spectrum did not preserve native arguments or rejection.");
    }

    internal static void VerifySpectrumArraysAndDirectAnalysis()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)1 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        string[] names = ["x", "DaM"];
        double[] values = [1.0, 0.05];
        double[] pairs = [0.10, 0.25, 0.20, 0.30];
        if (!load.AddResponseSpectrumLoadEx(rsaCode: 0, rsaCombination: 2,
                set1Names: names, set1Vals: values, customDataPairs: pairs))
            throw new InvalidOperationException("The array spectrum request lost its success acknowledgement.");
        names[0] = "Z";
        values[0] = -1;
        pairs[1] = 10;
        if (native.SpectrumCode != 0 || native.SpectrumCombination != 2 ||
            !native.SpectrumPrimaryNames.SequenceEqual(new[] { "X", "DAM" }) ||
            !native.SpectrumPrimaryValues.SequenceEqual(new[] { 1.0, 0.05 }) ||
            native.SpectrumPairs == null || !native.SpectrumPairs.SequenceEqual(new[] { 0.10, 0.25, 0.20, 0.30 }) ||
            native.SpectrumGenerationNames != null || native.SpectrumGenerationValues != null)
            throw new InvalidOperationException("The array spectrum call changed its ordering, precision or optional data.");

        var adapter = (OSLoadAdapter)load;
        int[] members = [22, 21, 22];
        native.Reply = true;
        if (!adapter.AddDirectAnalysisDefinitionParameter(paramType: DirectAnalysisParameterType.Flex,
                memberIds: members, param: 0.8) || native.Direction != 0 ||
            !native.Ids.SequenceEqual(members) || ReferenceEquals(native.Ids, members) ||
            !native.Values.SequenceEqual(new[] { 0.8 }))
            throw new InvalidOperationException("The FLEX request changed its code, captured selection or scalar.");

        native.Reply = 0;
        if (load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, members) ||
            native.Direction != 2 || !native.Values.SequenceEqual(new[] { 0.0 }) ||
            !native.Calls.SequenceEqual(new[] { "AddResponseSpectrumLoadEx",
                "AddDirectAnalysisDefinitionParameter", "AddDirectAnalysisDefinitionParameter" }))
            throw new InvalidOperationException("The AXIAL request changed its native arguments or rejection status.");
    }

    internal static void VerifyDirectAnalysisBeamsAndFlex()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-1 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        int enumerations = 0;
        IEnumerable<Beam> SelectBeams()
        {
            enumerations++;
            yield return new Beam { Id = 22 };
            yield return new Beam { Id = 21 };
            yield return new Beam { Id = 22 };
        }

        if (!load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, members: SelectBeams()) ||
            enumerations != 1 || native.Direction != 2 ||
            !native.Ids.SequenceEqual(new[] { 22, 21, 22 }) || !native.Values.SequenceEqual(new[] { 0.0 }))
            throw new InvalidOperationException("The Beam overload changed its ordered selection or AXIAL default.");

        var adapter = (OSLoadAdapter)load;
        int[] memberIds = [24, 23, 24];
        native.Reply = false;
        if (adapter.AddDirectAnalysisFlexParameter(flexFactor: 0.825, memberIds: memberIds) ||
            native.Direction != 0 || !native.Ids.SequenceEqual(memberIds) || ReferenceEquals(native.Ids, memberIds) ||
            !native.Values.SequenceEqual(new[] { 0.825 }) ||
            !native.Calls.SequenceEqual(new[] { "AddDirectAnalysisDefinitionParameter", "AddDirectAnalysisDefinitionParameter" }))
            throw new InvalidOperationException("The FLEX convenience call changed its packet or acknowledgement.");

        if (!adapter.AddDirectAnalysisFlexParameter(0.8, []) ||
            !load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Flex, Array.Empty<Beam>()) ||
            native.Calls.Count != 2)
            throw new InvalidOperationException("An empty Direct Analysis selection reached native automation.");
    }

    internal static void VerifyDirectAnalysisAxialAndTypedRequests()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-1 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        int[] ids = [25, 22, 25];
        if (!load.AddDirectAnalysisAxialParameter(memberIds: ids) || native.Direction != 2 ||
            !native.Ids.SequenceEqual(ids) || ReferenceEquals(native.Ids, ids) ||
            !native.Values.SequenceEqual(new[] { 0.0 }))
            throw new InvalidOperationException("AXIAL did not preserve the ordered member selection or zero scalar.");

        var request = DirectAnalysisParameters.CreateFlex(0.875, ids);
        ids[0] = 99;
        var adapter = (OSLoadAdapter)load;
        native.Reply = 0;
        if (adapter.AddDirectAnalysisDefinitionParameter(parameters: request) || native.Direction != 0 ||
            !native.Ids.SequenceEqual(new[] { 25, 22, 25 }) || !native.Values.SequenceEqual(new[] { 0.875 }))
            throw new InvalidOperationException("The typed request did not preserve its scalar, detached selection or rejection.");

        var axial = new DirectAnalysisParameters(DirectAnalysisParameterType.Axial, 0.72, new[] { 28 });
        native.Reply = true;
        if (!load.AddDirectAnalysisDefinitionParameter(axial) || native.Direction != 2 ||
            !native.Ids.SequenceEqual(new[] { 28 }) || !native.Values.SequenceEqual(new[] { 0.0 }) ||
            !load.AddDirectAnalysisAxialParameter(Array.Empty<int>()) || native.Writes != 3)
            throw new InvalidOperationException("The typed AXIAL request or empty convenience selection changed its contract.");
    }

    internal static void VerifyDirectAnalysisDeletion()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-1 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        if (!load.DeleteDirectAnalysisDefinitionParameter(paramType: DirectAnalysisParameterType.Flex) ||
            native.Direction != 0)
            throw new InvalidOperationException("The FLEX deletion lost the parameter code or acknowledgement.");

        var adapter = (OSLoadAdapter)load;
        native.Reply = false;
        if (adapter.DeleteDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial) ||
            native.Direction != 2)
            throw new InvalidOperationException("The AXIAL deletion lost the parameter code or native rejection.");

        native.Reply = 1;
        if (!adapter.DeleteDirectAnalysisDefinition() || native.Direction.HasValue ||
            !native.Calls.SequenceEqual(new[] { "DeleteDirectAnalysisDefinitionParameter",
                "DeleteDirectAnalysisDefinitionParameter", "DeleteDirectAnalysisDefinition" }))
            throw new InvalidOperationException("The whole-definition deletion did not use the parameterless native route.");
    }

    internal static void VerifyBeamAndUniformSeismicMemberWeights()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var adapter = (OSLoadAdapter)load;
        int[] memberIds = [23, 21, 23];
        int enumerations = 0;
        if (!load.AddSeismicDefMemberWeight(seismicCode: 17, loadType: SeismicMemberLoadType.Concentrated,
                weight: 5.0, startDistance: 1.5, endDistance: 0.0, members: SelectBeams()) ||
            enumerations != 1 || native.SeismicMemberCode != 17 || native.Direction != 2 ||
            !native.Ids.SequenceEqual(memberIds) || !native.Values.SequenceEqual(new[] { 5.0, 1.5, 0.0 }))
            throw new InvalidOperationException("The Beam overload changed the captured member numbers or request.");

        if (!adapter.AddSeismicDefMemberUniformWeight(weight: 2.5, memberIds: memberIds) ||
            native.SeismicMemberCode != 0 || native.Direction != 1 ||
            !native.Ids.SequenceEqual(memberIds) || !native.Values.SequenceEqual(new[] { 2.5, 0.0, 0.0 }))
            throw new InvalidOperationException("The uniform overload did not preserve its full-length or autodetect defaults.");

        native.Reply = false;
        if (load.AddSeismicDefMemberUniformWeight(weight: 3.0, memberIds: memberIds,
                startDistance: 0.25, endDistance: 2.75, seismicCode: 15) ||
            native.SeismicMemberCode != 15 || native.Direction != 1 ||
            !native.Values.SequenceEqual(new[] { 3.0, 0.25, 2.75 }) || native.Writes != 3 ||
            native.Calls.Any(call => call != "AddSeismicDefMemberWeight") ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The uniform overload changed the explicit request or acknowledgement.");

        foreach (Type type in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            var parameters = type.GetMethod(nameof(IOSLoad.AddSeismicDefMemberUniformWeight))!.GetParameters();
            if (!parameters.Skip(2).All(parameter => parameter.IsOptional) ||
                !Equals(parameters[2].DefaultValue, 0.0) || !Equals(parameters[3].DefaultValue, 0.0) ||
                !Equals(parameters[4].DefaultValue, 0))
                throw new InvalidOperationException("The uniform member weight defaults differ from the public contract.");
        }

        IEnumerable<Beam> SelectBeams()
        {
            enumerations++;
            var beam = new Beam();
            foreach (int id in memberIds)
            {
                beam.Id = id;
                yield return beam;
            }
        }
    }

    internal static void VerifySingleJointAndMemberSeismicWeights()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-2006 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        if (load.AddSeismicDefJointWeight(weight: 3.5, nodeId: 20) != -2006 ||
            !native.Ids.SequenceEqual(new[] { 20 }) || !native.Values.SequenceEqual(new[] { 3.5 }))
            throw new InvalidOperationException("The single-node seismic weight did not preserve the arguments or native status.");

        int[] expectedMembers = [23, 21, 23];
        int reads = 0;
        native.Reply = true;
        var adapter = (OSLoadAdapter)load;
        if (!adapter.AddSeismicDefMemberWeight(seismicCode: 17, loadType: SeismicMemberLoadType.Uniform,
                weight: 2.5, startDistance: 0.125, endDistance: 7.25, memberIds: GetMembers()) ||
            reads != 1 || native.SeismicMemberCode != 17 || native.Direction != 1 ||
            !native.Values.SequenceEqual(new[] { 2.5, 0.125, 7.25 }) || !native.Ids.SequenceEqual(expectedMembers))
            throw new InvalidOperationException("The uniform seismic member weight changed the order, code or values.");

        native.Reply = false;
        if (load.AddSeismicDefMemberWeight(seismicCode: 0, loadType: SeismicMemberLoadType.Concentrated,
                weight: 6.0, startDistance: 2.0, endDistance: 0.0, memberIds: expectedMembers) ||
            native.SeismicMemberCode != 0 || native.Direction != 2 || !native.Values.SequenceEqual(new[] { 6.0, 2.0, 0.0 }) ||
            !native.Calls.SequenceEqual(new[] { "AddSeismicDefJointWeight", "AddSeismicDefMemberWeight", "AddSeismicDefMemberWeight" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The concentrated seismic member weight changed the request or acknowledgement.");

        IEnumerable<int> GetMembers()
        {
            reads++;
            foreach (int member in expectedMembers)
                yield return member;
        }
    }

    internal static void VerifySeismicJointWeight()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-8034 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        int[] expected = [20, 10, 20];
        int visits = 0;
        var load = (OSLoadAdapter)wrapper.Load;
        if (load.AddSeismicDefJointWeight(weight: 5.25, nodeIds: expected) != -8034 ||
            !native.Values.SequenceEqual(new[] { 5.25 }) || !native.Ids.SequenceEqual(expected))
            throw new InvalidOperationException("The seismic joint weight request changed the values or the status.");

        native.Reply = true;
        if (wrapper.Load.AddSeismicDefJointWeight(weight: 7.5, nodes: ReadNodes()) != 0 || visits != 1 ||
            !native.Values.SequenceEqual(new[] { 7.5 }) || !native.Ids.SequenceEqual(expected) ||
            !native.Calls.SequenceEqual(new[] { "AddSeismicDefJointWeight", "AddSeismicDefJointWeight" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The node overload did not snapshot and dispatch the intended joint selection.");

        IEnumerable<Node> ReadNodes()
        {
            visits++;
            var node = new Node();
            foreach (int id in expected)
            {
                node.Id = id;
                yield return node;
            }
        }
    }

    internal static void VerifyIbcUpdateAndSelfWeight()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var parameters = new IBCSeismicParameters
        {
            ImportanceFactor = 1.25, ResponseModificationFactorX = 4, ResponseModificationFactorZ = 5,
            SiteClass = 3, PeriodX = 0.7, PeriodZ = 0.9, Latitude = 38.25, Longitude = -122.5,
            CTX = 0.02, CTZ = 0.03, TL = 8, FA = 1.2, FV = 1.7, ExponentX = 0.8, ExponentZ = 0.75
        };
        var keys = new[] { "I", "RX", "RZ", "SCLASS", "PX", "PZ", "LAT", "LONG", "CTX", "CTZ", "TL", "FA", "FV", "XX", "XZ" };
        var values = new[] { 1.25, 4, 5, 3, 0.7, 0.9, 38.25, -122.5, 0.02, 0.03, 8, 1.2, 1.7, 0.8, 0.75 };
        native.OnSeismicParameterUpdate = () => parameters.ExponentZ = double.NaN;
        if (load.ModifySeismicDefinitionParams(parameters: parameters) != 0 ||
            !native.SeismicUpdates.Select(entry => entry.Key).SequenceEqual(keys) ||
            !native.SeismicUpdates.Select(entry => entry.Value).SequenceEqual(values) ||
            native.Writes != keys.Length || native.Calls.Any(call => call != "ModifySeismicDefinitionParams"))
            throw new InvalidOperationException("The IBC update did not preserve the captured keyword order and values.");

        if (!load.AddSeismicDefSelfWeight() || !native.Values.SequenceEqual(new[] { 1.0 }))
            throw new InvalidOperationException("The default self-weight multiplier was not passed through.");

        native.Reply = false;
        if (((OSLoadAdapter)load).AddSeismicDefSelfWeight(weightFactor: 0.5) ||
            !native.Values.SequenceEqual(new[] { 0.5 }) ||
            !native.Calls.Skip(keys.Length).SequenceEqual(new[] { "AddSeismicDefSelfWeight", "AddSeismicDefSelfWeight" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("Seismic self-weight used an unexpected request or acknowledgement.");

        foreach (Type owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            var parameter = owner.GetMethod("AddSeismicDefSelfWeight", [typeof(double)])!.GetParameters().Single();
            if (parameter.Name != "weightFactor" || !parameter.IsOptional || !Equals(parameter.DefaultValue, 1.0))
                throw new InvalidOperationException("The seismic self-weight signature has an unexpected default.");
        }
    }

    internal static void VerifySeismicParameterBatch()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var parameters = new Dictionary<string, double> { ["RF"] = 5, ["ZONE"] = 0.16 };
        var expected = parameters.ToArray();
        native.OnSeismicParameterUpdate = parameters.Clear;

        if (wrapper.Load.ModifySeismicDefinitionParams(parameters: parameters) != 0 ||
            !native.SeismicUpdates.SequenceEqual(expected) || native.Writes != expected.Length ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The seismic batch did not preserve the captured order and values.");
    }

    internal static void VerifyIntegerSeismicDefinitionAndParameterEdit()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-1 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        if (!load.AddSeismicDefinition(code: 12) || !native.Ids.SequenceEqual(new[] { 12, 0 }))
            throw new InvalidOperationException("The numeric definition code or default torsion flag was changed.");

        native.Reply = false;
        var adapter = (OSLoadAdapter)load;
        if (adapter.AddSeismicDefinition(code: 17, accidentalTorsion: 1) || !native.Ids.SequenceEqual(new[] { 17, 1 }))
            throw new InvalidOperationException("Unexpected numeric definition dispatch or Boolean acknowledgement.");

        native.Reply = 0;
        if (adapter.ModifySeismicDefinitionParam(parameterName: "ZONE", value: 0.16) != 0 ||
            native.SeismicParameterName != "ZONE" || !native.Values.SequenceEqual(new[] { 0.16 }) ||
            !native.Calls.SequenceEqual(new[] { "AddSeismicDefinition", "AddSeismicDefinition", "ModifySeismicDefinitionParams" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("Unexpected seismic keyword, value, status or dispatch.");

        foreach (Type owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            var optional = owner.GetMethod("AddSeismicDefinition", [typeof(int), typeof(int)])!.GetParameters()[1];
            if (optional.Name != "accidentalTorsion" || !optional.IsOptional || !Equals(optional.DefaultValue, 0))
                throw new InvalidOperationException("Expected an optional Int32 accidental torsion flag defaulted to zero.");
        }
    }

    internal static void VerifyAsceWind()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var sign = new ASCE7OpenSignData
        {
            StructureType = ASCE7StructureType.LatticeFramework, Height = 12, Width = 7,
            OrientationType = OpenSignOrientationType.Rounded, MemberDiameter = 0.2,
            SolidAreaToGrossAreaRatio = 0.4, NaturalFrequency = 1.5, DampingRatio = 0.03
        };
        var definition = new ASCE7WindDefinitionParameters
        {
            TypeNumber = 9, Publication = ASCE7Publication.ASCE7_16, WindSpeed = 43.5, HeightAboveSeaLevel = 58,
            StructureData = sign, BuildingClassification = ASCE7BuildingClassification.CategoryIV,
            ExposureCategory = ASCE7ExposureCategory.ExposureC, ConsiderEscarpment = true,
            WallType = ASCE7WallType.Leeward, IsFlexible = true,
            EscarpmentData = new WindEscarpmentData(EscarpmentTopographyType.ThreeDimensionalEscarpment, 5, 15, -1),
            Units = WindUnitsConfiguration.CreateMetric(),
            Factors = new WindFactorsConfiguration
            {
                IsKztUserInput = true, IsKdUserInput = true, IsGcpiUserInput = true,
                Kz = 1.1, Kzt = 1.2, I = 1.3, Kd = 0.9, Ke = 0.96, G = 0.85, Cp = -0.7, Gcpi = -0.18
            }
        };
        if (load.AddWindDefinitionASCE7Parameters(parameters: definition) != 0 ||
            !native.Ids.SequenceEqual(new[] { 9, 3, 3, 4, 2, 1, 1, 1 }) ||
            !native.Values.SequenceEqual(new[] { 43.5, 58 }) ||
            !native.Terrain.SequenceEqual(new[] { 2d, 5, 15, -1 }) ||
            !native.Structure.SequenceEqual(new[] { 1d, 12, 7, 0.2, 0.4, 1.5, 0.03 }) ||
            !native.WindUnits.SequenceEqual(new[] { 1, 4, 4, 4, 4, 4, 4, 4 }) ||
            !native.FactorFlags.SequenceEqual(new[] { 0, 1, 0, 1, 0, 0, 0, 1 }) ||
            !native.WindFactors.SequenceEqual(new[] { 1.1, 1.2, 1.3, 0.9, 0.96, 0.85, -0.7, -0.18 }))
            throw new InvalidOperationException("Incorrect ASCE 7 definition arguments or status.");

        native.Reply = 14;
        var profile = new WallWindPressureProfileParameters
        {
            LoadingCode = ASCE7LoadingCode.ASCE7_2002, WindSpeed = 95, StructureData = sign,
            ExposureCategory = ASCE7ExposureCategory.ExposureD, WallType = ASCE7WallType.SideWall
        };
        if (((OSLoadAdapter)load).ComputeWallWindPressureProfile(parameters: profile) != 14 ||
            !native.Ids.SequenceEqual(new[] { 1, 1, 4, 3, 0, 2 }) ||
            !native.Values.SequenceEqual(new[] { 95d }) ||
            !native.WindUnits.SequenceEqual(new[] { 0, 1, 1, 1, 1, 1, 1, 1 }) ||
            !native.Terrain.SequenceEqual(new[] { 1d, 0, 0, 0 }) ||
            !native.Structure.SequenceEqual(new[] { 1d, 12, 7, 0.2, 1.5, 0.03, 0.4 }) ||
            !native.Calls.SequenceEqual(new[] { "AddWindDefinitionASCE7Parameters", "ComputeWallWindPressureProfile" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("Incorrect ASCE 7 profile arguments, dispatch or point count.");
    }

    internal static void VerifyWindDeletion()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-8039 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        if (load.DeleteWindDefinition(typeNo: 7) != -8039)
            throw new InvalidOperationException("Wind deletion failed to preserve the native error code.");

        native.Reply = 0;
        var adapter = (OSLoadAdapter)load;
        if (adapter.DeleteWindDefinition() != 0)
            throw new InvalidOperationException("The optional type number did not preserve the native success status.");

        native.Reply = true;
        if (load.DeleteAllWindDefinitions() != 0 || !native.DeletedWindTypes.SequenceEqual(new[] { 7, 0, 0 }) ||
            !native.Calls.SequenceEqual(Enumerable.Repeat("DeleteWindDefinition", 3)) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("Wind deletion dispatched an unexpected scope, operation or caller thread.");

        foreach (var owner in new[] { typeof(IOSLoad), typeof(OSLoadAdapter) })
        {
            var parameter = owner.GetMethod("DeleteWindDefinition")!.GetParameters().Single();
            if (parameter.Name != "typeNo" || parameter.ParameterType != typeof(int) ||
                !parameter.IsOptional || !Equals(parameter.DefaultValue, 0))
                throw new InvalidOperationException("Wind deletion must retain an optional Int32 type number defaulted to zero.");
        }
    }

    internal static void VerifyWindIntensityPairs()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)0 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        int enumerations = 0;
        var adapter = (OSLoadAdapter)wrapper.Load;

        if (adapter.AddWindIntensity(typeNo: 8, pairs: Profile()) != 0 ||
            native.WindIntensityTypeNumber != 8 ||
            !native.Values.SequenceEqual(new[] { -1.25, 0d, 4.5 }) ||
            !native.WindIntensityHeights.SequenceEqual(new[] { 10.5, 0d, 10.5 }) ||
            enumerations != 1 || !native.Calls.SequenceEqual(new[] { "AddWindIntensity" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The wind pairs did not preserve the profile and native status.");

        IEnumerable<WindIntensityPair> Profile()
        {
            enumerations++;
            yield return new WindIntensityPair(-1.25, 10.5);
            yield return default;
            yield return new WindIntensityPair(4.5, 10.5);
        }
    }

    internal static void VerifyWindIntensityProfile()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-1 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        double[] pressure = [-1.25, 0, 4.5];
        double[] height = [10.5, 0, 10.5];
        int enumerations = 0;

        if (wrapper.Load.AddWindIntensity(typeNo: 7, intensities: Enumerate(pressure), heights: Enumerate(height)) != -1 ||
            native.WindIntensityTypeNumber != 7 || !native.Values.SequenceEqual(pressure) ||
            !native.WindIntensityHeights.SequenceEqual(height) || enumerations != 2 ||
            !native.Calls.SequenceEqual(new[] { "AddWindIntensity" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The wind profile did not preserve pressure-height pairing, status or dispatch.");

        IEnumerable<double> Enumerate(IEnumerable<double> values)
        {
            enumerations++;
            foreach (double value in values)
                yield return value;
        }
    }

    internal static void VerifySingleWindInputs()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)0 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        if (wrapper.Load.AddWindExposure(typeNo: 7, exposureFactor: 0.75, nodeId: 11) != 0 ||
            native.WindExposureTypeNumber != 7 || !native.Ids.SequenceEqual(new[] { 11 }) ||
            native.Values.Single() != 0.75 || !native.Calls.SequenceEqual(new[] { "AddWindExposure" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("Single-node exposure did not send the exact native selection and factor.");

        native.Reply = -1;
        var adapter = (OSLoadAdapter)wrapper.Load;
        if (adapter.AddWindIntensity(typeNo: 8, intensity: -1.25, height: 10.5) != -1 ||
            native.WindIntensityTypeNumber != 8 || !native.Values.SequenceEqual(new[] { -1.25, 10.5 }) ||
            !native.Calls.SequenceEqual(new[] { "AddWindExposure", "AddWindIntensity" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("Wind intensity did not preserve the scalar values, status or owning thread.");
    }

    internal static void VerifyWindExposureSelections()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)0 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        int enumerations = 0;
        int[] requested = [19, 11, 19];
        if (load.AddWindExposure(typeNo: 7, exposureFactor: 0, nodeIds: NodeIds()) != 0 ||
            enumerations != 1 || native.WindExposureTypeNumber != 7 ||
            !native.Ids.SequenceEqual(requested) || native.Values.Single() != 0 ||
            !native.Calls.SequenceEqual(new[] { "AddWindExposure" }))
            throw new InvalidOperationException("The node number overload changed the wind exposure inputs or native dispatch.");

        native.Reply = -1;
        var selectedNode = new Node { Id = 23 };
        var nodes = new[] { selectedNode, new Node { Id = 11 }, selectedNode };
        if (((OSLoadAdapter)load).AddWindExposure(typeNo: 8, exposureFactor: 1.25, nodes: nodes) != -1 ||
            native.WindExposureTypeNumber != 8 || !native.Ids.SequenceEqual(new[] { 23, 11, 23 }) ||
            native.Values.Single() != 1.25 || !native.Calls.SequenceEqual(new[] { "AddWindExposure", "AddWindExposure" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The node-record overload changed the exposure, result or calling thread.");

        IEnumerable<int> NodeIds()
        {
            enumerations++;
            foreach (int id in requested)
                yield return id;
        }
    }

    internal static void VerifyWindDefinition()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)0 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        const string name = "  Roof wind  ";
        if (wrapper.Load.AddWindDefinition(windDefinitionId: 7, definitionName: name) != 0 ||
            native.Ids.Single() != 7 || native.WindDefinitionName != name ||
            !native.Calls.SequenceEqual(new[] { "AddWindDefinition" }) ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("Wind definition changed its input or dispatched unexpected native work.");

        native.Reply = -1;
        if (wrapper.Load.AddWindDefinition(7, "Existing wind") != -1 || native.Writes != 2)
            throw new InvalidOperationException("Wind definition did not preserve the failure status.");
    }

    internal static void VerifySupportSettlementSelections()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)0 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var primary = new LoadCase(7, "Primary settlement", LoadCaseType.PrimaryLoad);
        var reference = new LoadCase(7, "Reference settlement", LoadCaseType.ReferenceLoad);
        var node = new Node { Id = 11 };
        if (!ReferenceEquals(load.AddSupportSettlement(lc: primary, node: node,
                direction: SettlementDirection.Fy, mmSettlement: -2.5), load) ||
            native.ActiveCase != 7 || native.ReferenceActive || native.Writes != 1 ||
            native.Operation != "AddSupportDisplacement" || native.Direction != 2 ||
            native.Ids.Single() != 11 || native.Values.Single() != -0.0025)
            throw new InvalidOperationException("The node settlement changed its case, direction, node ID or scale.");

        int enumerations = 0;
        int[] ids = [19, 11, 19];
        if (!ReferenceEquals(((OSLoadAdapter)load).AddSupportSettlement(lc: reference, nodeIds: Selection(),
                direction: SettlementDirection.Fz, mmSettlement: 4.5), load) ||
            native.ActiveCase != 7 || !native.ReferenceActive || native.Writes != 2 ||
            native.Direction != 3 || native.Values.Single() != 0.0045 ||
            !native.Ids.SequenceEqual(ids) || enumerations != 1 ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The batch settlement changed its case, enumeration, selection, scale or thread.");

        int nodeEnumerations = 0;
        if (!ReferenceEquals(load.AddSupportSettlement(lc: primary, nodes: NodeSelection(),
                direction: SettlementDirection.Fx, mmSettlement: -1.5), load) ||
            native.ActiveCase != 7 || native.ReferenceActive || native.Writes != 3 ||
            native.Direction != 1 || native.Values.Single() != -0.0015 ||
            !native.Ids.SequenceEqual(ids) || nodeEnumerations != 1 ||
            native.WriteThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("The node-record settlement did not snapshot the ordered selection and dispatch it once.");

        IEnumerable<Node> NodeSelection()
        {
            nodeEnumerations++;
            var item = new Node();
            foreach (int id in ids)
            {
                item.Id = id;
                yield return item;
            }
        }

        IEnumerable<int> Selection()
        {
            enumerations++;
            foreach (int id in ids)
                yield return id;
        }
    }

    internal static void VerifyThreadCountTemperatureAndSupportSettlement()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)0 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        int callerThread = Environment.CurrentManagedThreadId;
        if (!ReferenceEquals(load.AddAxialThermalGradientTo(loadCaseId: 7, entities: [21, 13, 21],
                axialThermalGradient: -12.5, nThreads: 4), load) ||
            native.ReferenceActive || native.ActiveCase != 7 || native.Writes != 1 ||
            native.WriteThreadId != callerThread || native.Operation != "AddTemperatureLoad" ||
            !native.Ids.SequenceEqual(new[] { 21, 13, 21 }) ||
            !native.Values.SequenceEqual(new[] { -12.5, 0d, 0d }))
            throw new InvalidOperationException("The thread-count temperature assignment must dispatch once on the owning thread.");

        var reference = new LoadCase(7, "Settlement reference", LoadCaseType.ReferenceLoad);
        if (!ReferenceEquals(((OSLoadAdapter)load).AddSupportSettlement(lc: reference, nodeId: 11,
                direction: SettlementDirection.Fy, mmSettlement: -2.5), load) ||
            !native.ReferenceActive || native.ActiveCase != 7 || native.Writes != 2 ||
            native.WriteThreadId != callerThread || native.Operation != "AddSupportDisplacement" ||
            native.Direction != 2 || native.Ids.Single() != 11 || native.Values.Single() != -0.0025)
            throw new InvalidOperationException("Support settlement changed its case family, node, direction, scale or thread.");
    }

    internal static void VerifyAxialTemperature()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)0 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        int[] selection = [21, 13, 21];
        if (!ReferenceEquals(load.AddAxialThermalGradientTo(loadCaseId: 7, entities: selection, axialThermalGradient: -12.5), load) ||
            native.ReferenceActive || native.ActiveCase != 7 || native.Writes != 1 ||
            native.Operation != "AddTemperatureLoad" || ReferenceEquals(selection, native.Ids) ||
            !native.Ids.SequenceEqual(selection) || !native.Values.SequenceEqual(new[] { -12.5, 0d, 0d }))
            throw new InvalidOperationException("The primary temperature assignment changed its case, selection or temperature fields.");

        int enumerations = 0;
        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
        if (!ReferenceEquals(concrete.AddAxialThermalGradientTo(loadCase: reference, entities: ReferenceSelection(), axialThermalGradient: 22), load) ||
            !native.ReferenceActive || native.ActiveCase != 7 || native.Writes != 2 || enumerations != 1 ||
            !native.Ids.SequenceEqual(new[] { 21, 13 }) || !native.Values.SequenceEqual(new[] { 22d, 0d, 0d }))
            throw new InvalidOperationException("The reference temperature assignment changed its family, enumeration or temperature fields.");

        IEnumerable<int> ReferenceSelection()
        {
            enumerations++;
            yield return 21;
            yield return 13;
        }
    }

    internal static void VerifySelfWeightWithThreadCount()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        int[] ids = [21, 13, 21];
        if (!ReferenceEquals(load.AddSelfweightInXYZTo(loadCaseId: 7, entities: ids, nThreads: 4), load) ||
            native.ReferenceActive || native.ActiveCase != 7 || native.Writes != 1 ||
            native.Operation != "AddSelfWeightInXYZToGeometry" || native.Direction != 2 ||
            native.Values.Single() != -1 || ReferenceEquals(native.Ids, ids) || !native.Ids.SequenceEqual(ids))
            throw new InvalidOperationException("The thread-count overload must submit one selected primary self-weight assignment.");
    }

    internal static void VerifySelectedSelfWeight()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad load = wrapper.Load;
        var concrete = (OSLoadAdapter)load;
        int[] ids = [21, 13, 21];
        if (!ReferenceEquals(load.AddSelfweightInXYZTo(loadCaseId: 7, lcType: LoadCaseType.PrimaryLoad, entities: ids), load) ||
            native.ReferenceActive || native.ActiveCase != 7 || native.Writes != 1 ||
            native.Operation != "AddSelfWeightInXYZToGeometry" || native.Direction != 2 || native.Values.Single() != -1 ||
            ReferenceEquals(native.Ids, ids) || !native.Ids.SequenceEqual(ids))
            throw new InvalidOperationException("The primary self-weight assignment changed its activation or argument contract.");

        native.Reply = (short)-1;
        if (!ReferenceEquals(concrete.AddSelfweightInXYZTo(7, LoadCaseType.ReferenceLoad, ids, SelfWeightDirection.GlobalZ, 0.5), load) ||
            !native.ReferenceActive || native.Writes != 2 || native.Direction != 3 || native.Values.Single() != 0.5)
            throw new InvalidOperationException("The reference self-weight assignment changed its activation or argument contract.");
    }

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

    internal static void VerifyBatches()
    {
        var native = new SingleLoadAssignmentNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad adapter = wrapper.Load;
        var concrete = (OSLoadAdapter)adapter;
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
        var end = new Beam { Id = 21 };
        var start = new Beam { Id = 13 };
        var definition = new MemberConcentratedLoad(LoadDirection.GlobalY, -3, 1.2, -0.25);

        if (!ReferenceEquals(adapter.AddMemberLoad(lc: primary, beams: new[] { end, start, end }, ml: definition), adapter) ||
            native.Writes != 1 || !native.Ids.SequenceEqual(new[] { 21, 13 }) || native.ReferenceActive)
            throw new InvalidOperationException("The installed batch did not write the ordered distinct selection once.");

        var groups = adapter.GetMemberLoadsGroupedByLoadCase(new[] { start, end }, new[] { primary, reference });
        native.Calls.Clear();
        if (!ReferenceEquals(concrete.AddMemberLoadsFromGroupsByLoadCase(grouped: groups), adapter) ||
            native.Writes != 5 || !native.ReferenceActive ||
            !native.MemberSelections.Select(ids => string.Join(",", ids)).SequenceEqual(new[] { "21,13", "13,21", "13", "13,21", "13" }) ||
            !native.Calls.Where(call => call.StartsWith("activate ", StringComparison.Ordinal)).SequenceEqual(
                new[] { "activate primary 7", "activate reference 7" }) ||
            start.MemberLoadItems.Count != 4 || end.MemberLoadItems.Count != 2)
            throw new InvalidOperationException("The installed grouped write changed assignment order, case family or managed results.");
    }

    internal static void VerifyRepeat()
    {
        var native = new SingleLoadAssignmentNative { PrimaryCaseIds = [3, 5, 7], Reply = 1 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var factors = new Dictionary<int, double> { [5] = -1.25, [3] = 0 };
        var load = wrapper.Load;
        if (!ReferenceEquals(load.AddRepeatLoadsTo(7, factors), load) ||
            native.Operation != "AddRepeatLoad" || native.Writes != 1 || native.ReferenceActive ||
            native.ActiveCase != 7 || !native.Ids.SequenceEqual(new[] { 5, 3 }) ||
            !native.Values.SequenceEqual(new[] { -1.25, 0 }))
            throw new InvalidOperationException("Repeat load IDs, paired factors, activation or dispatch changed.");
    }

    internal static void VerifyNodalGroupsAndReferences()
    {
        var native = new SingleLoadAssignmentNative
        {
            Replacement =
            [
                new[] { 1.25, 1.25 }, new[] { -2.5, -2.5 }, new[] { 3d, 3d },
                new[] { -4d, -4d }, new[] { 0d, 0d }, new[] { 6d, 6d }
            ]
        };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        IOSLoad adapter = wrapper.Load;
        var concrete = (OSLoadAdapter)adapter;
        var primary = new LoadCase(7, "Primary", LoadCaseType.PrimaryLoad);
        var reference = new LoadCase(7, "Reference", LoadCaseType.ReferenceLoad);
        var nodes = new[] { new Node { Id = 21 }, new Node { Id = 11 } };
        var grouped = adapter.GetNodalLoadsGroupedByLoadCase(nodes, new[] { primary, reference });

        native.Calls.Clear();
        if (!ReferenceEquals(adapter.AddNodalLoadsFromGroupsByLoadCase(grouped: grouped), adapter) ||
            native.Writes != 4 || !native.ReferenceActive ||
            native.NodeSelections.Count != 4 || native.NodeSelections.Any(ids => !ids.SequenceEqual(new[] { 21, 11 })) ||
            !native.Values.SequenceEqual(new[] { 1.25, -2.5, 3, -4, 0, 6 }) ||
            !native.Calls.Where(call => call.StartsWith("activate ", StringComparison.Ordinal)).SequenceEqual(
                new[] { "activate primary 7", "activate reference 7" }) ||
            nodes.Any(node => node.NodalLoadItems.Count != 4))
            throw new InvalidOperationException("The installed grouped nodal write changed order, repeated groups, case family or load data.");

        var factors = new Dictionary<int, double> { [17] = -1.25, [7] = 0 };
        if (!ReferenceEquals(concrete.AddReferenceLoadsTo(loadCaseId: 7, loadCaseNumberFactorPairs: factors), adapter) ||
            native.Writes != 5 || native.ReferenceActive || native.ActiveCase != 7 ||
            native.Operation != nameof(SingleLoadAssignmentNative.AddReferenceLoad) ||
            !native.Ids.SequenceEqual(new[] { 17, 7 }) || !native.Values.SequenceEqual(new[] { -1.25, 0 }) ||
            !native.Calls.TakeLast(4).SequenceEqual(new[] { "activate primary 7", "active number", "AddReferenceLoad", "active number" }))
            throw new InvalidOperationException("The installed reference load write changed the pairing, native acknowledgement or target case family.");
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
