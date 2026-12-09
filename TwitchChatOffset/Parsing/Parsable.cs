using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace TwitchChatOffset.Parsing;

public class Parsable<T>(string unparsedDefaultValue, SanitizerFactory<T, T>? sanitizerFactory = null, string? defaultDelimiter = null,
    params string[] unparsedDefaultElements)
    : Parsable<T, T>(unparsedDefaultValue, sanitizerFactory, defaultDelimiter, unparsedDefaultElements);

public class Parsable<TUnsanitized, T> : IParsable
{
    public Parsable(string unparsedDefaultValue, SanitizerFactory<TUnsanitized, T>? sanitizerFactory = null, string? defaultDelimiter = null,
        params string[] unparsedDefaultElements)
    {
        UnsanitizedTypeData = new(typeof(TUnsanitized), TypeDescriptor.GetConverter(typeof(TUnsanitized)));
        Type? unsanitizedElementType = typeof(TUnsanitized).GetElementType();
        if (unsanitizedElementType == null)
            UnsanitizedElementTypeDatas = [];
        else if (!unsanitizedElementType.IsAssignableTo(typeof(ITuple)))
            UnsanitizedElementTypeDatas = [new(unsanitizedElementType, TypeDescriptor.GetConverter(unsanitizedElementType))];
        else
            UnsanitizedElementTypeDatas = [..unsanitizedElementType.GenericTypeArguments.Select(type => new TypeData(type, TypeDescriptor.GetConverter(type)))];
        if (UnsanitizedElementTypeDatas.Length != unparsedDefaultElements.Length)
            throw new InternalException("Internal error: element lengths do not match");
        Type = typeof(T);
        UnparsedDefaultValue = unparsedDefaultValue;
        UnparsedDefaultElements = unparsedDefaultElements;
        DefaultDelimiter = defaultDelimiter ?? ",";
        SanitizerContainer = new(sanitizerFactory ?? new(), UnsanitizedElementTypeDatas);
        DefaultValue = (T)(Parser.Parse(unparsedDefaultValue, this, DefaultDelimiter) ?? throw new InternalException()).Value!;
        DefaultElements = new object?[unparsedDefaultElements.Length];
        for (int i = 0; i < DefaultElements.Length; i++)
            DefaultElements[i] = (Parser.ParseElement(unparsedDefaultElements[i], UnsanitizedElementTypeDatas[i], unparsedDefaultElements[i],
                SanitizerContainer.PreElementSanitizers[i], SanitizerContainer.PostElementSanitizers[i]) ?? throw new InternalException()).Value;
    }

    public TypeData UnsanitizedTypeData { get; }
    public TypeData[] UnsanitizedElementTypeDatas { get; }
    public Type Type { get; }
    public string UnparsedDefaultValue { get; }
    public string[] UnparsedDefaultElements { get; }
    public string DefaultDelimiter { get; }
    public T DefaultValue { get; }
    public object?[] DefaultElements { get; }
    public SanitizerContainer<TUnsanitized, T> SanitizerContainer { get; }

    object? IParsable.DefaultValue => DefaultValue;
    ISanitizerContainer IParsable.SanitizerContainer => SanitizerContainer;
}