[![CI](https://github.com/davidgood/sharplings/actions/workflows/ci.yml/badge.svg?event=pull_request)](https://github.com/davidgood/sharplings/actions/workflows/ci.yml)&nbsp;&nbsp;&nbsp;![GitHub License](https://img.shields.io/github/license/davidgood/sharplings)&nbsp;&nbsp;&nbsp;![GitHub Closed Pull Requests](https://img.shields.io/github/issues-pr-closed/davidgood/sharplings)&nbsp;&nbsp;&nbsp;![GitHub Issues](https://img.shields.io/github/issues/davidgood/sharplings)&nbsp;&nbsp;&nbsp;![GitHub Release](https://img.shields.io/github/v/release/davidgood/sharplings)




# sharplings

sharplings is a C# adaptation of [Rustlings](https://github.com/rust-lang/rustlings). Students edit ordinary C# programs in an IDE or text editor. The terminal watches the current file, checks it on save and waits for **n** before moving on.

Some rustlings concepts, such as ownership and lifetimes, don't translate as well to C#, so I had to make adjustments to the exercises to accomodate language differences. 

Sharplings is built on .Net 11 on Linux.  It should work on macOS and Windows as well.

## [Screenshots](Screenshots.md)

## Try it from this repository

Install the .NET 11 SDK. From the solution directory run:

```sh
dotnet run --project Runner
```

Open the `sharplings/` folder in your editor. Start with `00_intro/intro1.cs`. Compiler errors in later files are intentional. The solution builds the runner by default. The separate student library gives editors a C# project containing the exercises.

## Install the command

From a clean instructor copy, build the local .NET tool package:

```sh
dotnet pack Runner -o Runner/bin/packages
dotnet tool install --global sharplings --source ./Runner/bin/packages --version 0.2.0
```

For class distribution, share the resulting `.nupkg`. Students can use the same install command with the directory containing that file as the source. The .NET tools directory must be on PATH.

From a working directory that does not already contain a folder named `sharplings`, run:

```sh
sharplings init
cd sharplings
sharplings
```

Open the generated folder in your editor. It contains the C# project and 110 exercises, including three quizzes. See the [student guide](sharplings/README.md) for commands.

## The companion book

[The C# Book](TheCSharpBook/index.qmd) explains the ideas behind the exercises, in the spirit of *The Rust Programming Language*. Its chapters follow the course modules in order. Each one builds small programs, shows their output and ends with a list of the exercises to try next. An appendix collects the runner keys, operators and common compiler errors. The [foreword](TheCSharpBook/foreword.qmd) explains who it's for and why it uses C#.

The book is written with [Quarto](https://quarto.org/docs/get-started/). Install Quarto, then read the book in your browser with live updates as you edit:

```sh
quarto preview TheCSharpBook
```

To build the website and the PDF:

```sh
quarto render TheCSharpBook
```

Open `TheCSharpBook/_book/index.html` for the website or `TheCSharpBook/_book/The-CSharp-Book.pdf` for the PDF. The PDF uses Typst, which comes with Quarto, so you don't need LaTeX.

## Maintaining the course

- The order, hints and optional expected output are in [course.json](sharplings/course.json). Repack after changing the course. The installed tool uses its bundled catalog.
- Keep each exercise self-contained with its own Main. Use a unique class and namespace so the editor can analyze the entire project. Checks in Main use the helper in [Check.cs](sharplings/Check.cs), which prints the expected and actual values. The runner compiles it with every exercise. Module 22 also treats compiler warnings as errors.
- Every exercise needs a reference solution at the same path under [RunnerTests/Solutions](RunnerTests/Solutions). `dotnet test RunnerTests` checks that each solution passes and that each exercise except `intro1.cs` starts out failing. Practice in a copy made with `init`, because a solved exercise in this checkout fails that test.
- When you add, rename or reorder an exercise, update the **Practice with Sharplings** list in the matching chapter of [the book](TheCSharpBook). Chapters are ordered in [_quarto.yml](TheCSharpBook/_quarto.yml). No test checks that the book and the course agree.
- Use `dotnet run --project Runner -- list` to see the sequence. The quizzes follow modules 03, 13 and 17. Module 24 is optional.
- Progress and reset copies are local to the course under `.sharplings/`. Start the runner before editing the source checkout so reset captures clean files. An installed tool has its own clean templates.
- Use `sharplings check` on a completed course to verify every file. Exercises run as local programs with your account's permissions. The timeout and output limits do not isolate untrusted code. These checks support practice and are editable by students.
