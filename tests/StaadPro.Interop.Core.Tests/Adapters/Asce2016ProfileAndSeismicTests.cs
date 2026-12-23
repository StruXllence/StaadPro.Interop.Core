using System;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Loads.Seismic;
using StaadPro.Interop.Core.Models.Loads.Wind;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class Asce2016ProfileAndSeismicTests
    {
        [Test]
        public void SendsThe2016ProfileAndSeismicDefinitionArguments() =>
            SingleLoadAssignmentFixture.VerifyAsce2016ProfileAndSeismicDefinition();

        [Test]
        public void UsesLegacyEnclosureAndTankCodesForThe2016Profile()
        {
            var native = new SingleLoadAssignmentNative { Reply = (short)-1 };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var building = new ASCE7BuildingData { Height = 12, LengthAlongWindDirection = 6, WidthNormalToWindDirection = 4 };
            var request = new ASCE72016WallWindPressureProfileParameters { StructureData = building };

            Assert.That(wrapper.Load.ComputeWallWindPressureProfileASCE72016(request), Is.EqualTo(-1));
            Assert.That(native.Structure, Is.EqualTo(new[] { 2d, 12, 6, 4, 1, 0.01, 0 }));

            request.StructureData = new ASCE7TankData
            {
                Height = 50, LeastHorizontalDimension = 10, CrossSectionType = TankCrossSectionType.OctagonalAxisymmetric
            };
            Assert.That(wrapper.Load.ComputeWallWindPressureProfileASCE72016(request), Is.EqualTo(-1));
            Assert.That(native.Structure, Is.EqualTo(new[] { 2d, 50, 10, 0, 1, 0.01, 0 }));

            building.EnclosureClassification = BuildingEnclosureClassification.PartiallyOpen;
            request.StructureData = building;
            Assert.Throws<NotSupportedException>(() => wrapper.Load.ComputeWallWindPressureProfileASCE72016(request));
            Assert.That(native.Writes, Is.EqualTo(2));
        }

        [Test]
        public void RejectsInvalidRequestsBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var request = new ASCE72016WallWindPressureProfileParameters
            {
                StructureData = new ASCE7BuildingData { Height = 12, LengthAlongWindDirection = 6, WidthNormalToWindDirection = 4 }
            };

            Assert.Throws<ArgumentNullException>(() => wrapper.Load.ComputeWallWindPressureProfileASCE72016(null));
            foreach (double height in new[] { -1, double.NaN, double.PositiveInfinity })
            {
                request.HeightAboveSeaLevel = height;
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    wrapper.Load.ComputeWallWindPressureProfileASCE72016(request)).ParamName, Is.EqualTo("HeightAboveSeaLevel"));
            }
            request.HeightAboveSeaLevel = 0;
            request.Units = null;
            Assert.Throws<ArgumentNullException>(() => wrapper.Load.ComputeWallWindPressureProfileASCE72016(request));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Load.AddSeismicDefinition((SeismicCode)int.MaxValue)).ParamName, Is.EqualTo("code"));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(0, false)]
        [TestCase(1, true)]
        [TestCase(-1, true)]
        public void AcceptsIntegralBooleanAcknowledgements(int status, bool expected)
        {
            var native = new SingleLoadAssignmentNative { Reply = (short)status };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.That(wrapper.Load.AddSeismicDefinition(SeismicCode.IS1893_Part4_2015), Is.EqualTo(expected));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddSeismicDefinition" }));
        }

        [TestCase(-2)]
        [TestCase("true")]
        [TestCase(1.0)]
        public void RejectsMalformedSeismicRepliesWithoutRetry(object reply)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddSeismicDefinition(SeismicCode.IBC2018));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddSeismicDefinition" }));
        }

        [Test]
        public void RejectsBooleanProfileResults()
        {
            var native = new SingleLoadAssignmentNative { Reply = true };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var profile = new ASCE72016WallWindPressureProfileParameters
            {
                StructureData = new ASCE7SolidSignData { Height = 8, DimensionM = 6, DimensionN = 4 }
            };
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.ComputeWallWindPressureProfileASCE72016(profile));
            Assert.That(native.Calls, Is.EqualTo(new[] { "ComputeWallWindPressureProfileASCE72016" }));
        }

        [TestCase("25.00.01.424", true)]
        [TestCase("26.00.00.340", true)]
        [TestCase("25.00.00.539", false)]
        [TestCase("24.00.02.354", false)]
        [TestCase(null, false)]
        public void ChecksTheNativeVersionOnlyForNrc2020(string version, bool supported)
        {
            var native = new SingleLoadAssignmentNative { Reply = true };
            object root = version == null ? new NodalLoadRoot(native) : new SeismicVersionRoot(native, version);
            using var wrapper = new OpenStaadWrapper(root);

            if (supported)
            {
                Assert.That(wrapper.Load.AddSeismicDefinition(SeismicCode.NRC2020), Is.True);
                Assert.That(native.Ids, Is.EqualTo(new[] { 25, 0 }));
                Assert.That(wrapper.Load.AddSeismicDefinition(code: 25, accidentalTorsion: 1), Is.True);
                Assert.That(native.Ids, Is.EqualTo(new[] { 25, 1 }));
            }
            else
            {
                Assert.Throws<NotSupportedException>(() => wrapper.Load.AddSeismicDefinition(SeismicCode.NRC2020));
                Assert.Throws<NotSupportedException>(() => wrapper.Load.AddSeismicDefinition(code: 25));
                Assert.That(native.Calls, Is.Empty);
            }

            Assert.That(wrapper.Load.AddSeismicDefinition(SeismicCode.NRC2010), Is.True);
            Assert.That(native.Ids, Is.EqualTo(new[] { 19, 0 }));
        }

        public sealed class SeismicVersionRoot(SingleLoadAssignmentNative load, string version)
        {
            public SingleLoadAssignmentNative Load { get; } = load;

            public string GetApplicationVersion(ref object major, ref object update, ref object revision, ref object build) =>
                version;
        }
    }
}
