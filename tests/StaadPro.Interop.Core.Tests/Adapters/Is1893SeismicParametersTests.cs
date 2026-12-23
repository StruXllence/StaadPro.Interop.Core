using System;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Loads.Seismic;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class Is1893SeismicParametersTests
    {
        [Test]
        public void BothTypedOverloadsSendTheExactKeywordValues() => SingleLoadAssignmentFixture.VerifyIs1893Batches();

        [Test]
        public void BuildsIndependentCaseInsensitiveDictionariesAndIncludesExplicitZero()
        {
            var current = new IS1893_2016SeismicParameters { DuctilityFactor = 0, BaseDimensionZ = 7 };
            var earlier = new IS1893_2002SeismicParameters();
            var common = new[] { "ZONE", "RF", "I", "SS", "ST", "DM", "PX", "PZ", "DT", "GL" };
            var currentValues = current.ToParameterDictionary();
            var earlierValues = earlier.ToParameterDictionary();

            Assert.That(currentValues.Keys, Is.EqualTo(common.Concat(new[] { "DF", "DZ" })));
            Assert.That(earlierValues.Keys, Is.EqualTo(common));
            Assert.That(currentValues["df"], Is.Zero);
            currentValues["zone"] = 10;
            earlierValues["ZONE"] = 20;
            Assert.That(current.ToParameterDictionary()["ZONE"], Is.EqualTo(0.16));
            Assert.That(earlier.ToParameterDictionary()["ZONE"], Is.EqualTo(0.16));
        }

        [Test]
        public void RejectsNullAndNonfiniteParametersBeforeSendingAnyUpdates()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.ModifySeismicDefinitionParams((IS1893_2016SeismicParameters)null)).ParamName, Is.EqualTo("parameters"));
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.ModifySeismicDefinitionParams((IS1893_2002SeismicParameters)null)).ParamName, Is.EqualTo("parameters"));

            foreach (double bad in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
            {
                var current = new IS1893_2016SeismicParameters { BaseDimensionZ = bad };
                var earlier = new IS1893_2002SeismicParameters { GroundLevel = bad };
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    load.ModifySeismicDefinitionParams(current)).ParamName, Is.EqualTo("BaseDimensionZ"));
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    load.ModifySeismicDefinitionParams(earlier)).ParamName, Is.EqualTo("GroundLevel"));
            }
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void StopsAtTheFirstNonzeroStatus(bool use2016)
        {
            var native = new SingleLoadAssignmentNative { Reply = true };
            native.OnSeismicParameterUpdate = () =>
            {
                if (native.SeismicParameterName == "RF")
                    native.Reply = -8040;
            };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            int status = use2016
                ? wrapper.Load.ModifySeismicDefinitionParams(new IS1893_2016SeismicParameters())
                : wrapper.Load.ModifySeismicDefinitionParams(new IS1893_2002SeismicParameters());
            Assert.That(status, Is.EqualTo(-8040));
            Assert.That(native.SeismicUpdates.Select(x => x.Key), Is.EqualTo(new[] { "ZONE", "RF" }));
        }
    }
}
