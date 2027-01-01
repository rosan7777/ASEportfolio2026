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

    /// <summary>Every 2Variables example (ints, reals and arrays) compiles and runs without errors.</summary>
    /// <param name="file">The example file inside BOOSEexamplePrograms.</param>
    [TestMethod]
    [DataRow("2Variables/1restrictedInts.boose")]
    [DataRow("2Variables/1unrestrictedInts.boose")]
    [DataRow("2Variables/2restrictedReals.boose")]
    [DataRow("2Variables/2unrestrictedReals.boose")]
    [DataRow("2Variables/3restrictedArrays.boose")]
    [DataRow("2Variables/3unrestrictedArrays.boose")]
    public void VariablesProgram_RunsWithoutErrors(string file)
    {
        TestRunner.RunFile(file);
    }

    /// <summary>1restrictedInts draws the circle and rectangle using variable values.</summary>
    [TestMethod]
    public void RestrictedInts_UsesVariableValues()
    {
        FakeCanvas canvas = TestRunner.RunFile("2Variables/1restrictedInts.boose");

        Assert.AreEqual((100, 100, 50), canvas.Circles[0]);
        Assert.AreEqual((100, 100, 100, 100), canvas.Rects[0]);
        Assert.AreEqual((0, 255, 0), canvas.Colour);
    }

    /// <summary>2unrestrictedReals writes 155 and the circumference 174.044086.</summary>
    [TestMethod]
    public void UnrestrictedReals_WritesCalculatedValues()
    {
        FakeCanvas canvas = TestRunner.RunFile("2Variables/2unrestrictedReals.boose");

        Assert.AreEqual("155", canvas.Texts[0].Text);
        Assert.AreEqual("174.044086", canvas.Texts[1].Text);
    }

    /// <summary>3restrictedArrays draws a circle of radius 99 and writes £99.99, both read from arrays.</summary>
    [TestMethod]
    public void RestrictedArrays_UsesArrayValues()
    {
        FakeCanvas canvas = TestRunner.RunFile("2Variables/3restrictedArrays.boose");

        Assert.AreEqual(99, canvas.Circles[0].Radius);
        Assert.AreEqual("£99.99", canvas.Texts[0].Text);
    }

    /// <summary>Every 3IfsAndLoops example (ifs, whiles and fors) compiles and runs without errors.</summary>
    /// <param name="file">The example file inside BOOSEexamplePrograms.</param>
    [TestMethod]
    [DataRow("3IfsAndLoops/1restrictedIfs.boose")]
    [DataRow("3IfsAndLoops/1unrestrictedIfs.boose")]
    [DataRow("3IfsAndLoops/2restriclesWhiles.boose")]
    [DataRow("3IfsAndLoops/2unrestrictedWhiles.boose")]
    [DataRow("3IfsAndLoops/3restrictedFors.boose")]
    [DataRow("3IfsAndLoops/3unrestrictedFors.boose")]
    public void IfsAndLoopsProgram_RunsWithoutErrors(string file)
    {
        TestRunner.RunFile(file);
    }

    /// <summary>1unrestrictedIfs (control = 50) takes the outer else: a green circle of 100 and a rect of 100.</summary>
    [TestMethod]
    public void UnrestrictedIfs_TakesElseBranch()
    {
        FakeCanvas canvas = TestRunner.RunFile("3IfsAndLoops/1unrestrictedIfs.boose");

        Assert.AreEqual(100, canvas.Circles.Single().Radius);
        Assert.AreEqual((0, 0, 100, 100), canvas.Rects.Single());
        Assert.AreEqual((0, 255, 0), canvas.Colour);
    }

    /// <summary>2unrestrictedWhiles draws 7 shrinking circles, then 4 shrinking squares.</summary>
    [TestMethod]
    public void UnrestrictedWhiles_DrawsShrinkingShapes()
    {
        FakeCanvas canvas = TestRunner.RunFile("3IfsAndLoops/2unrestrictedWhiles.boose");

        CollectionAssert.AreEqual(new[] { 150, 135, 120, 105, 90, 75, 60 }, canvas.Circles.Select(c => c.Radius).ToArray());
        CollectionAssert.AreEqual(new[] { 50, 40, 30, 20 }, canvas.Rects.Select(r => r.Width).ToArray());
    }

    /// <summary>3unrestrictedFors runs three loops: 10 circles up, 10 down, then 21 more.</summary>
    [TestMethod]
    public void UnrestrictedFors_RunsAllThreeLoops()
    {
        FakeCanvas canvas = TestRunner.RunFile("3IfsAndLoops/3unrestrictedFors.boose");

        Assert.AreEqual(41, canvas.Circles.Count);
        Assert.AreEqual(10, canvas.Circles[0].Radius);
        Assert.AreEqual(200, canvas.Circles[10].Radius);
        Assert.AreEqual(600, canvas.Circles[20].Radius);
        Assert.AreEqual(200, canvas.Circles[^1].Radius);
    }

    /// <summary>Both 4Methods examples compile and run without errors (the restricted one is only a comment).</summary>
    /// <param name="file">The example file inside BOOSEexamplePrograms.</param>
    [TestMethod]
    [DataRow("4Methods/1restrictedMethods.boose")]
    [DataRow("4Methods/1unrestrictedMethods.boose")]
    public void MethodsProgram_RunsWithoutErrors(string file)
    {
        TestRunner.RunFile(file);
    }

    /// <summary>1unrestrictedMethods writes and draws the method result 150, then a 55 by 55 square.</summary>
    [TestMethod]
    public void UnrestrictedMethods_UsesReturnValue()
    {
        FakeCanvas canvas = TestRunner.RunFile("4Methods/1unrestrictedMethods.boose");

        Assert.AreEqual("150", canvas.Texts[0].Text);
        Assert.AreEqual(150, canvas.Circles[0].Radius);
        Assert.AreEqual((200, 200, 55, 55), canvas.Rects[0]);
    }

    /// <summary>Every 5miscellaneous example compiles and runs without errors.</summary>
    /// <param name="file">The example file inside BOOSEexamplePrograms.</param>
    [TestMethod]
    [DataRow("5miscellaneous/1unrestrictedProgramsize.boose")]
    [DataRow("5miscellaneous/bar_chart.boose")]
    [DataRow("5miscellaneous/bulls_eye.boose")]
    [DataRow("5miscellaneous/color_ramp.boose")]
    public void MiscellaneousProgram_RunsWithoutErrors(string file)
    {
        TestRunner.RunFile(file);
    }

    /// <summary>1unrestrictedProgramsize draws all 10 circles and both squares at the end of the program.</summary>
    [TestMethod]
    public void ProgramSize_DrawsEverything()
    {
        FakeCanvas canvas = TestRunner.RunFile("5miscellaneous/1unrestrictedProgramsize.boose");

        Assert.AreEqual(10, canvas.Circles.Count);
        Assert.AreEqual(2, canvas.Rects.Count);
    }

    /// <summary>bar_chart draws 6 bars, writes each score under its bar, then the title.</summary>
    [TestMethod]
    public void BarChart_DrawsSixBarsAndLabels()
    {
        FakeCanvas canvas = TestRunner.RunFile("5miscellaneous/bar_chart.boose");

        CollectionAssert.AreEqual(new[] { 90, 164, 120, 190, 60, 148 }, canvas.Rects.Select(r => r.Height).ToArray());
        CollectionAssert.AreEqual(new[] { "45", "82", "60", "95", "30", "74", "Student Score Distribution" }, canvas.Texts.Select(t => t.Text).ToArray());
    }

    /// <summary>bulls_eye draws 8 rings from 160 down to 20 and writes the area and ring count.</summary>
    [TestMethod]
    public void BullsEye_DrawsEightRings()
    {
        FakeCanvas canvas = TestRunner.RunFile("5miscellaneous/bulls_eye.boose");

        CollectionAssert.AreEqual(new[] { 160, 140, 120, 100, 80, 60, 40, 20 }, canvas.Circles.Select(c => c.Radius).ToArray());
        Assert.AreEqual("Outer Area: 80424.704", canvas.Texts[0].Text);
        Assert.AreEqual("Rings drawn: 8", canvas.Texts[1].Text);
    }

    /// <summary>color_ramp draws 9 circles and the green channel ends at 225.</summary>
    [TestMethod]
    public void ColorRamp_EndsWithGreen225()
    {
        FakeCanvas canvas = TestRunner.RunFile("5miscellaneous/color_ramp.boose");

        Assert.AreEqual(9, canvas.Circles.Count);
        Assert.AreEqual("Final Green Channel: 225", canvas.Texts[0].Text);
    }
}