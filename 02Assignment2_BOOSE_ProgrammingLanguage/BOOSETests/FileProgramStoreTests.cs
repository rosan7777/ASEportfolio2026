using BOOSE.Exceptions;
using BOOSE.Storage;

namespace BOOSETests;

/// <summary>
/// Unit tests for FileProgramStore (saving and loading programs). Each test uses its own
/// temporary folder, which is deleted afterwards.
/// </summary>
[TestClass]
public sealed class FileProgramStoreTests
{
    private string folder = string.Empty;
    private readonly IProgramStore store = new FileProgramStore();

    /// <summary>Creates an empty temporary folder before each test.</summary>
    [TestInitialize]
    public void CreateFolder()
    {
        folder = Path.Combine(Path.GetTempPath(), "BOOSETests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
    }

    /// <summary>Deletes the temporary folder after each test.</summary>
    [TestCleanup]
    public void DeleteFolder()
    {
        if (Directory.Exists(folder))
            Directory.Delete(folder, true);
    }

    /// <summary>A saved program loads back exactly the same, including the pound sign (written as \u00A3 so this file stays plain ASCII) and several lines.</summary>
    [TestMethod]
    public void SaveThenLoad_GivesSameProgram()
    {
        string path = Path.Combine(folder, "test.boose");
        string program = "real y = 99.99\r\nmoveto 100,100\r\nwrite \"\u00A3\" + y";

        store.Save(path, program);

        Assert.IsTrue(store.Exists(path));
        Assert.AreEqual(program, store.Load(path));
    }

    /// <summary>Saving again replaces the old program.</summary>
    [TestMethod]
    public void Save_Twice_ReplacesProgram()
    {
        string path = Path.Combine(folder, "test.boose");

        store.Save(path, "circle 10");
        store.Save(path, "rect 5,5");

        Assert.AreEqual("rect 5,5", store.Load(path));
    }

    /// <summary>A loaded program can be parsed and run.</summary>
    [TestMethod]
    public void LoadedProgram_CanBeRun()
    {
        string path = Path.Combine(folder, "drawing.boose");
        store.Save(path, "moveto 100,100\ncircle 50");

        FakeCanvas canvas = TestRunner.Run(store.Load(path));

        Assert.AreEqual((100, 100, 50), canvas.Circles[0]);
    }

    /// <summary>Loading a file that doesn't exist throws a ProgramFileException.</summary>
    [TestMethod]
    public void Load_MissingFile_ThrowsProgramFileException()
    {
        string path = Path.Combine(folder, "missing.boose");

        Assert.IsFalse(store.Exists(path));
        Assert.ThrowsExactly<ProgramFileException>(() => store.Load(path));
    }

    /// <summary>An empty file name is rejected for both load and save.</summary>
    /// <param name="name">The empty name.</param>
    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void EmptyName_ThrowsProgramFileException(string name)
    {
        Assert.ThrowsExactly<ProgramFileException>(() => store.Load(name));
        Assert.ThrowsExactly<ProgramFileException>(() => store.Save(name, "circle 10"));
    }

    /// <summary>Saving into a folder that doesn't exist throws a ProgramFileException, not an IOException.</summary>
    [TestMethod]
    public void Save_ToMissingFolder_ThrowsProgramFileException()
    {
        string path = Path.Combine(folder, "no_such_folder", "test.boose");

        Assert.ThrowsExactly<ProgramFileException>(() => store.Save(path, "circle 10"));
    }

    /// <summary>ProgramFileException is part of the BOOSEException hierarchy, so the app's catch handles it.</summary>
    [TestMethod]
    public void ProgramFileException_IsBOOSEException()
    {
        Assert.IsInstanceOfType(new ProgramFileException("x"), typeof(BOOSEException));
    }

    /// <summary>An example program from the tutor's folder loads and runs.</summary>
    [TestMethod]
    public void ExampleFile_LoadsAndRuns()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "BOOSEexamplePrograms", "1BasicDrawing", "1restrictedDrawing.boose");

        string program = store.Load(path);
        FakeCanvas canvas = TestRunner.Run(program);

        Assert.AreEqual(1, canvas.Circles.Count);
    }
}