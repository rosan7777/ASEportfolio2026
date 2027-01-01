# AI Programming Log – Component 2 (BOOSE)
AI used: Claude Opus 5.5

---
## Entry 0 – 20–22 Dec 2026 – Setup guidance (Claude Opus 5.5)
### Summary
Used Claude to guide me through setting up Component 2: reading the brief (V1.6),
cloning the BOOSE-Docs repo for the interfaces, exceptions, cheat sheet and example
programs, creating the setup-boose-solution branch, the BOOSEInterpreter solution
(BOOSE library, BOOSEApp WinForms, BOOSETests MSTest, all .NET 10), the two log
files, and adding the provided exception hierarchy. No BOOSE program code was
generated during setup. From Entry 1 onwards, the code was generated in this same chat.
### Full conversation
[paste the share link to this chat here]

---
## Entry 1 – 23 Dec 2026 – setup-boose-solution (Claude Opus 5.5)
### Prompt
I'm writing a compiler and runtime for a small language called BOOSE, in C# (.NET 10),
for my Advanced Software Engineering assignment. The attached cheat sheet describes the
language. The attached interfaces and exceptions are provided by my tutor and I MUST
conform to them exactly – I cannot change them.

My solution has three projects:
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
2. Give me the skeleton classes the interfaces depend on so the library compiles:
   BOOSE.BOOSEarchitecture.StoredProgram, BOOSE.Commands.Command (abstract),
   BOOSE.Commands.Evaluation (abstract), a CommandFactory and a Parser.
   Use XML comments on every class and method.
3. List any assumptions you made or anything in the interfaces that looks odd.

(Attached: BOOSEcheatSheet.md, the 6 files in BOOSEInterfaces, and BOOSEException.cs,
ParserException.cs, CommandException.cs, StoredProgramException.cs.)

### Response
#### 1. Architecture

```
 BOOSE program text
        |
        v
 +--------------+  "circle"   +------------------------+
 |   Parser     |------------>| CommandFactory         |  ICommandFactory
 |   IParser    |<------------| (Singleton, registry)  |
 +------+-------+  new Circle +------------------------+
        |  for each line: MakeCommand -> Set -> Compile -> Add
        v
 +----------------------+   holds    +---------------------------+
 | StoredProgram        |----------> | Command (abstract)        | ICommand
 | IStoredProgram       |            |   - Evaluation (abstract) | IEvaluation
 | commands, variables, |            |       (variables later)   |
 | PC                   |            +---------------------------+
 +------+---------------+
        |  Run(): while Commandsleft -> commands[PC++].Execute()
        v
   drawing / output (through ICanvas, later)
```

- **Parser (IParser)** – ParseProgram splits the text into lines and skips blanks and `*`
  comments. For each line it calls ParseCommand, which separates the command word from its
  parameters, asks the factory for the command object, calls Set then Compile, and adds it
  to the StoredProgram. Every syntax error is caught and collected with its line number; if
  there were any, one ParserException listing them all is thrown, so the program never runs
  with syntax errors.
- **CommandFactory (ICommandFactory)** – a Singleton (private constructor, Instance
  property). It holds a registry mapping command names to "how to create one" functions. A
  new command is added with `CommandFactory.Instance.Register("circle", () => new Circle());`
  so the parser and runtime never change – that is the extensibility requirement.
- **StoredProgram (IStoredProgram)** – the runtime. It stores the compiled commands, the
  variables and the program counter (PC). Run() resets the PC and executes commands until
  none are left. The PC is incremented before each Execute(), so later if/while/method
  commands can jump simply by setting PC. A runtime error is reported as a
  StoredProgramException with the line number.
- **Command (abstract, ICommand)** – base for every command. Set stores the program and the
  raw parameter text; Compile splits the parameters on commas and calls CheckParameters.
  Each real command overrides CheckParameters (syntax checks) and Execute (what it does).
- **Evaluation (abstract, extends Command, IEvaluation)** – base for anything with a
  variable name, value and expression (int, real, arrays, assignments). Filled in during
  the variables step.

#### 2. Skeleton classes

The AI gave me five classes (full code not copied here; it is in the commits):

| File | What it does | Commit |
|---|---|---|
| `BOOSE\Commands\Command.cs` | Abstract base for every command: stores the program, parameter text and line number; Compile() splits parameters on commas and calls CheckParameters() | `9e88ae0` |
| `BOOSE\Commands\Evaluation.cs` | Abstract base for variables: VarName, Value, Expression (IEvaluation) | `9e88ae0` |
| `BOOSE\BOOSEarchitecture\StoredProgram.cs` | Runtime: list of commands, variables, PC; Run() executes until no commands are left and reports runtime errors with line numbers | `9e88ae0` |
| `BOOSE\BOOSEarchitecture\CommandFactory.cs` | Singleton factory with a registry: Register(name, creator), MakeCommand(name) throws FactoryException for unknown commands | `ac39c49` |
| `BOOSE\BOOSEarchitecture\Parser.cs` | Splits the program into lines, skips blanks and comments, creates/sets/compiles each command, collects all syntax errors with line numbers into one ParserException | `4c3d39f` |

#### 3. Assumptions and things in the interfaces that look odd

1. **The ICommand comments for Compile and Execute look swapped.** The Compile comment says
   the command should Add() itself to the program, while the Execute comment talks about
   breaking up the parameter list. IParser says the parser adds each command. I followed
   IParser: the parser adds, Compile checks parameters, Execute does the work.
2. **The interfaces depend on concrete classes.** ICommand.Set takes a StoredProgram (not an
   IStoredProgram) and IStoredProgram.Add takes a Command, while the factory returns an
   ICommand. So the parser has to check (`is Command`) before storing a command, and a
   different runtime class can't be swapped in.
3. **Singleton vs. the ICommandFactory comment.** The comment suggests extending the factory
   by inheriting and calling base.MakeCommand(). A Singleton with a private constructor
   can't be inherited, so extension works through Register instead.
4. **The IEvaluation comment says it is "not currently used"**, yet IStoredProgram.AddVariable
   takes an Evaluation. I used Evaluation as the base for variables.
5. **GetVarValue returns a string** while Value is an object, so values are converted to and
   from strings. I used the invariant culture, so 3.5 never becomes 3,5.
6. **RestrictionException** only applies to the tutor's library, so it isn't used.
7. **Assumptions:** line numbers start at 1; command names are case-insensitive; parameters
   are split on commas (commands like write will need to override Compile); the program
   stops at the first runtime error; `x=5` with no spaces isn't handled yet;
   EvaluateExpression throws NotImplementedException until the variables step.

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

---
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
#### How commands reach the canvas without the library knowing about WinForms

```
 BOOSE library (no UI)                          BOOSEApp (WinForms)
 +---------------------------+                  +--------------------------+
 | Command                   |                  | AppCanvas : ICanvas      |
 |   Canvas --> Program.Canvas                  |   Bitmap + Graphics      |
 | StoredProgram             |   ICanvas        |   Xpos, Ypos, colour     |
 |   ICanvas? Canvas <-------+------------------+                          |
 +---------------------------+                  +--------------------------+
                 ^
                 | ICanvas
 BOOSETests      |
 +---------------+-----------+
 | FakeCanvas : ICanvas      |  <- just records Xpos/Ypos, no window or bitmap
 +---------------------------+
```

- StoredProgram gets a **Canvas property of type ICanvas**. The library only knows the
  interface, never Bitmap or Graphics.
