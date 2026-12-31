<div align="center">

# Sharplings

**Learn C# by fixing broken programs.**

110 small exercises, a terminal that checks your work every time you save, and a free companion book.

[![CI](https://github.com/davidgood/sharplings/actions/workflows/ci.yml/badge.svg?event=pull_request)](https://github.com/davidgood/sharplings/actions/workflows/ci.yml)
[![Latest release](https://img.shields.io/github/v/release/davidgood/sharplings)](https://github.com/davidgood/sharplings/releases/latest)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)](https://dotnet.microsoft.com/download/dotnet/11.0)
[![License: Apache 2.0](https://img.shields.io/badge/license-Apache--2.0-blue)](LICENSE)

[Get started](#get-started) · [Read the book (PDF)](https://github.com/davidgood/sharplings/releases/latest/download/The-CSharp-Book.pdf) · [What you'll learn](#what-youll-learn) · [Teach with it](#teach-with-it)

<img src="images/demo.gif" alt="An exercise fails to compile, a hint explains why, and the fixed program passes" width="760">

</div>

## How it works

Every exercise is a tiny C# program with something wrong or missing. You fix it in your own editor.

1. **Read the error.** Sharplings shows the compiler's message, the line it means and what to check.
2. **Make a change and save.** The exercise is checked again right away.
3. **Stuck? Press `h`.** Hints point you at the idea without giving away the answer.
4. **Passed? Press `n`** and move on. Your progress is saved, so you can quit at any time.

You don't need any programming experience. The first exercise already works, and the second one is missing a single call.

Later on, compiling isn't enough. The program has to do the right thing, too. This bank account lets you withdraw money you don't have:

```csharp
// Return false and leave the balance alone if there isn't enough money.
public bool Withdraw(decimal amount)
{
    balance -= amount;
    return true;
}
```

Can you fix it? It's part of [`classes4.cs`](sharplings/08_classes/classes4.cs).

## Get started

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) and any text editor. Sharplings is built on Linux and tested on Linux, Windows and macOS.

1. Download the `.nupkg` file from the [latest release](https://github.com/davidgood/sharplings/releases/latest).
2. Open a terminal in the folder you saved it to and install it:

   ```sh
   dotnet tool install --global sharplings --source .
   ```

3. Create your exercises and start:

   ```sh
   sharplings init
   cd sharplings
   sharplings
   ```

Open the new `sharplings` folder in your editor and you're off. If the command isn't found, open a new terminal or add the .NET tools directory to your PATH. The [student guide](sharplings/README.md) lists all the keys and commands.

<details>
<summary>Run it from source instead</summary>

```sh
git clone https://github.com/davidgood/sharplings.git
cd sharplings
dotnet run --project Runner
```

Open the `sharplings/` folder in your editor and start with `00_intro/intro1.cs`. Compiler errors in later files are intentional. The solution builds only the runner by default. The separate student library gives editors a C# project containing the exercises.

</details>

## What you'll learn

| | Topics |
| --- | --- |
| **Fundamentals** | Variables, methods, `if`, basic types, arrays, loops, lists |
| **Your own types** | Values and references, classes, records, structs, enums, pattern matching |
| **Working with data** | Strings, namespaces, dictionaries |
| **Dependable code** | Null safety, exceptions, generics, interfaces, tests |
| **Modern C#** | Delegates and lambdas, LINQ, async |
| **Finishing touches** | Compiler warnings, conversions, spans (optional) |

Three quizzes along the way combine what you've learned.

## The companion book

*The C# Book* explains the ideas behind the exercises, one chapter per module. You'll run a small café: take orders, print receipts and work out why a customer was charged the wrong amount.

- **[Download the PDF](https://github.com/davidgood/sharplings/releases/latest/download/The-CSharp-Book.pdf)**
- **[Download the website version](https://github.com/davidgood/sharplings/releases/latest/download/The-CSharp-Book-html.zip)**, unzip it and open `index.html`

The [foreword](TheCSharpBook/foreword.qmd) explains who it's for and why it uses C#.

The companion book passes axesCheck accessessibility checks. 

<img src="images/axesCheck.png" alt="PDF output is fully accessible." width="500">

## Teach with it

I'm a professor, and I use Sharplings in Intro to OOP I and II to get freshmen comfortable with C# before we design with objects. It works in class and at home, and the runner gives students feedback without waiting for me.

You're welcome to use it in your own course. Share the `.nupkg` with your students or send them to the [latest release](https://github.com/davidgood/sharplings/releases/latest). To adapt the exercises, see [Maintaining the course](#maintaining-the-course). If you teach with it, please [tell me how it goes](https://github.com/davidgood/sharplings/issues).

## Contributing

Found a typo, a confusing hint or an exercise that could be better? [Open an issue](https://github.com/davidgood/sharplings/issues) or send a pull request. If something confused you while learning, that's worth reporting too.

## Thanks

Sharplings is a C# adaptation of [Rustlings](https://github.com/rust-lang/rustlings), and the book is inspired by *The Rust Programming Language*. Some Rust ideas, such as ownership and lifetimes, don't carry over to C#, so the exercises teach C# on its own terms.

## Maintaining the course

### Build the package

From a clean copy, build the .NET tool package:

```sh
dotnet pack Runner -o Runner/bin/packages
dotnet tool install --global sharplings --source ./Runner/bin/packages
```

### Build the book

The book is written with [Quarto](https://quarto.org/docs/get-started/). Read it in your browser with live updates as you edit:

```sh
quarto preview TheCSharpBook
```

Or build the website and the PDF into `TheCSharpBook/_book`:

```sh
quarto render TheCSharpBook
```

The PDF uses Typst, which comes with Quarto, so you don't need LaTeX. Each release builds and attaches both.

### Course rules

- The order, hints and optional expected output are in [course.json](sharplings/course.json). Repack after changing the course. The installed tool uses its bundled catalog.
- Keep each exercise self-contained with its own Main. Use a unique class and namespace so the editor can analyze the entire project. Checks in Main use the helper in [Check.cs](sharplings/Check.cs), which prints the expected and actual values. The runner compiles it with every exercise. Module 22 also treats compiler warnings as errors.
- Every exercise needs a reference solution at the same path under [RunnerTests/Solutions](RunnerTests/Solutions). `dotnet test RunnerTests` checks that each solution passes and that each exercise except `intro1.cs` starts out failing. Practice in a copy made with `init`, because a solved exercise in this checkout fails that test.
- When you add, rename or reorder an exercise, update the **Practice with Sharplings** list in the matching chapter of [the book](TheCSharpBook). Chapters are ordered in [_quarto.yml](TheCSharpBook/_quarto.yml). No test checks that the book and the course agree.
- Use `dotnet run --project Runner -- list` to see the sequence. The quizzes follow modules 03, 13 and 17. Module 24 is optional.
- Progress and reset copies are local to the course under `.sharplings/`. Start the runner before editing the source checkout so reset captures clean files. An installed tool has its own clean templates.
- Use `sharplings check` on a completed course to verify every file. Exercises run as local programs with your account's permissions. The timeout and output limits do not isolate untrusted code. These checks support practice and are editable by students.
