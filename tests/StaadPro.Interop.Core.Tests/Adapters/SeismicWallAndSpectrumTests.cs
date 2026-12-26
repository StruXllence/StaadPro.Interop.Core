using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Loads.Seismic;

namespace StaadPro.Interop.Core.Tests.Adapters;

[TestFixture, Apartment(ApartmentState.STA)]
public sealed class SeismicWallAndSpectrumTests
{
    [Test]
    public void TypedWallAndSpectrumUseTheDocumentedNativePackets() =>
        SingleLoadAssignmentFixture.VerifyTypedWallAreaAndResponseSpectrum();

    [Test]
    public void TypedWallAreaEnumeratesOnceAndKeepsEmptyInputAsANoOp()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        int iterations = 0;
        IEnumerable<SeismicWallDimension> Walls()
        {
            iterations++;
            yield return new SeismicWallDimension(4, 0.25);
        }
        Assert.That(wrapper.Load.AddSeismicDefWallArea(15, SeismicWallDirection.X, []), Is.Zero);
        Assert.That(native.Writes, Is.Zero);
        Assert.That(wrapper.Load.AddSeismicDefWallArea(15, SeismicWallDirection.X, Walls()), Is.Zero);
        Assert.That(iterations, Is.EqualTo(1));
        Assert.That(native.SeismicWallDirection, Is.EqualTo("X"));
    }

    [Test]
    public void RejectsInvalidWallsBeforeDispatch()
    {
        var native = new SingleLoadAssignmentNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var load = wrapper.Load;
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddSeismicDefWallArea(15, (SeismicWallDirection)2, [new(3, 0.25)])).ParamName, Is.EqualTo("direction"));
        Assert.That(Assert.Throws<ArgumentException>(() =>
            load.AddSeismicDefWallArea(15, SeismicWallDirection.X, [null])).ParamName, Is.EqualTo("walls"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddSeismicDefWallArea(15, SeismicWallDirection.X, [new(3, double.NaN)])).ParamName, Is.EqualTo("walls"));
        Assert.That(native.Writes, Is.Zero);
    }

    [Test]
    public void RejectsInvalidSpectrumPacketsBeforeDispatch()
    {
        var native = new SingleLoadAssignmentNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var spectrum = new ResponseSpectrumLoadExParameters().WithDirection(x: 1);
        spectrum.SpectrumGenerationParameters = new() { ["SOI"] = 2 };
        spectrum.CustomSpectrumData = [new(0.10, 0.25)];
        Assert.Throws<ArgumentException>(() => wrapper.Load.AddResponseSpectrumLoadEx(spectrum));
        spectrum.SpectrumGenerationParameters = null;
        spectrum.CustomSpectrumData = [new(-1, 0.25)];
        Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Load.AddResponseSpectrumLoadEx(spectrum));
        spectrum.CustomSpectrumData = [null];
        Assert.Throws<ArgumentException>(() => spectrum.Validate());
        spectrum.CustomSpectrumData = [];
        spectrum.PrimaryParameters = new(StringComparer.Ordinal) { ["x"] = 1, ["X"] = 2 };
        Assert.Throws<ArgumentException>(() => wrapper.Load.AddResponseSpectrumLoadEx(spectrum));
        spectrum.Code = (ResponseSpectrumCode)3;
        Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Load.AddResponseSpectrumLoadEx(spectrum));
        Assert.That(native.Writes, Is.Zero);
    }

    [Test]
    public void RejectsAMalformedSpectrumAcknowledgement()
    {
        var native = new SingleLoadAssignmentNative { Reply = "true" };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var spectrum = new ResponseSpectrumLoadExParameters().WithDirection(x: 1);
        Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddResponseSpectrumLoadEx(spectrum));
        Assert.That(native.Writes, Is.EqualTo(1));
    }
}