- Command gets a protected **Canvas** helper, so every drawing command can just write
  `Canvas.MoveTo(x, y)`.
- The **front end decides which canvas to use**: the WinForms app passes in an AppCanvas
  that draws on a real Bitmap; a unit test passes in a fake canvas that only stores the pen
  position. That's why moveto and drawto can be tested without a window – the test runs the
  command, then checks fakeCanvas.Xpos and fakeCanvas.Ypos.

#### Code given

The AI gave me these changes (full code not copied here; it is in the commits):

| File | What it does | Commit |
|---|---|---|
| `BOOSE\BOOSEarchitecture\StoredProgram.cs` | Added `ICanvas? Canvas` property and two constructors (with and without a canvas) | `db59e3d` |
| `BOOSE\Commands\Command.cs` | Added a protected `Canvas` helper that throws CommandException if the program has no canvas | `db59e3d` |
| `BOOSEApp\AppCanvas.cs` | New WinForms ICanvas implementation: draws on a Bitmap with System.Drawing, keeps Xpos/Ypos and pen colour, validates colours (0–255) and sizes with CanvasException, implements MoveTo, DrawTo, Circle, Rect, Tri, WriteText, Clear, Reset, getBitmap and Dispose | `7250bee` |

#### Assumptions and odd points

1. **ICanvas has Tri and a filled flag** that none of the basic BOOSE commands use. I
   implemented them because the interface requires them; Tri's shape (apex at top centre)
   is my own choice.
2. **getBitmap() returns object**, keeping ICanvas free of System.Drawing – the form must
   cast it to Bitmap.
3. **Colour errors are runtime errors:** SetColour throws a CanvasException for values
   outside 0–255. The pen command will still check it has 3 parameters at compile time.
4. **No bounds checking:** drawing outside the canvas is silently clipped.
5. **AppCanvas lives in BOOSEApp (Windows only)**, so the test project (plain net10.0) can't
   test it directly; tests use a fake canvas instead.
6. **AppCanvas holds GDI resources**, so the form must call Dispose() when it closes.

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

---
## Entry 3 – 24 Dec 2026 – feature1-basic-drawing (Claude Opus 5.5)
### Prompt
Now build the WinForms front end in BOOSEApp (Form1). I want: a multi-line TextBox for the
BOOSE program, a PictureBox that shows the AppCanvas bitmap, a Run button, and a read-only
messages box for errors. When Run is clicked: clear and reset the canvas, parse the program
(show syntax errors and do not run if there are any), otherwise run it and show any runtime
error. Use CommandFactory.Instance, a StoredProgram with the AppCanvas, and the Parser.
Dispose the canvas when the form closes. Give me the whole Form1.cs and Form1.Designer.cs,
with XML comments.

### Response
#### How the form works

```
 +-----------------------+-------------------------------------+
 | programTextBox        | outputPictureBox                    |
 | (BOOSE program)       | (shows AppCanvas bitmap)            |
 +-----------------------+                                     |
 | [        Run        ] |                                     |
 +-----------------------+-------------------------------------+
 | messagesTextBox (syntax errors / runtime errors / success)  |
 +-------------------------------------------------------------+

 Run -> canvas.Reset + Clear -> parser.ParseProgram(text)
        |- ParserException  -> "Syntax errors (program not run)"
        |- ok -> program.Run()
                 |- BOOSEException -> runtime error with line number
                 |- ok -> "Program ran successfully."
       finally -> show the bitmap in the PictureBox
```

- The form creates one AppCanvas, one StoredProgram that uses it, and one Parser with the
  shared CommandFactory.Instance.
- The catch blocks go from most specific to least specific: ParserException (syntax),
  BOOSEException (runtime), then Exception as a safety net, so a bug in a command shows a
  message instead of crashing the app.
- The canvas size comes from the PictureBox's ClientSize (inside its border).
- The 1restrictedDrawing example is pre-loaded. No commands are registered yet, so Run
  should currently list "No such command" for each line.

#### Code given

| File | What it does | Commit |
|---|---|---|
| `BOOSEApp\Form1.Designer.cs` | Layout: program TextBox (Consolas, multi-line), 640x480 PictureBox, Run button, read-only messages TextBox; fixed-size window titled "BOOSE Interpreter" | ae6516d |
| `BOOSEApp\Form1.cs` | Creates AppCanvas, StoredProgram and Parser; Run button parses then runs, showing syntax or runtime errors; shows the bitmap; disposes the canvas on close | ae6516d |

#### Assumptions and odd points
1. One canvas for the whole session, never re-sized, which avoids the disposed-bitmap crash
   from Entry 2. The trade-off is a fixed window size.
2. On a high-DPI screen the PictureBox may scale up while the bitmap keeps its size,
   leaving a grey edge.
3. catch (Exception) is a safety net only; commands should still throw BOOSEExceptions.
4. The messages box only shows the last result, not a history.
### Critique
**What worked:** Tested by running the app with the 1restrictedDrawing example. The form
opened, and pressing Run listed all six syntax errors at once with the correct line numbers
(2–7). The comment on line 1 was skipped but still counted, so the numbers match the
program. The program was not run because of the errors, which is the two-stage
compile-then-run behaviour I asked for.

**Problems and flaws I found:**
1. **The error message is misleading for now.** "No such command 'moveto'" is correct
   because nothing is registered yet, but the factory gives the same message for a typo
   (e.g. "xmoveto") and for a real BOOSE command that hasn't been implemented. A user can't
   tell the difference.
2. **Long lines are hidden.** WordWrap is off, so the first comment line is cut off and
   needs the horizontal scroll bar.
3. **I can't see the canvas edge.** The canvas background and the PictureBox are both light
   grey, so I can't tell whether the bitmap fills the PictureBox. I need to check this on a
   high-DPI screen once shapes are drawn (the AI warned about this).
4. **The sample program is hard-coded** in Form1.cs. A Load button for .boose files would
   be better and would make running the example programs quicker.
5. **No line numbers in the program box**, so finding "Line 5" in a long program means
   counting lines by hand.

### Commit
- Build the BOOSE form: program box, canvas display, Run button and error messages

---
## Entry 4 – 24 Dec 2026 – feature1-basic-drawing (Claude Opus 5.5)
### Prompt
Implement the BOOSE commands moveto x,y and drawto x,y. Avoid repeating parameter-checking
code: put the shared logic (checking the number of parameters at compile time and turning a
parameter into an int) in an abstract base class that drawing commands extend. Register the
standard commands so that anyone using CommandFactory.Instance gets them automatically.
Then write MSTest unit tests (MSTest 4) in BOOSETests using a fake ICanvas: moveto sets the
pen position, drawto draws a line and moves the pen, wrong parameter counts are syntax
errors, and a multi-line program runs every line in order. XML comments everywhere.

### Response
#### Design
```
 Command (abstract)
   |- CanvasCommand (abstract)   CheckParameters: right number of parameters?
        |                        IntParameter(i): parameter i as an int
        |- MoveTo    2 params -> Canvas.MoveTo(x, y)
        |- DrawTo    2 params -> Canvas.DrawTo(x, y)

 CommandFactory()  -> RegisterStandardCommands(): "moveto", "drawto"
```
- **Template Method pattern:** CanvasCommand does the common work (parameter count check,
  number conversion); each command only says how many parameters it needs and what it does.
- The parameter **count** is checked at compile time (syntax error with line number). The
  **values** are converted at run time, so variables can be supported later.
- The factory registers the standard commands in its private constructor, so the form and
  the tests get them from CommandFactory.Instance with no extra setup.
