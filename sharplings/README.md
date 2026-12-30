# sharplings · CS 111

Open this folder in your C# editor or IDE. In a terminal in the same folder, run:

```sh
sharplings
```

Start with `00_intro/intro1.cs`. Read its output and press **n** to continue. Open the file shown below the progress bar. Read the TODO, edit that file and save. The terminal checks it automatically. When it passes, review the output and press **n**.

Your IDE may show errors across the course. This is expected. The CLI compiles just the current file. Keep the supplied checks intact. A failed check shows the code it tested, the expected value and the actual value. The checks come from `Check.cs`, which you don't need to change.

| Key | Action |
| --- | --- |
| n | Continue after passing |
| h | Show a hint |
| l | List progress |
| r | Reset the current file after confirmation |
| q | Quit |

Run `sharplings` again to resume. Changing a completed file returns you to it on restart. Use `sharplings run` for one attempt or `sharplings check` to verify the whole course in order until the first failure.

The 110 files include quizzes after modules 03, 13 and 17. Module 24 is optional. Read each module's README for its C# concepts and file order. This course adapts [Rustlings](https://github.com/rust-lang/rustlings) exercises to C#.
