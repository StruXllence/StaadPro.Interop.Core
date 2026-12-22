using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Loads.Wind;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class AsceWindTests
    {
        private static ASCE7BuildingData Building() => new()
        {
            Height = 15, LengthAlongWindDirection = 25, WidthNormalToWindDirection = 12
        };

        [Test]
        public void SendsAllDefinitionAndProfileArguments() => SingleLoadAssignmentFixture.VerifyAsceWind();

        private static IEnumerable<TestCaseData> Shapes()
        {
            yield return new TestCaseData(Building(),
                new[] { 3d, 15, 25, 12, 1, 0.01, 0 }, new[] { 2d, 15, 25, 12, 1, 0.01, 0 });
            yield return new TestCaseData(new ASCE7TankData { Height = 7, LeastHorizontalDimension = 2 },
                new[] { 6d, 7, 2, 0, 1, 0.01, 0 }, new[] { 3d, 7, 2, 0, 1, 0.01, 0 });
            yield return new TestCaseData(new ASCE7SolidSignData { Height = 4, DimensionM = 3, DimensionN = 2 },
                new[] { 4d, 3, 2, 1, 0.01, 0, 0 }, new[] { 4d, 3, 2, 1, 0.01, 0, 0 });
            yield return new TestCaseData(new ASCE7OpenSignData { Height = 12, Width = 5 },
                new[] { 0d, 12, 5, 0, 0.3, 1, 0.01 }, new[] { 0d, 12, 5, 0, 1, 0.01, 0.3 });
            yield return new TestCaseData(new ASCE7TrussedTowerData { Height = 28, Width = 3 },
                new[] { 1d, 28, 3, 20, 1, 0.01, 0 }, new[] { 1d, 28, 3, 1, 0.01, 20, 0 });
        }

        [TestCaseSource(nameof(Shapes))]
        public void MapsEachStructureAndPreservesNativeErrorCodes(IASCE7StructureData shape,
            double[] definition, double[] profile)
        {
            var native = new SingleLoadAssignmentNative { Reply = (short)-1 };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(wrapper.Load.AddWindDefinitionASCE7Parameters(new() { StructureData = shape }), Is.EqualTo(-1));
            Assert.That(native.Structure, Is.EqualTo(definition));
            Assert.That(wrapper.Load.ComputeWallWindPressureProfile(new() { StructureData = shape }), Is.EqualTo(-1));
            Assert.That(native.Structure, Is.EqualTo(profile));
            Assert.That(native.Writes, Is.EqualTo(2));
        }

        [TestCase(ASCE7Publication.ASCE7_95, 0)]
        [TestCase(ASCE7Publication.ASCE7_02, 1)]
        [TestCase(ASCE7Publication.ASCE7_05_10, 2)]
        public void UsesLegacyCodesAndPreservesMixedUnits(ASCE7Publication edition, int code)
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var building = Building();
            building.EnclosureClassification = BuildingEnclosureClassification.PartiallyEnclosed;
            var request = new ASCE7WindDefinitionParameters
            {
                Publication = edition, StructureData = building,
                Units = new WindUnitsConfiguration
                {
                    WindSpeedUnit = WindVelocityUnit.FeetPerSecond,
                    HeightAboveSeaLevelUnit = WindLengthUnit.Foot,
                    EscarpmentHeightUnit = WindLengthUnit.Centimeters,
                    EscarpmentLhUnit = WindLengthUnit.Meters,
                    EscarpmentXUnit = WindLengthUnit.Millimeters,
                    StructureHeightUnit = WindLengthUnit.Decimeters,
                    StructureDimension1Unit = WindLengthUnit.Kilometers,
                    StructureDimension2Unit = WindLengthUnit.Yards
                }
            };
            Assert.That(wrapper.Load.AddWindDefinitionASCE7Parameters(request), Is.Zero);
            Assert.That(native.Ids[1], Is.EqualTo(code));
            Assert.That(native.Structure[0], Is.EqualTo(1));
            Assert.That(native.WindUnits, Is.EqualTo(new[] { 6, 2, 3, 4, 5, 6, 7, 8 }));
            building.EnclosureClassification = BuildingEnclosureClassification.PartiallyOpen;
            Assert.Throws<NotSupportedException>(() => wrapper.Load.AddWindDefinitionASCE7Parameters(request));
            Assert.Throws<NotSupportedException>(() => wrapper.Load.ComputeWallWindPressureProfile(new() { StructureData = building }));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        [Test]
        public void RejectsMissingConfigurationsInvalidUnitsAndNonfiniteDataBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            Assert.Throws<ArgumentNullException>(() => load.AddWindDefinitionASCE7Parameters(null));
            Assert.Throws<ArgumentNullException>(() => load.ComputeWallWindPressureProfile(null));
            Assert.Throws<ArgumentNullException>(() => load.AddWindDefinitionASCE7Parameters(new() { Factors = null }));
            Assert.Throws<ArgumentNullException>(() => load.ComputeWallWindPressureProfile(new() { StructureData = null }));
            Assert.Throws<ArgumentNullException>(() => load.ComputeWallWindPressureProfile(new() { Units = null }));
            Assert.Throws<ArgumentNullException>(() => load.ComputeWallWindPressureProfile(new() { EscarpmentData = null }));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddWindDefinitionASCE7Parameters(new()));
            var request = new ASCE7WindDefinitionParameters { StructureData = Building(), TypeNumber = 0 };
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddWindDefinitionASCE7Parameters(request));
            request.TypeNumber = 8;
            request.Publication = ASCE7Publication.ASCE7_02;
            request.HeightAboveSeaLevel = 1;
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddWindDefinitionASCE7Parameters(request));
            request.HeightAboveSeaLevel = 0;
            request.Factors.Cp = double.PositiveInfinity;
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddWindDefinitionASCE7Parameters(request));
            var profile = new WallWindPressureProfileParameters { StructureData = Building(), LoadingCode = (ASCE7LoadingCode)3 };
            Assert.Throws<ArgumentOutOfRangeException>(() => load.ComputeWallWindPressureProfile(profile));
            profile.LoadingCode = ASCE7LoadingCode.ASCE7_1995;
            profile.Units.StructureDimension2Unit = (WindLengthUnit)10;
            Assert.Throws<ArgumentOutOfRangeException>(() => load.ComputeWallWindPressureProfile(profile));
            profile.Units = WindUnitsConfiguration.CreateMetric();
            profile.EscarpmentData.DistanceFromCrestToBuilding = double.NaN;
            Assert.Throws<ArgumentOutOfRangeException>(() => load.ComputeWallWindPressureProfile(profile));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(false)]
        [TestCase("0")]
        [TestCase(2.5)]
        [TestCase(long.MaxValue)]
        [TestCase(null)]
        public void RejectsBadRepliesAfterOneCallPerRequest(object reply)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddWindDefinitionASCE7Parameters(new() { StructureData = Building() }));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.ComputeWallWindPressureProfile(new() { StructureData = Building() }));
            Assert.That(native.Writes, Is.EqualTo(2));
        }

        [Test]
        public void SnapshotsCustomDataAndValidatesEveryValue()
        {
            var native = new SingleLoadAssignmentNative { Reply = 0 };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var shape = new CustomStructure();
            var profile = new WallWindPressureProfileParameters { StructureData = shape };
            Assert.That(wrapper.Load.ComputeWallWindPressureProfile(profile), Is.Zero);
            Assert.That(native.Structure, Is.Not.SameAs(shape.Buffer));
            native.Structure[1] = 200;
            Assert.That(shape.Buffer[1], Is.EqualTo(15));
            Assert.That(shape.Conversions, Is.EqualTo(1));
            shape.Buffer[6] = double.NaN;
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Load.ComputeWallWindPressureProfile(profile));
            shape.Buffer = new double[6];
            Assert.Throws<ArgumentException>(() => wrapper.Load.AddWindDefinitionASCE7Parameters(new() { StructureData = shape }));
            shape.Buffer = null;
            Assert.Throws<ArgumentException>(() => wrapper.Load.ComputeWallWindPressureProfile(profile));
            shape.StructureType = (ASCE7StructureType)100;
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Load.ComputeWallWindPressureProfile(profile));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        private sealed class CustomStructure : IASCE7StructureData
        {
            public ASCE7StructureType StructureType { get; set; } = ASCE7StructureType.Building;
            public double NaturalFrequency { get; set; } = 1;
            public double DampingRatio { get; set; } = 0.01;
            public double[] Buffer { get; set; } = [2, 15, 25, 12, 1, 0.01, 0];
            public int Conversions { get; private set; }
            public void Validate() { }
            public double[] ToDoubleArray(ASCE7Publication publication)
            {
                Conversions++;
                return Buffer;
            }
        }
    }
}