- **Tests** use a FakeCanvas that records the pen position and every line drawn, and a
  TestRunner helper that parses and runs a BOOSE program on it.

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSE\Commands\CanvasCommand.cs` | Abstract base: parameter-count check (CommandException) and IntParameter() | 128c73a |
| `BOOSE\Commands\MoveTo.cs` | moveto x,y – moves the pen without drawing | 299c3e7 |
| `BOOSE\Commands\DrawTo.cs` | drawto x,y – draws a line from the pen to x,y | 299c3e7 |
| `BOOSE\BOOSEarchitecture\CommandFactory.cs` | Registers moveto and drawto in the constructor | 299c3e7 |
| `BOOSETests\FakeCanvas.cs`, `TestRunner.cs` | Test double for ICanvas and a helper to run BOOSE code | 1adffb6 |
| `BOOSETests\MoveToTests.cs`, `DrawToTests.cs`, `ParserTests.cs` | Unit tests (Test1.cs removed) | 1adffb6 |

#### Assumptions and odd points
1. Parameters must be plain whole numbers for now; `moveto x,y` with variables comes later.
2. A non-number such as `moveto abc,10` passes compile (the count is right) and fails at run time.
3. Standard commands are registered inside the factory, so the factory class must change
   when a new standard command is added (extra commands from others still use Register).

### Critique
**What worked:** All 13 unit tests pass (dotnet test: 13 succeeded, 0 failed). Moving the
shared parameter logic into CanvasCommand meant MoveTo and DrawTo are only a few lines
each, and new drawing commands (circle, rect, pen) can reuse it. The FakeCanvas let me
test pen positions and lines without opening a window, as planned in Entry 2.

**Problems and flaws I found:**
1. **Bad values are only found at run time.** `moveto abc,10` has the right number of
   parameters, so it passes compile and only fails when it runs. The compiler could
   already reject text that is neither a number nor a valid variable name.
2. **The runtime error hides the real exception.** My test for `moveto abc,10` has to
   expect StoredProgramException, not CommandException, because Run() wraps every error
   (the same flaw I noted in Entry 1, point 4).
3. **Unhelpful message for a missing comma.** `moveto 100 150` gives "should have 2 but
   has 1". That's correct, but it doesn't tell the user that BOOSE parameters must be
   separated by commas.
4. **Decimals are rejected.** `moveto 10.5,20` fails because IntParameter only accepts
   whole numbers. That's fine for literals, but when real variables are added a real
   value used as a coordinate must be rounded or reported clearly.
5. **Negative coordinates are accepted.** `moveto -50,-50` runs without any error and
   anything drawn there is invisible (links to Entry 2, point 2).
6. **The factory has to change for every standard command.** Registering standard
   commands in the CommandFactory constructor goes against the Open/Closed principle.
   The AI pointed this out; I accept it because extra commands can still be added with
   Register() without changing the factory.
7. **Tests run in parallel with a Singleton.** MSTestSettings runs test methods in
   parallel, and all tests share CommandFactory.Instance. This is safe now because no
   test calls Register(), but a future test that registers a command could affect
   others running at the same time.
8. **FakeCanvas is incomplete.** It ignores Circle, Rect and WriteText, so it must be
   extended before those commands can be tested.

### Commit
- Add CanvasCommand base class for parameter count checks and int parameters
- Add moveto and drawto commands and register them as standard commands
- Add unit tests for moveto, drawto and multi-line parsing with a fake canvas


---
## Entry 5 – 24 Dec 2026 – feature1-basic-drawing (Claude Opus 5.5)
### Prompt
Implement the BOOSE commands circle r (circle centred on the pen position) and rect w,h
(rectangle with its top-left corner at the pen position), reusing CanvasCommand. Negative
sizes should be a runtime error raised by the command itself, not only by the canvas, so it
can be unit tested. Register both as standard commands. Extend FakeCanvas to record circles
and rectangles, and write MSTest unit tests for both commands. XML comments everywhere.

### Response
#### Design
```
 CanvasCommand (abstract)
   |- Circle   1 param  -> radius >= 0 ? Canvas.Circle(radius, false) : CommandException
   |- Rect     2 params -> w,h >= 0    ? Canvas.Rect(w, h, false)     : CommandException
```
- Both reuse CanvasCommand, so the parameter count is checked at compile time and the
  values are converted at run time.
- The size check is in the command, so it works the same with any ICanvas (the real one
  and the fake one in the tests). Neither command moves the pen.
- FakeCanvas now records every circle (x, y, radius) and rectangle (x, y, width, height).

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSE\Commands\Circle.cs` | circle r – checks r is not negative, draws centred on the pen | c38e2f3 |
| `BOOSE\Commands\Rect.cs` | rect w,h – checks sizes are not negative, draws from the pen as top-left | c38e2f3 |
| `BOOSE\BOOSEarchitecture\CommandFactory.cs` | Registers circle and rect | 256b013 |
| `BOOSETests\FakeCanvas.cs` | Records circles and rectangles | edfe6c2 |
| `BOOSETests\CircleTests.cs`, `RectTests.cs` | Unit tests for both commands | 2d40804 |

#### Assumptions and odd points
1. Shapes are always drawn as outlines (filled = false); BOOSE has no fill command.
2. A radius or size of 0 is allowed (draws nothing visible) rather than being an error.
3. The negative-size check is now in two places (command and AppCanvas); the canvas check
   stays as a safety net for other callers.

### Critique
**What worked:** Tested in the app with moveto 100,100 / circle 50 / moveto 150,50 /
rect 50,100: the circle was centred on (100,100) and the rectangle's top-left corner was at
(150,50), exactly as the brief describes. All 22 unit tests pass. Reusing CanvasCommand
meant each command was only a few lines.

**Problems and flaws I found:**
1. **My own mistake – empty test files committed.** In commit edfe6c2 the new
   CircleTests.cs and RectTests.cs were empty because I hadn't saved them. I noticed the
   test count hadn't gone up and fixed it in 2d40804. Lesson: run dotnet test and check
   the count before every commit.
2. **The fake canvas can't prove the real drawing is right.** The tests check that Circle
   passes the pen position and radius to the canvas, but FakeCanvas doesn't draw, so they
   can't catch a mistake in AppCanvas (e.g. drawing the circle from its top-left corner
   instead of its centre). I checked that by eye in the app instead.
3. **Size checks are duplicated.** Negative sizes are checked in both the commands and
   AppCanvas. The AI kept the canvas check as a safety net, but if the rules change, both
   places must be updated.
4. **Huge values aren't handled.** `circle 2000000000` passes the checks, but AppCanvas
   calculates radius * 2, which overflows an int and becomes negative. That would cause
   a GDI error instead of a clear BOOSE message. Very large sizes should be rejected.
5. **Zero sizes are silently allowed.** `circle 0` or `rect 0,0` draws nothing and gives
   no message. Probably fine, but the user gets no feedback.
6. **The filled flag is never used.** ICanvas supports filled shapes, but BOOSE has no
   command to turn filling on, so circles and rectangles are always outlines. This could
   become part of an additional feature.

### Commit
- Add circle and rect commands with negative size checks
- Register circle and rect as standard commands
- Record shapes in FakeCanvas and add unit tests for circle and rect (test files were empty – my mistake)
- Add unit tests for circle and rect commands

