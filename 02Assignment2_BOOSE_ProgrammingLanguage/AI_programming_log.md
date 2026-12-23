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
### Commit