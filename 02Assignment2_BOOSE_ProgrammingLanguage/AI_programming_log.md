# AI Programming Log – Component 2 (BOOSE)
AI used: Claude Opus 5.5

---
## Entry 0 – 20–22 Dec 2026 – Setup guidance (Claude Opus 5.5)
### Summary
## Entry 0 – 20–22 Dec 2026 – Setup guidance (Claude Opus 5.5)
### Summary

### Full conversation
[paste the share link to this chat here]
### Full conversation
[paste the share link to this chat here]

---
## Entry 1 – [date, time] – [branch]
### Prompt
Used Claude to guide me through setting up Component 2: reading the brief (V1.6),
understanding what is required (this year BOOSE is written from scratch, not using
BOOSE.dll), cloning the BOOSE-Docs repo for the interfaces, exceptions, cheat sheet
and example programs, creating the setup-boose-solution branch, the BOOSEInterpreter
solution (BOOSE library, BOOSEApp WinForms, BOOSETests MSTest, all .NET 10), the two
log files, and adding the provided exception hierarchy. No BOOSE program code was
generated in this session.
### Response
I'm writing a compiler and runtime for a small language called BOOSE, in C# (.NET 10),
for my Advanced Software Engineering assignment. The language is described in the cheat
sheet at C:\Users\WELCOME\Downloads\BOOSE-Docs\BOOSEcheatSheet.md. The interfaces in
BOOSE\Interfaces and the exceptions in BOOSE\Exceptions are provided by my tutor and I
MUST conform to them exactly – do not change those files.

My solution (BOOSEInterpreter.slnx) has three projects:
- BOOSE: a class library with no UI code (namespaces BOOSE.Interfaces, BOOSE.Exceptions,
  BOOSE.Commands, BOOSE.BOOSEarchitecture)
- BOOSEApp: a WinForms front end (multi-line TextBox, PictureBox, Run button)
- BOOSETests: MSTest unit tests

