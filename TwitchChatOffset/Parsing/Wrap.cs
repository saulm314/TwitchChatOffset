namespace TwitchChatOffset.Parsing;

public readonly record struct Wrap(object? Value);
public readonly record struct Wrap<T>(T Value);