---
## Entry 6 – 27 Dec 2026 – feature1-basic-drawing (Claude Opus 5.5)
### Prompt
Implement the remaining basic drawing commands: pen r,g,b (set the drawing colour; values
must be 0–255, otherwise a runtime error) and write text (draw text at the pen position;
text in double quotes should be written without the quotes, and commas inside the text
must not split it). The brief calls the colour command "pencolour" but the example programs
use "pen", so support both. Register them, extend FakeCanvas to record text, and write
MSTest unit tests. XML comments everywhere.

### Response
#### Design
```
 CanvasCommand (abstract)
   |- Pen        3 params -> each 0..255 ? Canvas.SetColour(r,g,b) : CommandException

 Command (abstract)
   |- Write      overrides Compile(): the whole parameter text is ONE parameter
                 "Hello, world" -> quotes removed at compile time -> Canvas.WriteText(text)

 Factory: "pen" and "pencolour" -> new Pen();  "write" -> new Write()
```
- Pen reuses CanvasCommand (3 parameters). The 0–255 check is in the command so it can be
  unit tested with the fake canvas.
- Write does not split on commas: it overrides Compile() and treats everything after
  "write" as one parameter. This fixes the comma problem from Entry 1 for write.
- Registering one class under two names shows the factory's flexibility.

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSE\Commands\Pen.cs` | pen r,g,b – checks 0–255, sets the canvas colour | `a47e6ea` |
| `BOOSE\Commands\Write.cs` | write text – one parameter, removes surrounding quotes, writes at the pen | `a47e6ea` |
| `BOOSE\BOOSEarchitecture\CommandFactory.cs` | Registers pen, pencolour and write | `53a7a63` |
| `BOOSEApp\AppCanvas.cs` | Follow-up: TextFont property (22pt bold), anti-aliased text | `dd6cc81` |
| `BOOSETests\FakeCanvas.cs` | Records text written | `701e3b6` |
| `BOOSETests\PenTests.cs`, `WriteTests.cs` | Unit tests | `701e3b6` |

#### Assumptions and odd points
1. write only handles literal text for now; `write "£" + 10` and `write length * width`
   need the expression evaluator in the variables step.
2. Text with an opening quote but no closing quote is written as it is, quote included.
3. The text is worked out once at compile time; that will have to move to Execute() when
   variables are added, because their values change while the program runs.

### Critique
**What worked:** All 31 unit tests pass. In the app, the 1restrictedDrawing example now
runs: a green circle and a red rectangle. "write "Hello, BOOSE!"" drew blue text at the pen
position with the comma kept, so overriding Compile() fixed the comma problem from Entry 1
for write. After the follow-up, the text is large, bold and smooth.

**Problems and flaws I found:**
1. **The brief and the example programs disagree.** The brief says `pencolour r,g,b` but
   every example uses `pen r,g,b`. I registered both names for the same class, which
   also shows the factory's flexibility.
2. **A bad literal colour is only caught at run time.** `pen 300,0,0` passes compile and
   fails when it runs. When the value is a plain number, it could be checked at compile
   time with a line number, like the parameter count.
3. **The colour check is duplicated** in Pen and AppCanvas.SetColour (the same issue as
   circle and rect in Entry 5).
4. **write can't handle expressions yet.** `write "£" + 10` would write the text exactly as
   typed, including the quotes and the + sign, instead of £10. This needs the expression
   evaluator from the variables step.
5. **write works out its text at compile time.** Once variables exist, `write total` must
   show the value when the line runs, not when it was compiled, so this has to move into
   Execute().
6. **Name clash risk.** The BOOSE command class is called Pen, the same as
   System.Drawing.Pen. AppCanvas only works because it doesn't import BOOSE.Commands;
   a file that imports both namespaces would need full names.
7. **Long text isn't wrapped.** With the bigger font, long text simply runs off the edge
   of the canvas.

### Commit
- Add pen and write commands
- Register pen, pencolour and write as standard commands
- Make canvas text larger, bold and anti-aliased with a configurable TextFont
- Record text in FakeCanvas and add unit tests for pen and write


---
## Entry 7 – 27 Dec 2026 – feature1-basic-drawing (Claude Opus 5.5)
### Prompt
The brief says all example programs in a section must run. Instead of only testing by hand,
copy the tutor's BOOSEexamplePrograms folder into the repo, make the test project copy the
.boose files to its output folder, and write unit tests that load and run both programs in
1BasicDrawing, checking the shapes and colours they produce. XML comments everywhere.

### Response
#### Design
```
 02Assignment2_BOOSE_ProgrammingLanguage
 |- BOOSEexamplePrograms\1BasicDrawing\*.boose   (tutor's files, unchanged)
 |- BOOSETests
     |- BOOSETests.csproj   copies ..\BOOSEexamplePrograms\**\*.boose to the test output
     |- TestRunner.RunFile("1BasicDrawing/1restrictedDrawing.boose")
     |- ExampleProgramTests  [DataRow] one test per example file + detailed checks
```
- The example files are kept exactly as the tutor wrote them (including the BOM and
  Windows line endings), so the tests prove the real files work.
- One data-driven test runs every basic drawing file; two more check the exact circles,
  rectangles and final colour each program should produce.

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSEexamplePrograms\` | The tutor's example programs (all sections) | (add hash) |
| `BOOSETests\BOOSETests.csproj` | Copies the .boose files into the test output folder | (add hash) |
| `BOOSETests\TestRunner.cs` | New RunFile() helper that loads a .boose file and runs it | (add hash) |
| `BOOSETests\ExampleProgramTests.cs` | Runs both 1BasicDrawing programs and checks their output | (add hash) |

#### Assumptions and odd points
1. File.ReadAllText removes the byte order mark (BOM) at the start of the files. If the
   text were read another way, line 1 would not start with "*" and would fail.
2. The tests check what is sent to the canvas, not the final picture; the picture itself
   is checked by eye against the tutor's .png files.

### Critique

**What worked:** All 35 unit tests pass, including the three that load the tutor's real
1BasicDrawing files. Both example programs also ran in the app, and the unrestricted one
matched the tutor's 1unrestrictedDrawing.png. Basic drawing (moveto, drawto, circle, rect,
pen, write) is complete.

**Problems and flaws I found:**
1. **New example files need a new DataRow.** The csproj copies every .boose file
   automatically, but the data-driven test only runs the files listed in DataRow. A
   better version would use DynamicData to find every file in a folder, so a new example
   is tested without changing the code.
2. **Detailed tests hard-code the expected shapes.** If the tutor changes an example,
   those tests will fail even though my interpreter is fine. That's acceptable because
   it would show me the example changed.
3. **The unrestricted program draws partly off the canvas.** The first circle (radius 150
   at 100,150) goes past the top-left edge. It's clipped without any message, as noted
   in Entries 2 and 4.
4. **The tests depend on the BOM being removed.** The files start with a byte order mark.
   File.ReadAllText removes it, but if the program text were read another way, line 1
   wouldn't start with "*" and would fail as an unknown command.
5. **The picture is only checked by eye.** FakeCanvas proves the right shapes are sent
   to the canvas, but comparing the drawing with the .png is still manual.
6. **The repo now contains the .png images** from the tutor's folder. They aren't needed
   by the tests, but keeping the folder identical makes it easy to update.

### Commit
- Add the tutor's BOOSE example programs to the repo for testing
- Run the 1BasicDrawing example programs as unit tests


---

---
## Entry 8 – 28 Dec 2026 – feature2-variables: expressions (Claude Opus 5.5)
### Prompt
Variables need expressions such as `2*radius`, `height - 15`, `2 * pi * radius` and
`"£" + y`. Design an expression evaluator for the BOOSE library from scratch, with no
external libraries or DataTable.Compute. It must support + - * / %, brackets, unary minus,
comparisons (< > <= >= = == != <>) and && || for the later if/while work, and text joined
with +. Syntax errors must be found at compile time; division by zero is a runtime error.
The evaluator should not depend on StoredProgram directly. XML comments everywhere.

### Response
#### Design (Interpreter pattern)
```
 Expression text  2 * pi * radius
        |
        |  ExpressionParser  (splits into tokens, then builds a tree)
        v
            [ multiply ]
            /          \
     [ multiply ]    [ radius ]
       /      \
    [ 2 ]    [ pi ]

 Precedence (lowest to highest):
   or  >  and  >  comparisons  >  plus/minus  >  times/divide  >  unary minus  >  numbers, names, brackets

 Each node works out its value, asking IVariableScope for variable values
```
- Each kind of expression is its own class (NumberNode, StringNode, VariableNode,
  UnaryNode, BinaryNode), all inheriting from ExpressionNode: this is the Interpreter
  design pattern.
- The tree is built once at compile time and evaluated every time the line runs, so a
  loop doesn't parse the same text again and again.
- IVariableScope is my own interface (GetValue, VariableExists). StoredProgram implements
  it, and the tests use a dictionary instead, so the evaluator can be tested on its own.
- VariableNames() lists every variable in an expression, so undeclared variables can be
  reported at compile time with a line number.

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSE\Expressions\IVariableScope.cs` | My own interface for looking up variable values | `0d67c24` |
| `BOOSE\Expressions\ExpressionNode.cs` | Abstract node, ToNumber and Format helpers | `0d67c24` |
| `BOOSE\Expressions\NumberNode.cs`, `StringNode.cs`, `VariableNode.cs` | Leaf nodes | `0d67c24` |
| `BOOSE\Expressions\UnaryNode.cs`, `BinaryNode.cs` | Operators, division by zero check, text joining | `0d67c24` |
| `BOOSE\Expressions\ExpressionParser.cs` | Tokeniser and recursive-descent parser | `9659994` |

#### Assumptions and odd points
1. All numbers are calculated as double; int variables convert the result when it is stored.
2. A single `=` inside an expression means "equals" (comparison), as in the BOOSE guide.
3. Results are formatted with up to 15 significant digits and a dot for decimals,
   whatever the PC's language settings are.

### Critique
**What worked:** The parser handled every expression in the 2Variables examples.
`2 * pi * radius` with pi = 3.14159 and radius = 27.7 gives 174.044086, and `"£" + y` gives
£99.99. 25 unit tests in ExpressionParserTests pass, using a dictionary scope instead of
StoredProgram, which shows the IVariableScope interface really separates the two.

**Problems and flaws I found:**
1. **Doubles aren't exact.** 0.1 + 0.2 is stored as 0.30000000000000004. Formatting to 15
   digits hides this when writing, but a comparison like `x == 0.3` could still be false.
2. **`=` means two things.** At the start of a line it's an assignment, inside an
   expression it's a comparison. It works, but it's confusing for the user.
3. **Error messages don't point at the column.** "Unexpected token" gives the line number
   but not where in the line the problem is.
4. **No functions.** There's no sqrt, sin or random. They aren't needed for the examples,
   but they'd be easy to add as a new node type.
5. **Text and numbers can be mixed silently.** `"5" + 3` gives the text "53", not 8.
   That matches the BOOSE guide, but could surprise a user.
6. **A very long expression could overflow the stack**, because each bracket adds a
   recursive call. That's very unlikely for BOOSE programs.

### Commit
- Add expression tree node classes and IVariableScope interface (Interpreter pattern)
- Add ExpressionParser: tokeniser and recursive-descent parser with operator precedence


---
## Entry 9 – 28 Dec 2026 – feature2-variables: int, real and assignment (Claude Opus 5.5)
### Prompt
Using the expression evaluator, add `int name [= expression]`, `real name [= expression]`
and assignment `name = expression` (with or without spaces, e.g. `x=5`). Drawing commands
and write must accept variables and expressions as parameters, e.g. `circle radius` and
`write length * width`. Declaring a variable twice, a bad name, or using an undeclared
variable must be syntax errors with line numbers. int must drop decimals; real keeps
them. Write MSTest unit tests and run the four int/real example programs as tests.

### Response
#### Design
```
 Evaluation
   |- VariableDeclaration (abstract, Template Method)
   |     compile: check the name, read the starting expression, register the variable
   |     run:     work out the expression and convert it
   |       |- Int    converts by dropping the decimals (with a range check)
   |       |- Real   keeps the decimals
 Command
   |- Assign   stores the value of an expression in an existing variable

 Parser:   a line that starts with a name followed by a single equals sign is an assignment
 Compile:  every expression is parsed and every variable in it must already be declared
 Run:      drawing commands work out their expressions and round them to whole numbers
```
- VariableDeclaration holds everything int and real share; each subclass only says how
  a value is converted (Template Method pattern).
- Variables are registered at compile time, so a later line that uses an undeclared
  variable is reported before the program runs.
- Expressions are evaluated in Execute(), so values are read when the line runs. This
  fixes the "write works out its text at compile time" problem from Entry 6.

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSE\BOOSEarchitecture\StoredProgram.cs` | Implements IVariableScope, stores variables, evaluates expressions | `638dc13` |
| `BOOSE\Commands\Command.cs`, `Evaluation.cs` | ParseExpression with compile-time variable checks; SetValue | `638dc13` |
| `BOOSE\Commands\VariableDeclaration.cs` | Shared base class for int and real | `3ac5a16` |
| `BOOSE\Commands\Int.cs`, `Real.cs` | int and real declarations | `3ac5a16` |
| `BOOSE\BOOSEarchitecture\CommandFactory.cs` | Registers int, real and assign | `3ac5a16`, `2ac5e2a` |
| `BOOSE\Commands\Assign.cs` | name = expression | `2ac5e2a` |
| `BOOSE\BOOSEarchitecture\Parser.cs` | Recognises assignments with or without spaces | `2ac5e2a` |
| `BOOSE\Commands\Write.cs` | Writes the value of an expression | `07d5d64` |
| `BOOSE\Commands\CanvasCommand.cs` | Parameters are expressions | `197f5e8` |
| `BOOSETests\MoveToTests.cs` | Tests for variables in moveto | `07d5d64` |
| `BOOSETests\DictionaryScope.cs`, `ExpressionParserTests.cs`, `IntTests.cs`, `RealTests.cs`, `AssignTests.cs`, `ExampleProgramTests.cs` | Unit tests | `52c5b0e` |

#### Assumptions and odd points
1. Variable names are not case-sensitive (`Radius` and `radius` are the same variable).
2. int truncates towards zero (7.9 becomes 7, -7.9 becomes -7), like a C# cast.
3. Drawing parameters are rounded to the nearest whole number (`circle 10.6` draws 11).
4. A variable without a value starts at 0.

### Critique
**What worked:** All four int/real example programs run. 1restrictedInts draws the green
circle and rectangle using variables, and 2unrestrictedReals writes 155 and 174.044086.
82 unit tests pass.

**Problems and flaws I found:**
1. **I committed a change without one of its files.** In 07d5d64, CanvasCommand.cs wasn't
   saved, so two tests failed on that commit; 197f5e8 fixed it. Lesson: check
   `git status` and run the tests before every commit. The same thing happened again
   with RealTests.cs (it was empty), but I caught that one before committing.
2. **int and drawing commands round differently.** `int x = 7.9` gives 7, but
   `circle 7.9` draws radius 8. Both are reasonable, but it's inconsistent.
3. **Re-declaring inside a loop will be a problem later.** Variables are registered at
   compile time, which is fine now. A method's local variables may need their own scope
   when methods are added.
4. **There's no text (string) variable type.** `write "£" + y` works, but text can't be
   stored in a variable. The brief doesn't ask for it.
5. **A variable can be used before its line runs** if a jump goes backwards over it. When
   loops arrive, the value it has is whatever it had last, not 0.
6. **Out-of-range ints** (bigger than about 2.1 billion) are a runtime error, not a
   compile-time error, even when the value is a plain number.

### Commit
- StoredProgram implements IVariableScope and evaluates expressions; commands parse expressions at compile time
- Add int and real variable declarations with a shared VariableDeclaration base class
- Add assignment command and detect assignments with or without spaces
- Allow variables and expressions in drawing command parameters and write
- Parse drawing command parameters as expressions (CanvasCommand was missed in the previous commit)
- Add unit tests for expressions, int, real and assignment, and run the 2Variables int/real examples



---
## Entry 10 – 28 Dec 2026 – feature2-variables: arrays, peek and poke (Claude Opus 5.5)
### Prompt
Add arrays as described in the BOOSE guide: `array int|real name size`, `poke name index =
expression` to store a value and `peek variable = name index` to read one. Indexes start
at 0. Support an optional second size for a two-dimensional array (`array int grid 10,2`).
An index out of range, or a size that isn't a positive whole number, must be a runtime
error; an undeclared array or a bad type must be a syntax error. Peek and poke should
share code. Write unit tests and run both array example programs.

### Response
#### Design
```
 Evaluation
   |- ArrayVariable    the sizes and one flat list of elements
                       (a 2D position becomes  row x columns + column, bounds checked)
 Command
   |- ArrayAccess (abstract)   shared: read the array name and index(es),
        |                      check the array exists, work out the indexes when it runs
        |- Poke    stores a value in one element
        |- Peek    copies one element into a variable

 Using an array name directly in an expression -> VarException ("use peek")
```
- ArrayAccess holds the code peek and poke share, so neither repeats the other.
- A 2D array is stored as one flat list. This keeps one code path for 1D and 2D.
- Sizes are expressions, so `array int nums size` works, and are checked when the line runs.

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSE\Commands\ArrayVariable.cs` | Array declaration, elements, bounds checking | `8321872` |
| `BOOSE\Commands\ArrayAccess.cs` | Shared base class for peek and poke | `8321872` |
| `BOOSE\Commands\Poke.cs`, `Peek.cs` | Write and read one element | `8321872` |
| `BOOSE\BOOSEarchitecture\StoredProgram.cs` | Array names can't be used directly in expressions | `8321872` |
| `BOOSE\BOOSEarchitecture\CommandFactory.cs` | Registers array, poke and peek | `1f1c94a` |
| `BOOSETests\ArrayTests.cs`, `ExampleProgramTests.cs` | Unit tests and the two array examples | `ce5917f` |

#### Assumptions and odd points
1. At most two dimensions, and at most 1,000,000 elements per size, to stop a typing
   mistake from using all the memory.
2. An int array truncates values stored in it, the same as an int variable.
3. Using an array name in an expression (`write nums`) is an error; peek must be used.

### Critique
**What worked:** Both array examples pass as unit tests: 3restrictedArrays draws a circle
of radius 99 and writes £99.99, both read from arrays. The 3unrestrictedArrays file says
"you will need to replace the Array class", but because this year everything is written
from scratch, it ran without changes. 97 unit tests pass.

**Problems and flaws I found:**
1. **I missed a file again.** In 8321872, CommandFactory.cs wasn't saved, so `array`,
   `poke` and `peek` weren't registered and the array programs would have failed with
   "No such command". The commit showed 5 files instead of 6; 1f1c94a fixed it. I now
   count the files in `git status` before committing.
2. **The total size isn't limited.** Each size is limited to 1,000,000, but a 2D array of
   1,000,000 × 1,000,000 overflows the multiplication. The total should also be limited.
3. **The 2D size uses a comma** (`10,2`), which differs from how indexes look in most
   languages. It follows the comma style of the other BOOSE commands.
4. **peek and poke use different orders.** poke is `array index = value`, peek is
   `variable = array index`. That follows the BOOSE guide, but it's easy to mix up.
5. **The array check is in two places.** StoredProgram.GetValue and Peek both check for
   ArrayVariable. A single helper would be tidier.
6. **Fractional indexes are rejected, not rounded.** `peek x = nums 2.5` is an error.
   That's deliberate, but drawing parameters round, so it's another inconsistency.

### Commit
- Add arrays with peek and poke, including two-dimensional arrays and bounds checking
- Register the array, poke and peek commands in the factory (missed in the previous commit)
- Add unit tests for arrays, peek and poke, and run the 2Variables array examples



---
## Entry 11 – 1 Jan 2027 – feature3-selection-iteration: if, else, while and for (Claude Opus 5.5)
### Prompt
Add selection and iteration to BOOSE as shown in the guide and the 3IfsAndLoops examples:
`if condition` with optional `else if condition` and `else`, closed by `end if`;
`while condition` ... `end while`; and `for variable = start to end [step amount]` ...
`end for`, where the step can be negative. Blocks must nest, and ifs must work inside
loops. Unmatched or wrongly closed blocks must be syntax errors with line numbers; a for
step of 0 must be a runtime error. The parser should not need to change when new block
types (such as methods) are added later. Write unit tests and run all six examples.

### Response
#### Design
```
 My own interfaces
   IBlockStart   a command that opens a block (if, while, for)
                 - its block type, its line number
                 - told by the parser which "end" closes it
                 - decides what happens when its "end" is reached
   IJumpTarget   somewhere an if can jump to when its condition is false
                 (else, else if, end if)

 Command
   |- ConditionalCommand (abstract)   one condition, parsed at compile time
   |     |- If      true: carry on;  false: jump to its first else / else if / end if
   |     |- While   false: jump past end while;  at end while: go back and check again
   |- For     sets the counter, checks the range;  at end for: add the step, loop again
   |- Else    reached by running on: skip to end if;  reached by a jump: run, or try next
   |- End     asks the block that opened it what to do next

 Parser: a stack of open blocks
   block start -> push     else -> attach to the if on top     end -> must match the top, pop
   anything still open at the end of the program -> "has no matching end" error
```
- Every command now knows its Index (its position in the program), so jumps are just
  changes to the program counter.
- The parser only knows about the IBlockStart interface, not If, While or For, so a new
  block type can be added without changing how blocks are matched.
- An if jumps to the next branch through IJumpTarget, so it doesn't need to know whether
  the next line is an else if, an else or an end if.
- A for loop counter that hasn't been declared is declared as an int automatically, and
  two loops can share the same counter name.

#### Code given
| File | What it does | Commit |
|---|---|---|
| 6 files containing the £ sign | Saved again as UTF-8 so the £ displays on GitHub | `ea018ff` |
| `BOOSE\Interfaces\IBlockStart.cs`, `IJumpTarget.cs` | My own interfaces for blocks and jump targets | `3ca8da4` |
| `BOOSE\Commands\End.cs` | end if / end while / end for | `3ca8da4` |
| `BOOSE\Commands\Command.cs` | New Index property | `3ca8da4` |
| `BOOSE\Commands\ConditionalCommand.cs` | Shared condition handling | `86c6240` |
| `BOOSE\Commands\If.cs`, `Else.cs` | if, else if and else | `86c6240` |
| `BOOSE\Commands\While.cs`, `For.cs` | The two loops | `86c6240` |
| `BOOSE\BOOSEarchitecture\CommandFactory.cs` | Registers if, else, while, for and end | `86c6240` |
| `BOOSE\BOOSEarchitecture\Parser.cs` | Matches blocks with a stack; block errors | `8f9ab7a` |
| `BOOSETests\IfTests.cs`, `WhileTests.cs`, `ForTests.cs`, `ExampleProgramTests.cs` | Unit tests and the six examples | `461b49a`, `60021e3` |

#### Assumptions and odd points
1. A condition can be a comparison (true/false) or a number, where anything other than 0
   counts as true. Text as a condition is a runtime error.
2. A for loop's end and step are worked out once when the loop starts, so changing them
   inside the loop has no effect. The counter itself can be changed inside the loop.
3. The end value is included when it is reached exactly (`for i = 1 to 3` runs 3 times).
4. After a for loop, the counter holds the first value past the end (4 in the example above).

### Critique
**What worked:** All six 3IfsAndLoops examples run. 1unrestrictedIfs takes the outer else
(green circle and square), 2unrestrictedWhiles draws 7 shrinking circles and 4 shrinking
squares, and 3unrestrictedFors runs its three loops (41 circles, including the one that
counts down with a negative step). I also tested a program in the app with a while loop
followed by a for loop containing an if/else: it drew 7 circles, then a row of 5 with the
3rd one red. 140 unit tests pass.

**Problems and flaws I found:**
1. **A file was pasted three times.** In 461b49a, WhileTests.cs contained the whole class
   three times, so the test project didn't build on that commit. 60021e3 fixed it. I
   committed without reading the test summary; I now wait for the total before committing.
2. **There is no protection against infinite loops.** `while 1 = 1` never ends, and the
   app freezes, because the program runs on the same thread as the window. A limit on
   the number of steps, or running in the background, is needed (planned for the
   miscellaneous section).
3. **One mistake can cause a second error message.** If an `if` line has an error (e.g. an
   undeclared variable), it isn't added, so its `end if` is then reported as "without a
   matching if" as well.
4. **Errors aren't listed in line order.** "No matching end" errors are added at the end of
   the list, after errors from later lines.
5. **A for loop with an int counter and a fractional step** (`step 0.5`) never moves,
   because the int drops the .5 every time, so the loop never ends.
6. **Single `=` in a condition** (`if i = 3`) is a comparison here but an assignment at the
   start of a line. It works, but a user could confuse the two.

### Commit
- Save the source files that contain the £ sign as UTF-8 so it displays correctly on GitHub
- Add IBlockStart and IJumpTarget interfaces, the end command, and a command Index for jumps
- Add if, else, else if, while and for commands with a shared ConditionalCommand base class
- Match if, else, while and for blocks with their end lines in the parser, with clear block errors
- Add unit tests for if, else if, else, while and for, and run all six 3IfsAndLoops examples
- Fix WhileTests.cs: remove the class that was pasted three times, so the tests build



---
## Entry 12 – 1 Jan 2027 – feature4-methods: method, end method and call (Claude Opus 5.5)
### Prompt
Add methods as shown in the BOOSE guide: `method int testMethod int one, int two` ...
`end method`, called with `call testMethod 10 15`. The method's result is set by assigning
to the method's name inside the body, and read afterwards by using that name
(`write testMethod`). The body must not run when the program reaches the definition, only
when it is called, and the program must carry on after the call. Calling an undefined
method or passing the wrong number of values must be syntax errors. Methods should work
with the existing block matching, not need a second parser. Write unit tests and run the
4Methods examples.

### Response
#### Design
```
 Method (a block, through my own IBlockStart interface)
   compile:  read the return type (optional), the name and the parameters
             declare a variable for the result (same name as the method)
             declare a variable for each parameter, register the method
   reached by running on:   skip the whole body (jump past end method)
   called:   save the parameters' old values and where to return to (a stack of calls)
             set the parameters, jump into the body
   at end method:  put the old parameter values back, return to the line after the call

 Call
   compile:  find the method, split the values, check the count, parse each value
   run:      work out the values, then ask the method to start

 Parser: nothing new was needed to match method / end method, because it only knows
         IBlockStart. One new rule: a method can't be defined inside another block.
```
- The result is a normal int or real variable, so any command can use it after the call.
- Saving and restoring parameter values on every call means a method can call itself
  (recursion). A limit of 1,000 waiting calls stops runaway recursion with a clear error.
- Values in a call can be separated by spaces (as in the guide) or by commas; a method
  with one parameter takes the whole text as one expression.

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSE\Commands\Method.cs` | Method definition, calls, return value, saved parameters | `39c76c2` |
| `BOOSE\Commands\Call.cs` | call name values | `39c76c2` |
| `BOOSE\Commands\End.cs` | Also accepts end method | `39c76c2` |
| `BOOSE\BOOSEarchitecture\StoredProgram.cs` | Keeps a list of the program's methods | `39c76c2` |
| `BOOSE\BOOSEarchitecture\CommandFactory.cs` | Registers method and call | `39c76c2` |
| `BOOSE\BOOSEarchitecture\Parser.cs` | A method can't be inside a loop or an if | `e99ac75` |
| `BOOSETests\MethodTests.cs`, `ExampleProgramTests.cs` | Unit tests and the two 4Methods examples | `f67a06b` |

#### Assumptions and odd points
1. The return type is optional. Without it, the method returns nothing and no result
   variable is made.
2. Parameters are int or real only (no arrays).
3. A method must be defined before the line that calls it.
4. Variables declared inside a method body are global, like every other variable.

### Critique
**What worked:** Both 4Methods examples run. 1unrestrictedMethods writes 150, draws a circle
of radius 150 using the method's result, then draws the 55 by 55 square from the global
variable. A factorial method that calls itself gives 120 for 5, which shows the saved
parameter values work. The parser matched method / end method with no change to the
matching code, which shows the IBlockStart interface paid off. 156 unit tests pass.

**Problems and flaws I found:**
1. **The first version split `call ring i * 10` into three values.** Splitting on spaces
   (as the guide does) breaks expressions with spaces. My unit test caught this before I
   committed; a one-parameter method now takes the whole text, and commas can be used
   for more than one value. A call like `call area w * 2 h` is still ambiguous.
2. **Parameters aren't really local.** They're global variables whose values are saved
   and restored. A parameter name can't be reused as a global variable name, and a
   variable declared inside the body is visible everywhere.
3. **The result is shared.** The result variable is global, so a recursive method must
   use the result of the inner call straight away, before calling again.
4. **Methods must come before their calls.** A language with real functions would allow
   a call to a method defined lower down; here that is a "not defined" syntax error.
5. **There's no early return.** The body always runs to `end method`.
6. **The test summary was missing from my screenshot** before I committed the tests, so I
   ran the tests again separately to confirm 156 pass.

### Commit
- Add method and call commands with return values, parameters and recursion support
- Report a syntax error when a method is defined inside a loop or an if
- Add unit tests for methods, calls and recursion, and run both 4Methods examples



---
## Entry 13 – 1 Jan 2027 – feature5-miscellaneous: step limit, error lists, misc examples (Claude Opus 5.5)
### Prompt
Check that the 5miscellaneous example programs (program size, bar chart, bullseye, colour
ramp) run, and add them as tests. Then fix two flaws from my earlier critiques: a loop that
never ends (`while 1 = 1`) freezes the app, so stop a run after a set number of steps with
a clear runtime error; and syntax errors are not listed in line order, and a broken block
line (e.g. an `if` using an undeclared variable) also produces extra errors for its `else`
and `end if`. Keep the limit changeable, and write unit tests for both fixes.

### Response
#### Design
```
 StoredProgram.Run
   counts every command it executes
   more than MaxSteps (default 1,000,000)  ->  runtime error with the line number
                                               "Is there a loop that never ends?"

 Parser.ParseProgram
   each error is stored with its line number, then all errors are sorted by line
   a block line (if / while / for / method) that fails to compile
        -> a placeholder block is opened in its place (FailedBlock, using IBlockStart)
        -> its else and end lines match the placeholder quietly, so only one error shows
```
- The step limit is a property, so a test (or a future settings screen) can lower or raise it.
- The placeholder is a private class inside the parser that implements IBlockStart, so the
  existing block-matching code handles it with no special cases except for else.
- The four miscellaneous programs already ran before any change. They only needed tests.

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSE\BOOSEarchitecture\StoredProgram.cs` | MaxSteps limit in Run | `027248b` |
| `BOOSE\BOOSEarchitecture\Parser.cs` | Errors in line order; FailedBlock placeholder | `493d3a2` |
| `BOOSETests\MiscellaneousTests.cs`, `ExampleProgramTests.cs` | Unit tests and the four 5miscellaneous examples | `6a8c8af` |

#### Assumptions and odd points
1. One million steps is enough for every example program (the largest uses a few hundred),
   while an endless loop stops within about a second.
2. A "step" is one command executed, so a long loop body uses up the limit faster than a
   short one.

### Critique
**What worked:** All four 5miscellaneous programs run: the bar chart draws 6 coloured bars
with their scores, the bullseye draws 8 rings and writes "Outer Area: 80424.704", and the
colour ramp ends with green at 225. In the app, `while 1 = 1` now stops with "the program
was stopped after 1000000 steps" instead of freezing. A test program with three mistakes
now shows exactly three errors, for lines 2, 7 and 8, in order. 169 unit tests pass.

**Problems and flaws I found:**
1. **My partial edit broke the build.** I first gave the Run method as a piece to swap in,
   and an extra closing brace was left behind, so the library didn't build. Replacing the
   whole file fixed it before anything was committed. Whole files are safer than pieces.
2. **The app still runs on the window's thread.** A long but finite program (close to a
   million steps) will make the window unresponsive for a moment. Running the program in
   the background would fix this.
