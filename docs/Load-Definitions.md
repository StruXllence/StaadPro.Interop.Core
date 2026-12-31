# Load definitions

`GetLoadEnvelopeDetail(int envId)` and `GetAllLoadEnvelopeDetails()` return detached editable `LoadEnvelopeDetail` records through `ILoadEnvelopeDetail`. Each record contains `Id`, `EnvelopType`, the separately stored `LoadCasesCount` and a newly owned `HashSet<int>` of `LoadCaseIds`. Classification codes retain `LoadEnvelopType` values None=0, Stress=1, Serviceability=2, Column=3, Connection=4, Strength=5 and Temporary=6.

The direct envelope query requires a positive ID and calls native `GetLoadEnvelopeDetails` with unwritten Int32 sentinels. Type/count must be written and valid, and the return must be integer 1. Boolean true is rejected for this documented long return. Membership count is bounded to 100,000. A valid zero count returns an empty set without fetching membership. For a positive count, `GetLoadListfromLoadEnvelope` must return integer 1 and provide an exact-length rank-one Int32 array with positive unique written IDs. Replacement arrays and nonzero lower bounds are accepted. Classification/count are re-read after the membership fetch and must match. A missing native ID, unwritten output or malformed response throws.

The all-envelope query uses the existing qualified envelope inventory, then reads each detail eagerly. Empty inventory returns a fresh empty set and skips details. In addition to per-count bounds, the sum of memberships for the whole query is limited to 100,000. Remaining budget is checked after each detail count and before its membership allocation/fetch. Valid empty envelopes are retained. Errors return no partial set. Record and membership set order is unspecified.

`LoadEnvelopeDetail` uses the existing managed property store and raises property notifications. Editing it does not update STAAD. Mutating `LoadCaseIds` does not raise a property notification or synchronize `LoadCasesCount`. Manual constructors/setters store supplied values without native validation. Default/three-argument construction supplies a fresh empty set; the four-argument constructor retains the supplied set reference. Native queries always supply independent validated sets. Envelope classification/membership reads do not resolve case titles/factors or compute extrema.

## Ordinary combination coefficients

`GetLoadCombination(int id)` retains the original positive-ID signature and returns a detached `StaadLoadCombination`. Its base `LoadCombination` implements `ILoadCombination` and supplies immutable constructor identity/title. `Factors` is an editable `IDictionary<ILoadCase,double>` containing dimensionless signed coefficients and independently read primary metadata.

The reader first qualifies `GetNoOfLoadAndFactorPairsForCombination` as an integral count between zero and 100,000. Zero returns null and skips inventories, title and factor fetches. For a positive count the requested ID must belong to the combination inventory, and its title must be a literal native string. `GetLoadAndFactorForCombination` must return Boolean true or integral one. Source IDs require exact-length rank-one Int32 storage with unique positive written values. Coefficients require rank-one Double storage with every ordinary pair written and finite. Negative, zero and positive coefficients are preserved. Replacements and nonzero lower bounds are supported.

Bentley's native contract allows an extra overall multiplier for SRSS. The reader allocates a Double buffer with one extra NaN sentinel slot. An exact pair-count replacement array is accepted. If an extra slot contains a returned overall value, the method throws `NotSupportedException` because `StaadLoadCombination` has no field for that multiplier. Ordinary responses leave the extra sentinel unwritten. No overall coefficient is silently dropped and no combination result is calculated.

After array qualification the pair count is re-read and must match. The complete primary metadata inventory is read once to resolve all source IDs. Missing primary IDs and metadata failures, including errors for another primary case, throw. Source cases are qualified as PrimaryLoad; reference/repeat/nested-combination semantics are not inferred. Returned keys use `LoadCase` equality and hashing on Id, CaseType and Type. Remove/reinsert a key before editing those fields. Dictionary changes and metadata edits do not submit native updates. Manual construction creates a fresh empty factor dictionary and performs no native access.

