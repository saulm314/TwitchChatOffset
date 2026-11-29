using System.Reflection;

namespace TwitchChatOffset;

public readonly record struct NumWrap<T>(T Value, long Num)
{
    public static implicit operator T(NumWrap<T> freq) => freq.Value;

    public static readonly ConstructorInfo Constructor = typeof(NumWrap<T>).GetConstructor([typeof(T), typeof(long)])!;
}