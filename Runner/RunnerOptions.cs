namespace Runner;

internal struct RunnerOptions(
  string[]     args,
  int          currentIndex,
  Exercise[]   exercises,
  string       rootPath,
  List<string> completed,
  string       stateDir,
  string       progress) {
  public string[]     Args         { get; init; } = args;
  public int          CurrentIndex { get; set; }  = currentIndex;
  public Exercise[]   Exercises    { get; init; } = exercises;
  public string       RootPath     { get; init; } = rootPath;
  public List<string> Completed    { get; init; } = completed;
  public string       StateDir     { get; init; } = stateDir;
  public string       Progress     { get; init; } = progress;
}