3. **The step count isn't shown.** The limit can be changed in code but not from the app.
4. **The error line for an endless loop depends on timing.** It reports whichever line the
   limit ran out on (here the while line), not necessarily the line that causes the loop.
5. **Only the first word decides a placeholder.** A line like `iff x < 3` is reported as an
   unknown command, and its `end if` then gives a second error, because "iff" isn't a
   block word.

### Commit
- Stop a program after one million steps so a loop that never ends can't freeze the app
- List syntax errors in line order and stop a broken block line causing extra errors
- Add tests for the step limit and error list order, and run all four 5miscellaneous examples



---
## Entry 14 – 1 Jan 2027 – feature6-load-save: loading and saving programs (Claude Opus 5.5)
### Prompt
Additional feature, part 1: let the user load a BOOSE program from a file, save the
program to a file, and save the drawing as an image. Put the file handling in the
library, not the form, behind an interface of my own, so it can be unit-tested and
reused by the web version later. Report file problems with a new exception added to the
provided BOOSE hierarchy. In the app, add Load, Save and Save image buttons, keyboard
shortcuts, the file name in the window title, and a warning before unsaved changes are
lost. Keep every new file plain ASCII, so the encoding problem from Entry 11 can't return.

### Response
#### Design
```
 Library (BOOSE)
   IProgramStore (my own interface)   load by name, save by name, does it exist
     |- FileProgramStore              .boose text files, written as UTF-8
                                      empty name, missing file, file over 1 MB,
                                      disk errors  ->  ProgramFileException
   ProgramFileException  extends the provided BOOSEException

 Desktop app (BOOSEApp)
   Run (F5)   Load... (Ctrl+O)   Save... (Ctrl+S)   Save PNG...
   window title:  "BOOSE Interpreter - bar_chart.boose *"   (* = unsaved changes)
   loading or closing with unsaved changes  ->  Save / Don't save / Cancel
```
- The form only uses the IProgramStore interface, so a different store (e.g. browser
  storage in the web version, or a test store) can be swapped in without changing it.
