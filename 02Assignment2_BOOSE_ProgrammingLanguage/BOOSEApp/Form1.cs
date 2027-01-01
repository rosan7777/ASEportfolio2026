using System.Drawing.Imaging;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Storage;

namespace BOOSEApp;

/// <summary>
/// Main window of the BOOSE interpreter. The user types a BOOSE program (or loads one from a
/// file), presses Run, and sees the drawing in the PictureBox and any errors in the messages
/// box. Programs can be saved as .boose files and the drawing can be saved as a PNG image.
/// Shortcuts: F5 runs, Ctrl+O loads, Ctrl+S saves.
/// </summary>
public partial class Form1 : Form
{
    /// <summary>The program shown when the app starts (the 1restrictedDrawing example).</summary>
    private const string SampleProgram =
        "*demonstrate BOOSE working with no commands that violate restrictions\r\n" +
        "moveto 100,100\r\n" +
        "pen 0,255,0\r\n" +
        "circle 50\r\n" +
        "pen 255,0,0\r\n" +
        "moveto 150,50\r\n" +
        "rect 50,100";

    /// <summary>The window title before the file name.</summary>
    private const string AppTitle = "BOOSE Interpreter";

    /// <summary>The file types offered when loading or saving a program.</summary>
    private const string ProgramFilter = "BOOSE programs (*.boose)|*.boose|Text files (*.txt)|*.txt|All files (*.*)|*.*";

    private readonly AppCanvas canvas;
    private readonly StoredProgram program;
    private readonly Parser parser;
    private readonly IProgramStore store = new FileProgramStore();
    private string? currentFile;
    private bool unsavedChanges;

    /// <summary>
    /// Creates the form, the canvas (sized to the PictureBox), the stored program and the parser,
    /// and shows the sample program.
    /// </summary>
    public Form1()
    {
        InitializeComponent();
        canvas = new AppCanvas(outputPictureBox.ClientSize.Width, outputPictureBox.ClientSize.Height);
        program = new StoredProgram(canvas);
        parser = new Parser(CommandFactory.Instance, program);
        programTextBox.Text = SampleProgram;
        unsavedChanges = false;
        UpdateTitle();
        ShowCanvas();
    }

    /// <summary>Runs the program when the Run button is pressed.</summary>
    /// <param name="sender">The Run button.</param>
    /// <param name="e">Event data (not used).</param>
    private void RunButton_Click(object? sender, EventArgs e)
    {
        RunProgram();
    }

    /// <summary>Loads a program from a file when the Load button is pressed.</summary>
    /// <param name="sender">The Load button.</param>
    /// <param name="e">Event data (not used).</param>
    private void LoadButton_Click(object? sender, EventArgs e)
    {
        LoadProgram();
    }

    /// <summary>Saves the program, always asking for a file name, when the Save button is pressed.</summary>
    /// <param name="sender">The Save button.</param>
    /// <param name="e">Event data (not used).</param>
    private void SaveButton_Click(object? sender, EventArgs e)
    {
        SaveProgram(askForName: true);
    }

