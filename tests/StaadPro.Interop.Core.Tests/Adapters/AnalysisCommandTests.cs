using System;
using System.Collections.Generic;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Enums.AnalysisCommands;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters;

[TestFixture]
public sealed class AnalysisCommandTests
{
    public sealed class CommandBinding
    {
        public List<int> PrintCodes { get; } = new();
        public void PerformAnalysis(int option) => PrintCodes.Add(option);

        public List<object[]> PDeltaCommands { get; } = new();

        public void PerformPDeltaAnalysisNoConverge(object iterations, object option) =>
            PDeltaCommands.Add(new[] { iterations, option });

        public void PerformPDeltaAnalysisEx(object iterations, object option, object effect, object stiffness) =>
            PDeltaCommands.Add(new[] { iterations, option, effect, stiffness });
    }

    public sealed class CommandRoot
    {
        public CommandBinding Command { get; } = new();
    }

    [Test]
    public void AssignsEachPrintOptionAndReturnsTheCurrentAdapter()
    {
        var root = new CommandRoot();
        using var wrapper = new OpenStaadWrapper(root);
        foreach (PrintOption option in Enum.GetValues<PrintOption>())
            Assert.That(wrapper.Commands.PerformAnalysis(option), Is.SameAs(wrapper.Commands));
        Assert.That(root.Command.PrintCodes, Is.EqualTo(new[] { 0, 1, 2, 3, 4, 5, 6 }));
    }

    [Test]
    public void DispatchesBothPDeltaCommandsWithNativeArgumentTypesAndOrder()
    {
        var root = new CommandRoot();
        using var wrapper = new OpenStaadWrapper(root);
        var commands = wrapper.Commands;
        Assert.That(commands.PerformPDeltaAnalysisNoConverge(17, PrintOption.PrintStaticsCheck), Is.SameAs(commands));
        Assert.That(commands.PerformPDeltaAnalysisEx(21, PrintOption.PrintAll, PDeltaDisplacementEffect.SmallDelta, true), Is.SameAs(commands));
        commands.PerformPDeltaAnalysisEx(11, PrintOption.NoPrint, PDeltaDisplacementEffect.LargeDelta, false);

        var calls = root.Command.PDeltaCommands;
        Assert.That(calls, Has.Count.EqualTo(3));
        Assert.That(calls[0], Is.EqualTo(new object[] { 17, 2 }));
        Assert.That(calls[1], Is.EqualTo(new object[] { 21, 6, 1, (short)1 }));
        Assert.That(calls[2], Is.EqualTo(new object[] { 11, 0, 0, (short)0 }));
        Assert.That(calls[1][0], Is.TypeOf<int>());
        Assert.That(calls[1][1], Is.TypeOf<int>());
        Assert.That(calls[1][2], Is.TypeOf<int>());
        Assert.That(calls[1][3], Is.TypeOf<short>());
        Assert.That(calls[2][3], Is.TypeOf<short>());
    }

    [Test]
    public void RejectsInvalidPDeltaArgumentsAndStaleCommands()
    {
        var root = new CommandRoot();
        using var wrapper = new OpenStaadWrapper(root);
        var commands = wrapper.Commands;
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            commands.PerformPDeltaAnalysisNoConverge(0, PrintOption.NoPrint)).ParamName, Is.EqualTo("numberOfIterations"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            commands.PerformPDeltaAnalysisEx(-1, PrintOption.NoPrint, PDeltaDisplacementEffect.SmallDelta, false)).ParamName, Is.EqualTo("numberOfIterations"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            commands.PerformPDeltaAnalysisEx(1, (PrintOption)8, PDeltaDisplacementEffect.SmallDelta, false)).ParamName, Is.EqualTo("printOption"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            commands.PerformPDeltaAnalysisEx(1, PrintOption.NoPrint, (PDeltaDisplacementEffect)2, true)).ParamName, Is.EqualTo("displacementEffect"));
        wrapper.RefreshComObjects();
        Assert.Throws<InvalidOperationException>(() => commands.PerformPDeltaAnalysisNoConverge(1, PrintOption.NoPrint));
        Assert.Throws<InvalidOperationException>(() => commands.PerformPDeltaAnalysisEx(1, PrintOption.NoPrint, PDeltaDisplacementEffect.LargeDelta, false));
        Assert.That(root.Command.PDeltaCommands, Is.Empty);
    }

    [Test]
    public void RejectsInvalidOptionsAndStaleBindingsBeforeNativeDispatch()
    {
        var root = new CommandRoot();
        using var wrapper = new OpenStaadWrapper(root);
        var commands = wrapper.Commands;
        Assert.Throws<ArgumentOutOfRangeException>(() => commands.PerformAnalysis((PrintOption)7));
        wrapper.RefreshComObjects();
        Assert.Throws<InvalidOperationException>(() => commands.PerformAnalysis(PrintOption.NoPrint));
        Assert.That(root.Command.PrintCodes, Is.Empty);
    }
}
