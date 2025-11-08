using System;
using System.Text;
using System.Reflection;
using Xunit;
using OldPhonePadApp;

namespace OldPhonePadTests;

public class OldPhonePadTests
{
    private static void CallProcessSequence(string sequence, StringBuilder result)
    {
        var method = typeof(OldPhonePad)
            .GetMethod("ProcessSequence", BindingFlags.NonPublic | BindingFlags.Static);
        method!.Invoke(null, new object[] { sequence, result });
    }

    // --- Tests for ProcessSequence ---
    [Fact]
    public void ProcessSequence_SinglePress_AppendsCorrectCharacter()
    {
        var result = new StringBuilder();
        CallProcessSequence("2", result);
        Assert.Equal("A", result.ToString());
    }

    [Fact]
    public void ProcessSequence_MultiplePresses_CyclesThroughCharacters()
    {
        var result = new StringBuilder();
        CallProcessSequence("222", result);
        Assert.Equal("C", result.ToString());
    }

    [Fact]
    public void ProcessSequence__FourPresses_UsesFirstCharacter()
    {
        var result = new StringBuilder();
        CallProcessSequence("2222", result);
        Assert.Equal("A", result.ToString());
    }
    [Fact]
    public void ProcessSequence_EmptySequence_DoesNothing()
    {
        var result = new StringBuilder();
        CallProcessSequence("", result);
        Assert.Equal("", result.ToString());
    }

    // --- Tests for OldPhonePadInput ---
    [Fact]
    public void OldPhonePadInput_SimpleSequence_ReturnsCorrectCharacter()
    {
        Assert.Equal("E", OldPhonePad.OldPhonePadInput("33#"));
    }

    [Fact]
    public void OldPhonePadInput_HandlesSpacesBetweenSameButtons()
    {
        Assert.Equal("HELLO", OldPhonePad.OldPhonePadInput("4433555 555666#"));
    }

    [Fact]
    public void OldPhonePadInput_HandlesBackspaceCorrectly()
    {
        Assert.Equal("B", OldPhonePad.OldPhonePadInput("227*#"));
    }

    [Fact]
    public void OldPhonePadInput_MultipleBackspaces_DeletesProperly()
    {
        Assert.Equal("HEL", OldPhonePad.OldPhonePadInput("4433555 555666**#"));
    }

    // --- Tests for ValidateInput ---
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ValidateInput_ThrowsError_ForNullOrEmpty(string? input)
    {
        var ex = Assert.Throws<ArgumentException>(() => OldPhonePad.ValidateInput(input!));
        Assert.Equal("Input cannot be null or empty.", ex.Message);
    }

    [Fact]
    public void ValidateInput_ThrowsError_IfNotEndingWithHash()
    {
        var ex = Assert.Throws<ArgumentException>(() => OldPhonePad.ValidateInput("33"));
        Assert.Equal("Input must end with '#' to indicate sending the message.", ex.Message);
    }

    [Fact]
    public void ValidateInput_Passes_ForValidInput()
    {
        var ex = Record.Exception(() => OldPhonePad.ValidateInput("33#"));
        Assert.Null(ex);
    }
}