    /// <summary>Saves the current drawing as a PNG image when the Save image button is pressed.</summary>
    /// <param name="sender">The Save image button.</param>
    /// <param name="e">Event data (not used).</param>
    private void SaveImageButton_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Save the drawing as an image",
            Filter = "PNG image (*.png)|*.png",
            DefaultExt = "png",
            AddExtension = true,
            FileName = Path.GetFileNameWithoutExtension(currentFile ?? "drawing") + ".png"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            ((Bitmap)canvas.getBitmap()).Save(dialog.FileName, ImageFormat.Png);
            ShowMessage($"Drawing saved as {Path.GetFileName(dialog.FileName)}.");
        }
        catch (Exception ex)
        {
            ShowMessage("The image could not be saved: " + ex.Message);
        }
    }

    /// <summary>Marks the program as changed whenever the user edits it.</summary>
    /// <param name="sender">The program text box.</param>
    /// <param name="e">Event data (not used).</param>
    private void ProgramTextBox_TextChanged(object? sender, EventArgs e)
    {
        if (!unsavedChanges)
        {
            unsavedChanges = true;
            UpdateTitle();
        }
    }

    /// <summary>Keyboard shortcuts: F5 runs, Ctrl+O loads, Ctrl+S saves.</summary>
    /// <param name="sender">The form.</param>
    /// <param name="e">The key that was pressed.</param>
    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            RunProgram();
            e.SuppressKeyPress = true;
        }
        else if (e.Control && e.KeyCode == Keys.O)
        {
            LoadProgram();
            e.SuppressKeyPress = true;
        }
        else if (e.Control && e.KeyCode == Keys.S)
        {
            SaveProgram(askForName: currentFile == null);
            e.SuppressKeyPress = true;
        }
    }

    /// <summary>Asks before closing if the program has unsaved changes.</summary>
    /// <param name="sender">The form.</param>
    /// <param name="e">Lets the close be cancelled.</param>
    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!ConfirmDiscardChanges())
            e.Cancel = true;
    }

    /// <summary>Releases the canvas's drawing resources when the window closes.</summary>
    /// <param name="sender">The form.</param>
    /// <param name="e">Event data (not used).</param>
    private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
    {
        canvas.Dispose();
    }

    /// <summary>
    /// Compiles the program in the text box and, if there are no syntax errors, runs it.
    /// </summary>
    private void RunProgram()
    {
        messagesTextBox.Clear();
        canvas.Reset();
        canvas.Clear();
        try
        {
            parser.ParseProgram(programTextBox.Text);
            program.Run();
            ShowMessage("Program ran successfully.");
        }
        catch (ParserException ex)
        {
            ShowMessage("Syntax errors (program not run):" + Environment.NewLine + ex.Message);
        }
        catch (BOOSEException ex)
        {
            ShowMessage(ex.Message);
        }
        catch (Exception ex)
        {
            ShowMessage("Unexpected error: " + ex.Message);
        }
        finally
        {
            ShowCanvas();
        }
    }

    /// <summary>
    /// Asks for a file and loads it into the text box, after checking that unsaved changes
    /// can be discarded.
    /// </summary>
    private void LoadProgram()
    {
        if (!ConfirmDiscardChanges())
            return;

        using var dialog = new OpenFileDialog
        {
            Title = "Load a BOOSE program",
            Filter = ProgramFilter
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            string text = store.Load(dialog.FileName);
            programTextBox.Text = text.Replace("\r\n", "\n").Replace("\n", "\r\n");   // a TextBox needs \r\n line breaks
            currentFile = dialog.FileName;
            unsavedChanges = false;
            UpdateTitle();
            ShowMessage($"Loaded {Path.GetFileName(currentFile)}. Press Run (F5) to run it.");
        }
        catch (ProgramFileException ex)
        {
            ShowMessage(ex.Message);
        }
    }

    /// <summary>Saves the program to the current file, or asks for a file name first.</summary>
    /// <param name="askForName">True to always ask for a file name (Save button); false to reuse the current file (Ctrl+S).</param>
    /// <returns>True if the program was saved.</returns>
    private bool SaveProgram(bool askForName)
    {
        string? path = currentFile;
        if (askForName || path == null)
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Save the BOOSE program",
                Filter = ProgramFilter,
                DefaultExt = "boose",
                AddExtension = true,
                FileName = Path.GetFileName(currentFile ?? "program.boose")
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return false;
            path = dialog.FileName;
        }

        try
        {
            store.Save(path, programTextBox.Text);
            currentFile = path;
            unsavedChanges = false;
            UpdateTitle();
            ShowMessage($"Saved {Path.GetFileName(path)}.");
            return true;
        }
        catch (ProgramFileException ex)
        {
            ShowMessage(ex.Message);
            return false;
        }
    }

    /// <summary>
    /// If there are unsaved changes, asks the user whether to save them first.
    /// </summary>
    /// <returns>True if it is fine to carry on (saved, or the user chose to discard); false to stop.</returns>
    private bool ConfirmDiscardChanges()
    {
        if (!unsavedChanges)
            return true;

        DialogResult answer = MessageBox.Show(this,
            "The program has unsaved changes. Do you want to save them first?",
            AppTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
        return answer switch
        {
            DialogResult.Yes => SaveProgram(askForName: currentFile == null),
            DialogResult.No => true,
            _ => false
        };
    }

    /// <summary>Shows the file name in the window title, with * when there are unsaved changes.</summary>
    private void UpdateTitle()
    {
        string name = currentFile == null ? "untitled" : Path.GetFileName(currentFile);
        Text = $"{AppTitle} - {name}{(unsavedChanges ? " *" : string.Empty)}";
    }

    /// <summary>Shows the canvas bitmap in the PictureBox and repaints it.</summary>
    private void ShowCanvas()
    {
        outputPictureBox.Image = (Bitmap)canvas.getBitmap();
        outputPictureBox.Refresh();
    }

    /// <summary>Shows a message in the messages box.</summary>
    /// <param name="text">The message to show.</param>
    private void ShowMessage(string text)
    {
        messagesTextBox.Text = text;
    }
}