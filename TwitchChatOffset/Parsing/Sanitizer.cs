namespace TwitchChatOffset.Parsing;

public readonly record struct Sanitizer<TUnsanitized, T> : ISanitizer
{
    // must use empty constructor over the other constructor with a default value of null
    // else when we call the empty constructor it will default to the built-in empty constructor that gives the Sanitizer<TUnsanitized, T>.default()
    public Sanitizer() : this(null) { }

    public Sanitizer(Sanitize<TUnsanitized, T>? sanitizer)
    {
        if (sanitizer != null)
            _execute = sanitizer;
        else if (!_required)
            _execute = BlankSanitizer;
        else
            throw new InternalException($"Internal error: need explicit sanitizer to convert from type {typeof(TUnsanitized)} to type {typeof(T)}");
    }

    private readonly Sanitize<TUnsanitized, T> _execute;
    public readonly Wrap<T>? Sanitize(TUnsanitized obj)
    {
        try
        {
            return _execute(obj);
        }
        catch
        {
            return null;
        }
    }

    readonly IBox? ISanitizer.Sanitize(object? obj) => Sanitize((TUnsanitized)obj!);

    static Sanitizer()
    {
        _required = !typeof(TUnsanitized).IsAssignableTo(typeof(T));
    }

    private static readonly bool _required;

    private static Wrap<T>? BlankSanitizer(TUnsanitized obj) => new((T)(object?)obj!);
}