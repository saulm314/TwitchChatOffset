// MIT License: https://gist.github.com/saulm314/91f0d83ce1a931b5086169e17b6e4eb0

namespace TwitchChatOffset.Json;

public readonly record struct Wrap<T>(T Value) where T : notnull
{
    public static implicit operator Wrap<T>(T value) => new(value);
    public static implicit operator Wrap<T>?(T? value) => value is null ? null : new(value);
}