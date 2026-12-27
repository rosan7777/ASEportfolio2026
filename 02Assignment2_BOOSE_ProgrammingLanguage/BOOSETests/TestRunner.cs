using BOOSE.BOOSEarchitecture;

namespace BOOSETests;

/// <summary>Helper that compiles and runs BOOSE programs on a FakeCanvas.</summary>
public static class TestRunner
{
    /// <summary>Parses and runs the program, then returns the canvas so the test can check it.</summary>
    /// <param name="source">The BOOSE program text.</param>
    /// <returns>The fake canvas after the program has run.</returns>
    public static FakeCanvas Run(string source)
    {
        var canvas = new FakeCanvas();
        var program = new StoredProgram(canvas);
        var parser = new Parser(CommandFactory.Instance, program);
        parser.ParseProgram(source);
        program.Run();
        return canvas;
    }

    /// <summary>
    /// Loads one of the tutor's example programs (copied into the test output folder) and runs it.
    /// </summary>
    /// <param name="relativePath">Path inside BOOSEexamplePrograms, e.g. "1BasicDrawing/1restrictedDrawing.boose".</param>
    /// <returns>The fake canvas after the program has run.</returns>
    public static FakeCanvas RunFile(string relativePath)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "BOOSEexamplePrograms", relativePath);
        return Run(File.ReadAllText(path));
    }
}