- ProgramFileException extends BOOSEException, so the form's existing catch for
  BOOSEException would also handle it.
- Line endings are turned into Windows line breaks when a file is loaded, because a
  WinForms text box shows a file with Unix line breaks as one long line.

#### Code given
| File | What it does | Commit |
|---|---|---|
| `BOOSE\Storage\IProgramStore.cs` | My own interface for saving and loading programs | `d0bc554` |
| `BOOSE\Storage\FileProgramStore.cs` | Saves and loads .boose files | `d0bc554`, `ae498ac` |
| `BOOSE\Exceptions\ProgramFileException.cs` | New exception in the BOOSE hierarchy | `d0bc554` |
| `BOOSETests\FileProgramStoreTests.cs` | Unit tests using temporary folders | `250d92e` |
| `BOOSEApp\Form1.cs`, `Form1.Designer.cs` | Load, Save and Save PNG buttons, shortcuts, title, warning | `0af35af` |

#### Assumptions and odd points
1. Files are saved as UTF-8 without a byte order mark, and loaded as UTF-8 (the tutor's
   example files, which start with a byte order mark, load correctly too).
2. The Save button always asks for a file name (like "Save As"); Ctrl+S saves straight to
   the current file once it has one.
3. Files over 1 MB are refused, because no real BOOSE program is that big.

