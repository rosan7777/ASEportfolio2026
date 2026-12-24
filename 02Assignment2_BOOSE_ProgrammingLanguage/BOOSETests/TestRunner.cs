using BOOSE.BOOSEarchitecture;

namespace BOOSETests;

/// <summary>Helper that compiles and runs a BOOSE program on a FakeCanvas.</summary>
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
}