~~~csharp
var envelope = wrapper.Load.GetLoadEnvelopeDetail(9);
Console.WriteLine(envelope.Id + ": " + envelope.EnvelopType);
foreach (int id in envelope.LoadCaseIds) Console.WriteLine(id);
foreach (var item in wrapper.Load.GetAllLoadEnvelopeDetails())
    Console.WriteLine(item.Id + ": " + item.LoadCasesCount);
var combination = wrapper.Load.GetLoadCombination(201);
if (combination != null)
    foreach (var pair in combination.Factors)
        Console.WriteLine(pair.Key.Id + " x " + pair.Value);
~~~

All calls use the existing shared Load operation lease on the constructing COM thread, including validation and result qualification. Refresh invalidates captured adapters. Stale/manual-noncurrent adapters, other threads and reentrant Root/Load/Output/lifecycle calls are rejected. Original exceptions/HRESULTs propagate, and synchronous COM can block. Rechecks detect some changes but cannot make these sequential reads atomic with external model edits. There is no implicit activation, analysis, save, conversion, retry or native mutation.

Managed tests and an installed NuGet consumer verify statuses, buffers, bounds, rechecks, ownership, metadata, signatures and expanded XML/examples. No live native definition read or new native-build/engineering acceptance was performed.

## Create load combinations