### Critique
**What worked:** In the app I loaded bar_chart.boose from the examples folder: the title
changed to show the file name and the program ran, drawing the coloured bars and scores.
Saving, saving the drawing as a PNG and the unsaved-changes warning all worked. The nine
new unit tests check that a program (including the £ sign) saves and loads back exactly,
and that every kind of file problem becomes a ProgramFileException. 178 unit tests pass.

**Problems and flaws I found:**
1. **The first commit didn't build.** FileProgramStore.cs in d0bc554 had an extra closing
   brace at the end (Visual Studio added one when the code was pasted), and the next
   commit (250d92e) was pushed on top of it. The build error was shown but I committed
   without reading it. ae498ac fixed it. I now run the tests on their own and read the
   summary before typing any commit command.
2. **The "Save image..." button label was cut off** to "Save", because the text didn't fit
   the button. I found it by running the app and renamed it "Save PNG...".
3. **The form itself has no unit tests.** The file logic is tested through
   FileProgramStore, but the buttons, shortcuts and warning were only checked by hand.
4. **A file that isn't a BOOSE program still loads.** Any text file can be loaded; the
   mistakes only show up as syntax errors when it runs.
5. **There's no list of recent files**, and the image is always saved at the canvas size.

### Commit
- Add IProgramStore, FileProgramStore and ProgramFileException for loading and saving programs
- Add unit tests for saving and loading BOOSE programs with FileProgramStore
- Fix FileProgramStore.cs: remove an extra closing brace that stopped the library building
- Add Load, Save and Save PNG buttons with F5, Ctrl+O and Ctrl+S shortcuts and an unsaved-changes warning