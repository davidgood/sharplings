namespace Runner;

internal enum CheckStatus {
  Passed, MissingFile, CompilationFailed, RuntimeError, LimitExceeded, OutputMismatch
}

internal sealed record SourceExcerpt(int Line, int Column, int Length, string Text, string? Before, string? After);

internal sealed record ExerciseDiagnostic(string Id, string Message, bool IsError, SourceExcerpt? Source);

internal sealed record CheckResult(CheckStatus Status, string Output = "") {
  public bool Passed => Status == CheckStatus.Passed;
  public ExerciseDiagnostic[] Diagnostics { get; init; } = [];
  public string StandardError { get; init; } = "";
  public int? ExitCode { get; init; }
  public string? Expected { get; init; }
}
