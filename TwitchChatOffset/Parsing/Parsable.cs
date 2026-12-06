using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace TwitchChatOffset.Parsing;

public class Parsable<T>(string unparsedDefaultValue, SanitizerFactory<T, T>? sanitizerFactory = null, params string[] unparsedDefaultElements)
    : Parsable<T, T>(unparsedDefaultValue, sanitizerFactory, unparsedDefaultElements);

public class Parsable<TUnsanitized, T> : IParsable
{
    public Parsable(string unparsedDefaultValue, SanitizerFactory<TUnsanitized, T>? sanitizerFactory = null, params string[] unparsedDefaultElements)
    {
        UnsanitizedTypeData = new(typeof(TUnsanitized), TypeDescriptor.GetConverter(typeof(TUnsanitized)));
        if (!typeof(TUnsanitized).IsArray)
            UnsanitizedElementTypeDatas = [];
        else if (!typeof(TUnsanitized).IsAssignableTo(typeof(ITuple)))
        {
            Type unsanitizedElementType = typeof(TUnsanitized).GetElementType()!;
            UnsanitizedElementTypeDatas = [new(unsanitizedElementType, TypeDescriptor.GetConverter(unsanitizedElementType))];
        }
        else
            UnsanitizedElementTypeDatas = [..typeof(TUnsanitized).GenericTypeArguments.Select(type => new TypeData(type, TypeDescriptor.GetConverter(type)))];
        if (UnsanitizedElementTypeDatas.Length != unparsedDefaultElements.Length)
            throw new InternalException("Internal error: element lengths do not match");
        Type = typeof(T);
        UnparsedDefaultValue = unparsedDefaultValue;
        UnparsedDefaultElements = unparsedDefaultElements;
        SanitizerContainer = new(sanitizerFactory ?? new(), UnsanitizedElementTypeDatas);
        DefaultValue = (T)(Parser.ParseElement(unparsedDefaultValue, UnsanitizedTypeData, unparsedDefaultValue, SanitizerContainer.PreSanitizer,
            SanitizerContainer.PostSanitizer) ?? throw new InternalException()).Value!;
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
    public T DefaultValue { get; }
    public object?[] DefaultElements { get; }
    public SanitizerContainer<TUnsanitized, T> SanitizerContainer { get; }

    object? IParsable.DefaultValue => DefaultValue;
    ISanitizerContainer IParsable.SanitizerContainer => SanitizerContainer;
}