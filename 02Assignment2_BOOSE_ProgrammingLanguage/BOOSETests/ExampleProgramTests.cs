namespace BOOSETests;

/// <summary>
/// Runs the tutor's example BOOSE programs from the BOOSEexamplePrograms folder.
/// The brief says every program in a section must run to get that section's marks.
/// </summary>
[TestClass]
public sealed class ExampleProgramTests
{
    /// <summary>Every 1BasicDrawing example compiles and runs without errors and draws something.</summary>
    /// <param name="file">The example file inside BOOSEexamplePrograms.</param>
    [TestMethod]
    [DataRow("1BasicDrawing/1restrictedDrawing.boose")]
    [DataRow("1BasicDrawing/1unrestrictedDrawing.boose")]
    public void BasicDrawingProgram_RunsWithoutErrors(string file)
    {
        FakeCanvas canvas = TestRunner.RunFile(file);

        Assert.IsTrue(canvas.Circles.Count > 0);
        Assert.IsTrue(canvas.Rects.Count > 0);
    }

    /// <summary>1restrictedDrawing draws a circle at (100,100) and a rectangle at (150,50), ending in red.</summary>
    [TestMethod]
    public void RestrictedDrawing_DrawsExpectedShapes()
    {
        FakeCanvas canvas = TestRunner.RunFile("1BasicDrawing/1restrictedDrawing.boose");

        Assert.AreEqual(1, canvas.Circles.Count);
        Assert.AreEqual((100, 100, 50), canvas.Circles[0]);
        Assert.AreEqual(1, canvas.Rects.Count);
        Assert.AreEqual((150, 50, 50, 100), canvas.Rects[0]);
        Assert.AreEqual((255, 0, 0), canvas.Colour);
    }

    /// <summary>1unrestrictedDrawing draws two large circles and two rectangles.</summary>
    [TestMethod]
    public void UnrestrictedDrawing_DrawsExpectedShapes()
    {
        FakeCanvas canvas = TestRunner.RunFile("1BasicDrawing/1unrestrictedDrawing.boose");

        Assert.AreEqual(2, canvas.Circles.Count);
        Assert.AreEqual((100, 150, 150), canvas.Circles[0]);
        Assert.AreEqual((150, 200, 150), canvas.Circles[1]);
        Assert.AreEqual(2, canvas.Rects.Count);
        Assert.AreEqual((150, 50, 150, 100), canvas.Rects[1]);
    }
}