Use `CreateLoadCombinations(loadCombinations)` with editor records that refer to existing primary cases. For example, `new EditorLoadCombination(201, "Strength", "17 1.5 41 -0.75")` uses signed factors for cases 17 and 41. The wrapper checks that combination numbers are free and that all source case numbers exist before creating any combination. [Bentley combination definition documentation](https://prd-aws-docs.bentley.com/LiveContent/web/STAAD.Pro-v2025.0.0/Help/en/topics/Modeling_Mode/t-stpst_Define_New_Load_Combination_Manual.html).

The method skips null and blank definitions and definitions with zero case numbers or factors. An empty or null sequence makes no writes. OpenSTAAD must acknowledge each new number and each added factor, and the final combination inventory must contain the new numbers. A failing write can leave earlier combinations or a partially populated combination in the model. Inspect the model before retrying and save separately.

## Add a wind definition

Call `AddWindDefinition(windDefinitionId, definitionName)` to register a wind definition and its comment. Supply a positive type number and nonblank text without embedded NUL characters. The wrapper sends the text as supplied and returns the native integer status. Bentley documents `0` for success and `-1` for a general error.

~~~csharp
int status = wrapper.Load.AddWindDefinition(windDefinitionId: 7, definitionName: "Longitudinal wind");
System.Console.WriteLine(status);
~~~

## Assign wind exposure

Call `AddWindExposure` with an existing wind definition number, a finite nonnegative factor, and an analytical node number, a sequence of node numbers or a sequence of `Node` records. STAAD.Pro uses the factor in the influence-area calculation for exposed joints. The adapter validates the entire selection, submits it in one call and returns the native integer status. Check for `0` before using the updated definition. [Bentley wind load specification](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2026.0.0/Help/en/topics/Commands_TechRef/r-stpst_Definition_of_Wind_Load.html).

~~~csharp
int exposureStatus = wrapper.Load.AddWindExposure(typeNo: 7, exposureFactor: 0.75, nodeIds: new[] { 11, 19 });
System.Console.WriteLine(exposureStatus);
~~~

## Add wind intensity at a height

Call `AddWindIntensity` with an existing wind definition number, a finite pressure in the current force-per-area units and a finite, nonnegative height in the current length units. OpenSTAAD receives one scalar pair and returns its integer status. Check each result, inspect the definition before retrying a failure and save the model explicitly.

~~~csharp
int windIntensityStatus = wrapper.Load.AddWindIntensity(typeNo: 7, intensity: 1.24, height: 10.0);
System.Console.WriteLine(windIntensityStatus);
int nodeExposureStatus = wrapper.Load.AddWindExposure(typeNo: 7, exposureFactor: 0.75, nodeId: 11);
System.Console.WriteLine(nodeExposureStatus);
~~~

## Add wind pressures at multiple heights

Pass matching sequences to `AddWindIntensity(typeNo, intensities, heights)` when you have a pressure profile. All pressures must be finite and all heights finite and nonnegative. The adapter preserves the supplied pressure-height pairs, order and repeated elevations and sends the two arrays in one call. Both arrays use the model's input units. STAAD determines which elevations it accepts.

~~~csharp
int profileStatus = wrapper.Load.AddWindIntensity(typeNo: 7, intensities: new[] { 0.8, 1.24 }, heights: new[] { 0.0, 10.0 });
System.Console.WriteLine(profileStatus);
~~~

Use `AddWindIntensity(typeNo, pairs)` with `WindIntensityPair` values when your application stores each pressure together with its height. The adapter enumerates once, preserves the order, and sends one pressure array and one height array. Use the parallel-sequence overload when the values are already in separate collections.

~~~csharp
var pairedWindProfile = new[]
{
    new StaadPro.Interop.Core.Models.Loads.Wind.WindIntensityPair(0.8, 0),
    new StaadPro.Interop.Core.Models.Loads.Wind.WindIntensityPair(1.24, 10)
};
int pairedProfileStatus = wrapper.Load.AddWindIntensity(typeNo: 7, pairs: pairedWindProfile);
System.Console.WriteLine(pairedProfileStatus);
~~~

## ASCE 7 wind inputs

Use `AddWindDefinitionASCE7Parameters` to generate the parameters of a numbered wind definition. Supply the wind speed and dimensions in the units specified on the request. `CreateMetric()` selects m/s and metres. The default `CreateImperial()` selects mph and feet. Changing the unit codes leaves the numbers unchanged. Use zero ground elevation for publications before 2016.

The following example uses the same geometry for a 2016 definition and a separate 2005/2010 profile calculation. Replace the example inputs with the values for your model. Only the first call targets definition 7.

~~~csharp
var windBuilding = new StaadPro.Interop.Core.Models.Loads.Wind.ASCE7BuildingData
{
    Height = 12, LengthAlongWindDirection = 30, WidthNormalToWindDirection = 18
};
var windUnits = StaadPro.Interop.Core.Models.Loads.Wind.WindUnitsConfiguration.CreateMetric();
var windParameters = new StaadPro.Interop.Core.Models.Loads.Wind.ASCE7WindDefinitionParameters
{
    TypeNumber = 7, Publication = ASCE7Publication.ASCE7_16, WindSpeed = 42,
    StructureData = windBuilding, Units = windUnits
};
int windParameterStatus = wrapper.Load.AddWindDefinitionASCE7Parameters(windParameters);
if (windParameterStatus != 0)
    throw new InvalidOperationException($"Wind definition status {windParameterStatus}");

int wallPointCount = wrapper.Load.ComputeWallWindPressureProfile(
    new StaadPro.Interop.Core.Models.Loads.Wind.WallWindPressureProfileParameters
    {
        LoadingCode = ASCE7LoadingCode.ASCE7_2005_2010, WindSpeed = 35,
        StructureData = windBuilding, Units = windUnits, WallType = ASCE7WallType.Windward
    });
if (wallPointCount < 0)
    throw new InvalidOperationException($"Wind profile status {wallPointCount}");
Console.WriteLine($"Generated {wallPointCount} points.");
~~~

Set the corresponding user-input flag for each manual factor. For example, set `Factors.IsKdUserInput` together with `Factors.Kd`. For signs and lattice frameworks supply solidity as a fraction. For trussed towers use a percentage. A partially open enclosure needs the 2016 definition. Earlier editions distinguish open, partially enclosed and enclosed buildings.

`ComputeWallWindPressureProfile` returns the count of height and intensity pairs. Pressure values are separate from this result. A general error returns `-1`. The definition call returns zero on success and preserves integer error codes. A Boolean success also returns zero and a Boolean failure throws. Check the model after an error and save edits separately. Verify the selected inputs and results in your STAAD.Pro version. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

## ASCE 7-2016 wall pressure profiles

Call `ComputeWallWindPressureProfileASCE72016` with the structure data, wind speed and ground elevation in the selected units. Ground elevation contributes to the Ke calculation. The profile call uses the same building enclosure and tank cross-section codes as the earlier profile call. For a partially open building, use the separate `AddWindDefinitionASCE7Parameters` method with the 2016 publication.

~~~csharp
var profile2016 = new StaadPro.Interop.Core.Models.Loads.Wind.ASCE72016WallWindPressureProfileParameters
{
    WindSpeed = 40,
    HeightAboveSeaLevel = 120,
    Units = windUnits,
    StructureData = windBuilding
};
int points2016 = wrapper.Load.ComputeWallWindPressureProfileASCE72016(parameters: profile2016);
if (points2016 < 0)
    throw new InvalidOperationException($"Wind profile status {points2016}");
Console.WriteLine($"Generated {points2016} points.");
~~~

This example reuses the metric structure inputs above. The result is a point count. To add known pressure and height pairs to a wind definition, use `AddWindIntensity`. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

## Add a seismic definition

Use `AddSeismicDefinition(code, considerAccidentalTorsion)` to create the default definition for a `SeismicCode`. Omitting the second argument leaves accidental torsion off. Configure code-specific parameters and seismic weights separately after creation. The NRC 2020 code is available through the reviewed 25.00.01.424 and 26.00.00.340 native builds.

~~~csharp
bool seismicDefinitionAdded = wrapper.Load.AddSeismicDefinition(
    code: StaadPro.Interop.Core.Models.Loads.Seismic.SeismicCode.IS1893_2016,
    considerAccidentalTorsion: true);
if (!seismicDefinitionAdded)
    throw new InvalidOperationException("OpenSTAAD declined the seismic definition.");
~~~

Check the result before making other model changes. A false acknowledgement is returned as false. A malformed acknowledgement throws. Save the model explicitly after reviewing the definition and its parameters. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

## Work with numeric seismic definition codes

Call `AddSeismicDefinition(code: 12)` to create a default IS 1893-2016 definition using its native number. Supply `accidentalTorsion: 1` to include accidental torsion or omit the argument to use zero. The numeric and typed overloads both use `SeismicCode` as the definition code table and apply the same native version check for NRC 2020.

~~~csharp
bool numericDefinitionAdded = wrapper.Load.AddSeismicDefinition(code: 12);
if (!numericDefinitionAdded)
    throw new InvalidOperationException("OpenSTAAD declined the seismic definition.");

// Use the inputs for your project. The number here is an example.
int seismicParameterStatus = wrapper.Load.ModifySeismicDefinitionParam(parameterName: "ZONE", value: 0.16);
if (seismicParameterStatus != 0)
    throw new InvalidOperationException($"Seismic parameter status {seismicParameterStatus}");
~~~

Use a keyword from the definition's seismic code table and a finite value in the applicable units. Keywords use uppercase ASCII letters and digits, beginning with a letter. The adapter sends one update. Zero means success and native integer error codes are preserved. A Boolean acknowledgement yields zero for success or `-1` for failure. Review the definition before saving. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

## Update a batch of seismic parameters

Use `ModifySeismicDefinitionParams` when you already have multiple keyword and value pairs for an existing seismic definition. The adapter validates all entries and snapshots their enumeration order before it writes. An empty dictionary returns zero without sending an update.

~~~csharp
var loadedSeismicParameters = new System.Collections.Generic.Dictionary<string, double>
{
    ["ZONE"] = 0.16,
    ["RF"] = 5
};
int batchStatus = wrapper.Load.ModifySeismicDefinitionParams(parameters: loadedSeismicParameters);
System.Console.WriteLine(batchStatus);
~~~

The batch stops at the first nonzero native status or exception. Earlier writes can remain in the model. Check the definition before retrying. Use `ModifySeismicDefinitionParam` if you have one setting.

## Update IS 1893 seismic parameters

Use `IS1893_2016SeismicParameters` or `IS1893_2002SeismicParameters` with the corresponding definition already present in STAAD.Pro. The overloads send a batch of finite keyword values and return zero for success or the first nonzero status. The 2016 model also sends each configured `SA`, `DF`, `HT`, `DX` and `DZ` value.

~~~csharp
// Use the matching model and replace the defaults with the inputs for your project.
var parameters2016 = new StaadPro.Interop.Core.Models.Loads.Seismic.IS1893_2016SeismicParameters();
var parameters2002 = new StaadPro.Interop.Core.Models.Loads.Seismic.IS1893_2002SeismicParameters();

bool use2016Definition = true;
int typedBatchStatus = use2016Definition
    ? wrapper.Load.ModifySeismicDefinitionParams(parameters: parameters2016)
    : wrapper.Load.ModifySeismicDefinitionParams(parameters: parameters2002);
Console.WriteLine(typedBatchStatus);
~~~

Review the default and optional values before calling the overload for your definition. Use seconds for periods, a fraction for damping, and current model length units for distances and elevations. Both models include `DT` and `GL`. Bentley documents that `GL` takes precedence over `DT`, `SA` over `SS`, and `DF` over `DM` when both alternatives are present. Use `ToParameterDictionary()` and the dictionary overload to control the submitted keywords. Review the existing definition because prior settings can still affect the calculation. [IS 1893-2016 technical reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v21/en/STD_DEFINE_IS1893_2016.html) · [IS 1893-2002/2005 technical reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v21/en/STD_DEFINE_1893.html).

The batch stops on the first nonzero status or exception. Earlier writes may remain applied. Review the resulting definition before saving.

## Update IBC seismic parameters

Use `IBCSeismicParameters` with the corresponding IBC 2006, 2012, 2015 or 2018 definition already present. The overload submits every configured keyword through the validated batch update. Choose one site input for the definition. Use a ZIP code, a latitude and longitude pair, or an SS and S1 pair. Leave the optional site fields unset to keep those keywords out of the request. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

~~~csharp
// Use the coefficients for the model's existing IBC definition.
var ibcParameters = new StaadPro.Interop.Core.Models.Loads.Seismic.IBCSeismicParameters
{
    SS = 1.0,
    S1 = 0.4
};
int ibcStatus = wrapper.Load.ModifySeismicDefinitionParams(parameters: ibcParameters);
System.Console.WriteLine(ibcStatus);
~~~

Review the definition if a status is nonzero. Earlier writes may still be present. Use `ToParameterDictionary()` and the dictionary overload to send a specific set of keywords.

## Add self-weight to a seismic definition

Use `AddSeismicDefSelfWeight` after creating or opening the applicable seismic definition. The optional dimensionless multiplier defaults to 1.0. Check the acknowledgment and review the existing seismic weights before repeating an addition. Save the model explicitly when the definition is complete.

~~~csharp
bool addedSeismicSelfWeight = wrapper.Load.AddSeismicDefSelfWeight(weightFactor: 0.5);
System.Console.WriteLine(addedSeismicSelfWeight);
~~~

## Add joint weight to a seismic definition

Use `AddSeismicDefJointWeight` to assign a joint weight to each supplied analytical node in the existing seismic definition. Express the weight in the model's current force units. Pass the node numbers or pass existing `Node` instances to use their IDs. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

~~~csharp
// Either overload submits the same request given the same node IDs.
int jointWeightStatus = wrapper.Load.AddSeismicDefJointWeight(weight: 5.0, nodeIds: new[] { 10, 20 });
System.Console.WriteLine(jointWeightStatus);
~~~

An empty selection returns zero without adding an entry. Nonempty requests preserve the selection order. Check any nonzero status and inspect the seismic definition before retrying.

## Add seismic weight to one node or a member selection

Use the single-node `AddSeismicDefJointWeight` overload for a weight in the model's current force units. Use `AddSeismicDefMemberWeight` to submit a distributed or concentrated weight for one or more analytical members. For a uniform load, specify force per unit length and measure both bounds from each member's start node. Two zero bounds apply the weight over each full member. For a concentrated weight, supply force, place it with `startDistance` and use zero for `endDistance`. [STAAD.Pro seismic weight reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20Help-v20/en/GUID-5F7BAE6D-1809-464B-A0CF-8D8EC434F0F5.html).

Use `seismicCode: 0` to select the existing seismic definition automatically. When supplying an explicit code, use the member-weight table for the installed OpenSTAAD version. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

~~~csharp
int singleJointWeightStatus = wrapper.Load.AddSeismicDefJointWeight(weight: 5.0, nodeId: 10);
bool memberWeightAdded = wrapper.Load.AddSeismicDefMemberWeight(
    seismicCode: 0, loadType: StaadPro.Interop.Core.Models.Loads.Seismic.SeismicMemberLoadType.Uniform,
    weight: 2.0, startDistance: 0.0, endDistance: 0.0, memberIds: new[] { 21, 22 });
System.Console.WriteLine(singleJointWeightStatus);
System.Console.WriteLine(memberWeightAdded);
~~~

The joint write returns zero on success. The member write returns a Boolean acknowledgement and accepts an empty selection as a no-op. Review the model's seismic definition before retrying a write or saving.

## Add seismic member weight from beams or with uniform defaults

Pass an `IEnumerable<Beam>` to `AddSeismicDefMemberWeight` when a member selection is already available as entities. The adapter uses the analytical member numbers in that selection. For uniform weight with member numbers, `AddSeismicDefMemberUniformWeight` defaults to the full member length and automatic detection of the current seismic definition. Express uniform weight as force per unit length in the model's current units. [Bentley seismic weight reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro-v2026.0.1/Help/en/topics/Commands_TechRef/c-stpst_Definitions_for_Static_Force_Procedures_for_Seismic_Analysis.html).

~~~csharp
var selectedWeightBeams = new[] { new StaadPro.Interop.Core.Entities.Beam { Id = 21 } };
bool beamWeightAdded = wrapper.Load.AddSeismicDefMemberWeight(
    seismicCode: 0, loadType: StaadPro.Interop.Core.Models.Loads.Seismic.SeismicMemberLoadType.Concentrated,
    weight: 6.0, startDistance: 2.0, endDistance: 0, members: selectedWeightBeams);
bool uniformWeightAdded = wrapper.Load.AddSeismicDefMemberUniformWeight(weight: 2.0, memberIds: new[] { 22 });
System.Console.WriteLine(beamWeightAdded);
System.Console.WriteLine(uniformWeightAdded);
~~~

For partial uniform weight, specify both distances from the start node in the model's current length units. Check the Boolean acknowledgement after either call.

## Add concentrated member weight and seismic wall area

Use `AddSeismicDefMemberConcentratedWeight` to apply a point weight at a distance from each selected member's start node. The default member-weight code, zero, lets OpenSTAAD detect the current seismic definition. `AddSeismicDefWallArea` accepts consecutive wall length and thickness pairs for global X or Z in an existing IS 1893-2016 definition. The wall-area call's documented type number is 15. Use current model force and length units. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

~~~csharp
bool pointWeightAdded = wrapper.Load.AddSeismicDefMemberConcentratedWeight(
    weight: 6.0, distance: 2.0, memberIds: new[] { 21, 22 });
int wallAreaStatus = wrapper.Load.AddSeismicDefWallArea(
    typeNo: 15, direction: "X", dimensions: new[] { 3.0, 0.20, 4.0, 0.25 });
System.Console.WriteLine(pointWeightAdded);
System.Console.WriteLine(wallAreaStatus);
~~~

The wall-area call returns zero on success and preserves integer error statuses. Use a separate call for each direction.

## Add typed wall areas and an extended response spectrum

The typed `AddSeismicDefWallArea` overload accepts `SeismicWallDirection` and one `SeismicWallDimension` per wall. The adapter sends finite positive length and thickness values in the order supplied. An empty sequence returns zero without sending a request. Existing definitions use the native code, which is `15` for the documented IS 1893-2016 wall-area call. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

Use `AddResponseSpectrumLoadEx` after activating the intended load case. Supply the code, modal combination and primary keywords required by the selected spectrum. Use generation parameters for a generated spectrum or supply a custom curve. The following values illustrate the managed call shape. Use the periods and spectral ordinates appropriate to the model's approved loading specification.

~~~csharp
var walls = new[]
{
    new StaadPro.Interop.Core.Models.Loads.Seismic.SeismicWallDimension(3.0, 0.20),
    new StaadPro.Interop.Core.Models.Loads.Seismic.SeismicWallDimension(4.0, 0.25)
};
int wallStatus = wrapper.Load.AddSeismicDefWallArea(15,
    StaadPro.Interop.Core.Models.Loads.Seismic.SeismicWallDirection.Z, walls);

var spectrum = new StaadPro.Interop.Core.Models.Loads.Seismic.ResponseSpectrumLoadExParameters()
    .WithDirection(x: 1).WithDamping(0.05);
spectrum.CustomSpectrumData = new()
{
    new StaadPro.Interop.Core.Models.Loads.Seismic.SpectrumCurvePoint(0.10, 0.25),
    new StaadPro.Interop.Core.Models.Loads.Seismic.SpectrumCurvePoint(0.20, 0.30)
};
bool spectrumAccepted = wrapper.Load.AddResponseSpectrumLoadEx(spectrum);
System.Console.WriteLine($"Wall status {wallStatus}, spectrum accepted {spectrumAccepted}");
~~~

The spectrum request preserves the period and ordinate order, uses double precision and uppercases STAAD keywords. The acknowledgement reports whether OpenSTAAD accepted the request. Save and run analysis explicitly.

## Submit spectrum arrays and Direct Analysis parameters

The array overload of `AddResponseSpectrumLoadEx` pairs each primary keyword with its value by index. The native code and combination selectors use the same number tables as the parameter-object overload. Supply generation keywords and values together or pass alternating periods and ordinates for a custom curve. Empty optional arrays are treated as omitted. The intended load case must be active.

Use `AddDirectAnalysisDefinitionParameter` with the analytical member IDs from the acquired model. FLEX accepts a finite factor. AXIAL uses the zero default. An empty member sequence succeeds without a write. The example illustrates the API shape. Use values appropriate to the model and loading specification. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

~~~csharp
bool spectrumAcceptedByArray = wrapper.Load.AddResponseSpectrumLoadEx(
    rsaCode: 0, rsaCombination: 2,
    set1Names: new[] { "X", "DAM" }, set1Vals: new[] { 1.0, 0.05 },
    customDataPairs: new[] { 0.10, 0.25, 0.20, 0.30 });
bool flexAccepted = wrapper.Load.AddDirectAnalysisDefinitionParameter(
    paramType: StaadPro.Interop.Core.Models.Loads.Seismic.DirectAnalysisParameterType.Flex,
    memberIds: new[] { 21, 22 }, param: 0.8);
System.Console.WriteLine($"Spectrum accepted {spectrumAcceptedByArray}, FLEX accepted {flexAccepted}");
~~~

## Set Direct Analysis parameters for beams

Pass the `Beam` instances whose analytical IDs belong to the acquired model to `AddDirectAnalysisDefinitionParameter`. The AXIAL option uses the zero scalar default. Use `AddDirectAnalysisFlexParameter` when you have member IDs and a FLEX factor. Both calls preserve the supplied member order and return the OpenSTAAD acknowledgement for nonempty selections.

~~~csharp
var analysisBeams = new[] { new Beam { Id = 21 }, new Beam { Id = 22 } };
bool axialAccepted = wrapper.Load.AddDirectAnalysisDefinitionParameter(
    paramType: StaadPro.Interop.Core.Models.Loads.Seismic.DirectAnalysisParameterType.Axial,
    members: analysisBeams);
bool memberFlexAccepted = wrapper.Load.AddDirectAnalysisFlexParameter(
    flexFactor: 0.8, memberIds: new[] { 23, 24 });
Console.WriteLine(axialAccepted && memberFlexAccepted);
~~~

## Submit AXIAL and typed Direct Analysis requests

Use `AddDirectAnalysisAxialParameter` to apply AXIAL to member IDs. Use `AddDirectAnalysisDefinitionParameter(DirectAnalysisParameters)` when you need an editable FLEX or AXIAL request with a nonempty member list. `DirectAnalysisParameters.CreateFlex` and `CreateAxial` copy the supplied IDs. `Validate()` checks the request independently of STAAD.Pro.

~~~csharp
bool directAxialAccepted = wrapper.Load.AddDirectAnalysisAxialParameter(new[] { 25, 26 });
var directFlexRequest = StaadPro.Interop.Core.Models.Loads.Seismic.DirectAnalysisParameters.CreateFlex(
    flexFactor: 0.8, memberIds: new[] { 27, 28 });
bool typedFlexAccepted = wrapper.Load.AddDirectAnalysisDefinitionParameter(directFlexRequest);
Console.WriteLine(directAxialAccepted && typedFlexAccepted);
~~~

The dedicated AXIAL overload treats an empty selection as a successful no-op. A typed request requires at least one member ID. Check the Boolean result for nonempty selections before saving or running analysis.

## Remove Direct Analysis parameters or the definition

Use `DeleteDirectAnalysisDefinitionParameter` to remove FLEX or AXIAL settings across the current model's Direct Analysis definition. Check the native acknowledgement before saving.

~~~csharp
bool flexRemoved = wrapper.Load.DeleteDirectAnalysisDefinitionParameter(
    StaadPro.Interop.Core.Models.Loads.Seismic.DirectAnalysisParameterType.Flex);
Console.WriteLine(flexRemoved);
~~~

Use `DeleteDirectAnalysisDefinition` when the model should have no Direct Analysis definition. Review dependent analysis commands in that model before rerunning analysis. [Bentley Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html#deletedirectanalysisdefinition).

~~~csharp
bool definitionRemoved = wrapper.Load.DeleteDirectAnalysisDefinition();
Console.WriteLine(definitionRemoved);
~~~

## Delete wind definitions

Call `DeleteWindDefinition(typeNo)` with the positive type number to remove one definition. Passing zero or omitting the number requests deletion of every wind definition. Prefer `DeleteAllWindDefinitions()` when the application has confirmed that scope. Both calls use the current Load binding and issue one native request. [Bentley OpenSTAAD Load reference](https://docs.bentley.com/LiveContent/web/STAAD.Pro%20openstaadpy-v2026.0.2/Help/en/topics/OpenStaadPy/load.html).

Review load cases that reference the definitions you intend to delete. An integer response is passed through, including zero for success and `-8039` for an invalid definition. A Boolean success also returns zero. A Boolean failure or malformed response throws `InvalidOperationException`. Inspect the model after a failure and save changes explicitly.

~~~csharp
bool removeWindTypeSeven = false;
bool removeAllWindTypes = false;

if (removeAllWindTypes)
    System.Console.WriteLine(wrapper.Load.DeleteAllWindDefinitions());
else if (removeWindTypeSeven)
    System.Console.WriteLine(wrapper.Load.DeleteWindDefinition(typeNo: 7));
~~~

## Create a load envelope

Use `CreateLoadEnvelopExt` with a positive envelope number, a `LoadEnvelopType` classification and either case numbers or editor records for combinations that already exist in the model. The record overload uses `EditorLoadCombination.Id` for membership. It parses the case/factor text with invariant culture, skipping null records, blank definitions and definitions with a zero case number or factor. Malformed text and nonpositive member IDs fail before dispatch. OpenSTAAD decides which cases are eligible for the requested envelope. [Bentley load-envelope documentation](https://prd-aws-docs.bentley.com/LiveContent/web/STAAD.Pro-v2026.0.0/Help/en/topics/Commands_TechRef/r-stpst_Load_Envelope.html).

Both overloads preserve order and duplicates and pass at most 100,000 entries. An empty selection is passed to OpenSTAAD. The adapter checks the acknowledgement and returns the same `IOSLoad` instance. Call `GetLoadEnvelopeDetail` to read back membership and save the model separately. Inspect the model if a dispatched call fails.

~~~csharp
// In the current model with existing cases 17 and 41 and combination 201.
wrapper.Load.CreateLoadEnvelopExt(7, LoadEnvelopType.Serviceability, new[] { 17, 41 });
var editorCombination = new EditorLoadCombination(201, "Strength combination", "17 1.5 41 -0.75");
wrapper.Load.CreateLoadEnvelopExt(8, LoadEnvelopType.Strength, new[] { editorCombination });
~~~
