namespace Mastermind.Tests;

[TestClass]
public sealed class MastermindTests
{
    [TestMethod]
    public void ExactMatchFromSpec()
    {
        // From the actual spec example
        Assert.AreEqual("++-", Mastermind.Program.EvaluateGuess("4233", "1234"));
    }

    [TestMethod]
    public void AllCorrect()
    {
        Assert.AreEqual("++++", Mastermind.Program.EvaluateGuess("1234", "1234"));
    }

    [TestMethod]
    public void NoDuplicateCounting()
    {
        // 1 should only match once
        Assert.AreEqual("+", Mastermind.Program.EvaluateGuess("1222", "1111"));
    }

    [TestMethod]
    public void NoMatches()
    {
        Assert.AreEqual("", Mastermind.Program.EvaluateGuess("5555", "1234"));
    }

    [TestMethod]
    public void AllPartial()
    {
        Assert.AreEqual("----", Mastermind.Program.EvaluateGuess("4321", "1234"));
    }

    [TestMethod]
    public void ValidInput_ReturnsTrue()
    {
        Assert.IsTrue(Mastermind.Program.ValidateInput("1234"));
    }

    [TestMethod]
    public void InvalidInput_TooShort_ReturnsFalse()
    {
        Assert.IsFalse(Mastermind.Program.ValidateInput("123"));
    }

    [TestMethod]
    public void InvalidInput_TooLong_ReturnsFalse()
    {
        Assert.IsFalse(Mastermind.Program.ValidateInput("12345"));
    }

    [TestMethod]
    public void InvalidInput_OutOfRange_ReturnsFalse()
    {
        // 7 is not a valid digit
        Assert.IsFalse(Mastermind.Program.ValidateInput("1237"));
    }

    [TestMethod]
    public void InvalidInput_Letters_ReturnsFalse()
    {
        Assert.IsFalse(Mastermind.Program.ValidateInput("123a"));
    }

    [TestMethod]
    public void MixedExactAndPartial()
    {
        // Spec example: secret=1234, guess=4233 → ++-
        Assert.AreEqual("++-", Mastermind.Program.EvaluateGuess("4233", "1234"));
    }
}
