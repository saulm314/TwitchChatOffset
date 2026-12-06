namespace TwitchChatOffset.Parsing;

public readonly record struct Wrap(object? Value) : IBox;

public readonly record struct Wrap<T>(T Value) : IBox
{
    object? IBox.Value => Value;
}