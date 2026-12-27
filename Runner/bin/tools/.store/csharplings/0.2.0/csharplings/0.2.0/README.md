# CSharplings · CS 111

CSharplings is a C# adaptation of [Rustlings](https://github.com/rust-lang/rustlings). Students edit ordinary C# programs in an IDE or text editor. The terminal watches the current file, checks it on save and waits for **n** before moving on.

## Try it from this repository

Install the .NET 11 SDK. From the solution directory run:

```sh
dotnet run --project Runner
```

Open the `csharplings/` folder in your editor. Start with `00_intro/intro1.cs`. Compiler errors in later files are intentional. The solution builds the runner by default. The separate student library gives editors a C# project containing the exercises.

## Install the command

From a clean instructor copy, build the local .NET tool package:

```sh
dotnet pack Runner -o Runner/bin/packages
dotnet tool install --global CSharplings --source ./Runner/bin/packages --version 0.2.0
```

For class distribution, share the resulting `.nupkg`. Students can use the same install command with the directory containing that file as the source. The .NET tools directory must be on PATH.

From a working directory that does not already contain a folder named `csharplings`, run:

```sh
csharplings init
cd csharplings
csharplings
```

Open the generated folder in your editor. It contains the C# project and 94 exercises, including three quizzes. It omits the instructor's Rust reference files and previous prototypes. See the [student guide](csharplings/README.md) for commands.

## Maintaining the course

- The order, hints and optional expected output are in [course.json](csharplings/course.json). Repack after changing the course. The installed tool uses its bundled catalog.
- Keep each exercise self-contained with its own Main. Use a unique class and namespace so the editor can analyze the entire project. Checks in Main throw when behavior is wrong. The diagnostics module also treats compiler warnings as errors.
- Use `dotnet run --project Runner -- list` to see the sequence. The quizzes follow modules 03, 11 and 15. C# alternatives for ownership, lifetimes, macros and other language differences are explained in the module READMEs.
- Progress and reset copies are local to the course under `.csharplings/`. Start the runner before editing the source checkout so reset captures clean files. An installed tool has its own clean templates.
- Use `csharplings check` on a completed course to verify every file. Exercises run as local programs with your account's permissions. The timeout and output limits do not isolate untrusted code. These checks support practice and are editable by students.