Requirements:
- Two stages: first compile the whole program (each command's Compile) and report
  syntax errors with line numbers; only if that succeeds, run it (each command's Execute)
  and report runtime errors. Use the provided exceptions.
- Commands are created by a factory (Factory pattern; I want the factory to be a Singleton).
- It must be extensible: someone else should be able to add a new command class and
  register it without changing the parser or runtime.

For this FIRST step only, do NOT implement any commands yet. Please:
1. Explain the architecture: how Parser, CommandFactory, StoredProgram, Command and
   Evaluation fit together and which interface each implements.
2. Create the skeleton classes the interfaces depend on so the BOOSE library compiles:
   BOOSE.BOOSEarchitecture.StoredProgram, BOOSE.Commands.Command (abstract),
   BOOSE.Commands.Evaluation (abstract), a CommandFactory and a Parser.
   Use XML comments on every class and method. Then run dotnet build to check.
3. List any assumptions you made or anything in the interfaces that looks odd.

### Critique
### Critique
**What worked:** The skeleton built first time (all 3 projects succeeded) and conforms
to the provided interfaces without changing them. The architecture is clear: Parser ->
CommandFactory -> StoredProgram, with every command extending Command. The factory uses a
registry (Register), so new commands can be added without changing the parser or runtime.

**Problems and flaws I found in the AI's code:**
1. **Non-BOOSE exceptions are not caught.** StoredProgram.Run() and Parser.ParseProgram()
   only catch BOOSEException. EvaluateExpression() throws NotImplementedException, and a
   command using int.Parse() could throw FormatException – neither is a BOOSEException,
   so they would escape and crash the app instead of being reported to the user.
   Fix planned: commands must convert such errors into CommandException.
2. **Commas break parameters.** Command.Compile() splits on every comma, so
   `write "Hello, world"` would be split into two parameters. Commands like write will
   need to override Compile().
3. **Assignment only works with spaces.** The parser detects "x = 5" but "x=5" becomes
   the command word "x=5" and fails with "No such command". Needs fixing in the variables step.
4. **Runtime errors lose their type.** Run() wraps every error in StoredProgramException,
   so the UI can't tell a CanvasException from a CommandException. Acceptable for now
   because the message keeps the line number and the original text.
5. **No infinite-loop protection.** Run() will loop forever on a bad while loop and
   freeze the UI. Needs a limit or a cancel option when loops are added.
6. **Singleton side effects.** Because CommandFactory is a Singleton, commands registered
   in one unit test stay registered for the others. Tests must not depend on the
   registry being empty.
7. **`null!` hides a possible crash.** Command.Program is set to null! so the compiler
   doesn't warn, but calling Execute() before Set() would throw NullReferenceException.

**Agreed with the AI's notes on the interfaces:** the ICommand comments for Compile and
Execute look swapped; the interfaces use concrete classes (StoredProgram, Command), which
reduces how swappable they are; and a Singleton conflicts with the ICommandFactory comment
about inheriting from the factory, so I used registration instead.

**Assumption to check:** the AI made variable and command names case-insensitive. I need
to check the BOOSE guide to confirm this is right.

### Commit
- Add provided BOOSE interfaces with Command, Evaluation and StoredProgram skeleton classes (Entry 1)
- Add CommandFactory as a Singleton with a command registry (Factory pattern)
- Add Parser that compiles each line and collects syntax errors with line numbers

## Entry 2 – 23 Dec 2026 – feature1-basic-drawing (Claude Opus 5.5)
### Prompt
Next step: drawing. The BOOSE library must stay free of UI code, but commands need to draw.
Using the provided ICanvas interface:
1. Add a way for commands to reach the canvas through their StoredProgram (e.g. a Canvas
   property), without the library depending on WinForms.
2. Write AppCanvas in the BOOSEApp project: an ICanvas implementation that draws on a
   Bitmap with System.Drawing, keeps the pen position (Xpos, Ypos) and colour, and returns
   the Bitmap from getBitmap().
3. Explain how this keeps the library testable (I want to unit test moveto and drawto
   without a real window).
Use XML comments on every class and method.
### Response
### Critique
### Critique
**What worked:** The design keeps the BOOSE library free of UI code: StoredProgram only
knows the ICanvas interface, and the WinForms drawing is in AppCanvas in BOOSEApp. This
means I can unit test drawing commands with a fake canvas instead of a real window.
Both changes built first time.

**Problems and flaws I found:**
1. **Possible crash when the canvas is re-created.** AppCanvas.Set() disposes the old
   Bitmap. If the form is still showing that Bitmap in the PictureBox, WinForms will try
   to paint a disposed image and crash ("Parameter is not valid"). The form must give the
   PictureBox the new Bitmap every time Set() is called.
2. **No error for drawing off the canvas.** SetColour() checks its values, but MoveTo(),
   DrawTo() and the shapes accept any coordinates, including negative ones. Anything
   outside the canvas is silently cut off, so the user gets no message.
3. **Tri() shape is invented.** ICanvas requires Tri(), but BOOSE has no triangle command,
   so the AI chose its own shape (apex at top centre). It's unused for now.
4. **getBitmap() returns object**, so the form must cast it to Bitmap. This keeps the
   interface UI-independent, but a wrong cast would only fail at run time.
5. **Hard-coded values:** the font (Segoe UI, 10) and pen width (1 pixel) are fixed.
6. **A missing canvas is only found at run time.** StoredProgram.Canvas can be null; if
   the front end forgets to set it, the first drawing command fails with "No canvas has
   been set" instead of being caught earlier.
7. **AppCanvas can't be tested by BOOSETests**, because BOOSEApp is Windows-only
   (net10.0-windows) and the test project is net10.0. The AI pointed this out; I'll test
   commands with a fake canvas instead.

**My own note:** I committed AppCanvas before the StoredProgram/Command change, the
opposite order to the AI's plan. It made no difference because AppCanvas doesn't use
the new Canvas property.


### Commit
- Add AppCanvas: WinForms ICanvas implementation drawing on a Bitmap
- Give StoredProgram an ICanvas property so commands can draw without UI dependencies