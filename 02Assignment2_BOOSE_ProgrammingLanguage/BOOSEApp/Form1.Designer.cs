namespace BOOSEApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        programTextBox = new TextBox();
        outputPictureBox = new PictureBox();
        runButton = new Button();
        loadButton = new Button();
        saveButton = new Button();
        saveImageButton = new Button();
        messagesTextBox = new TextBox();
        ((System.ComponentModel.ISupportInitialize)outputPictureBox).BeginInit();
        SuspendLayout();
        // 
        // programTextBox
        // 
        programTextBox.AcceptsTab = true;
        programTextBox.Font = new Font("Consolas", 10F);
        programTextBox.Location = new Point(12, 12);
        programTextBox.Multiline = true;
        programTextBox.Name = "programTextBox";
        programTextBox.ScrollBars = ScrollBars.Both;
        programTextBox.Size = new Size(360, 440);
        programTextBox.TabIndex = 0;
        programTextBox.WordWrap = false;
        programTextBox.TextChanged += ProgramTextBox_TextChanged;
        // 
        // outputPictureBox
        // 
        outputPictureBox.BackColor = Color.LightGray;
        outputPictureBox.BorderStyle = BorderStyle.FixedSingle;
        outputPictureBox.Location = new Point(388, 12);
        outputPictureBox.Name = "outputPictureBox";
        outputPictureBox.Size = new Size(640, 480);
        outputPictureBox.TabIndex = 1;
        outputPictureBox.TabStop = false;
        // 
        // runButton
        // 
        runButton.Location = new Point(12, 462);
        runButton.Name = "runButton";
        runButton.Size = new Size(84, 30);
        runButton.TabIndex = 2;
        runButton.Text = "Run (F5)";
        runButton.UseVisualStyleBackColor = true;
        runButton.Click += RunButton_Click;
        // 
        // loadButton
        // 
        loadButton.Location = new Point(104, 462);
        loadButton.Name = "loadButton";
        loadButton.Size = new Size(84, 30);
        loadButton.TabIndex = 4;
        loadButton.Text = "Load...";
        loadButton.UseVisualStyleBackColor = true;
        loadButton.Click += LoadButton_Click;
        // 
        // saveButton
        // 
        saveButton.Location = new Point(196, 462);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(84, 30);
        saveButton.TabIndex = 5;
        saveButton.Text = "Save...";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += SaveButton_Click;
        // 
        // saveImageButton
        // 
        saveImageButton.Location = new Point(288, 462);
        saveImageButton.Name = "saveImageButton";
        saveImageButton.Size = new Size(84, 30);
        saveImageButton.TabIndex = 6;
        saveImageButton.Text = "Save PNG...";
        saveImageButton.UseVisualStyleBackColor = true;
        saveImageButton.Click += SaveImageButton_Click;
        // 
        // messagesTextBox
        // 
        messagesTextBox.Font = new Font("Consolas", 9F);
        messagesTextBox.Location = new Point(12, 504);
        messagesTextBox.Multiline = true;
        messagesTextBox.Name = "messagesTextBox";
        messagesTextBox.ReadOnly = true;
        messagesTextBox.ScrollBars = ScrollBars.Vertical;
        messagesTextBox.Size = new Size(1016, 110);
        messagesTextBox.TabIndex = 3;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 626);
        Controls.Add(saveImageButton);
        Controls.Add(saveButton);
        Controls.Add(loadButton);
        Controls.Add(messagesTextBox);
        Controls.Add(runButton);
        Controls.Add(outputPictureBox);
        Controls.Add(programTextBox);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "Form1";
        Text = "BOOSE Interpreter";
        FormClosing += Form1_FormClosing;
        FormClosed += Form1_FormClosed;
        KeyDown += Form1_KeyDown;
        ((System.ComponentModel.ISupportInitialize)outputPictureBox).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox programTextBox;
    private PictureBox outputPictureBox;
    private Button runButton;
    private Button loadButton;
    private Button saveButton;
    private Button saveImageButton;
    private TextBox messagesTextBox;
}