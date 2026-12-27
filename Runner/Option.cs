namespace Runner;

public readonly record struct Option<T> {
  private readonly T _value;

  private Option(T value) {
    _value = value;
    IsSome = value is not null;
  }

  public        bool      IsSome { get; }
  public        bool      IsNone => !IsSome;
  public static Option<T> None   => default;

  public static Option<T> Some(T value) {
    return new Option<T>(value);
  }

  public TResult Match<TResult>(Func<T, TResult> some, Func<TResult> none) {
    return IsSome ? some(_value) : none();
  }

  public Option<TResult> Map<TResult>(Func<T, TResult> map) {
    return IsSome ? Option<TResult>.Some(map(_value)) : Option<TResult>.None;
  }
}