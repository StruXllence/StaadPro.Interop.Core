using System;
using System.Collections.Generic;
using NUnit.Framework;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters;

[TestFixture]
public sealed class AnalysisCommandTests
{
    public sealed class CommandBinding
    {
        public List<int> PrintCodes { get; } = new();
        public void PerformAnalysis(int option) => PrintCodes.Add(option);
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
