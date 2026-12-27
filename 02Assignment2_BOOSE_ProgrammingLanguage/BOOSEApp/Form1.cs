using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSEApp;

/// <summary>
/// Main window of the BOOSE interpreter. The user types a BOOSE program, presses Run,
/// and sees the drawing in the PictureBox and any errors in the messages box.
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

    private readonly AppCanvas canvas;
    private readonly StoredProgram program;
    private readonly Parser parser;

    /// <summary>
    /// Creates the form, the canvas (sized to the PictureBox), the stored program and the parser.
    /// </summary>
    public Form1()
    {
        InitializeComponent();
        canvas = new AppCanvas(outputPictureBox.ClientSize.Width, outputPictureBox.ClientSize.Height);
        program = new StoredProgram(canvas);
        parser = new Parser(CommandFactory.Instance, program);
        programTextBox.Text = SampleProgram;
        ShowCanvas();
    }

    /// <summary>
    /// Compiles the program in the text box and, if there are no syntax errors, runs it.
    /// </summary>
    /// <param name="sender">The Run button.</param>
    /// <param name="e">Event data (not used).</param>
    private void RunButton_Click(object? sender, EventArgs e)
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

    /// <summary>Releases the canvas's drawing resources when the window closes.</summary>
    /// <param name="sender">The form.</param>
    /// <param name="e">Event data (not used).</param>
    private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
    {
        canvas.Dispose();
    }
}