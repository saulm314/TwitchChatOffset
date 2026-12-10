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
            UnsanitizedElementTypes = [];
        else if (!unsanitizedElementType.IsAssignableTo(typeof(ITuple)))
            UnsanitizedElementTypes = [unsanitizedElementType];
        else
            UnsanitizedElementTypes = [..unsanitizedElementType.GenericTypeArguments];
        if (UnsanitizedElementTypes.Length == 1 && unparsedDefaultElements.Length == 0)
            unparsedDefaultElements = [unparsedDefaultValue];
        if (UnsanitizedElementTypes.Length != unparsedDefaultElements.Length)
            throw new InternalException("Internal error: element lengths do not match");
        Type = typeof(T);
        ElementType = Type.GetElementType();
        UnparsedDefaultValue = unparsedDefaultValue;
        UnparsedDefaultElements = unparsedDefaultElements;
        DefaultDelimiter = defaultDelimiter ?? ",";
        SanitizerContainer = new(sanitizerFactory ?? new(), UnsanitizedElementTypes);
        UnsanitizedElementUnsanitizedTypeDatas = new TypeData[UnsanitizedElementTypes.Length];
        for (int i = 0; i < UnsanitizedElementTypes.Length; i++)
        {
            ISanitizer sanitizer = SanitizerContainer.PostElementSanitizers[i];
            Type sanitizerType = sanitizer.GetType();
            Type unsanitizedElementUnsanitizedType = sanitizerType.GenericTypeArguments[0];
            UnsanitizedElementUnsanitizedTypeDatas[i] = new(unsanitizedElementUnsanitizedType, TypeDescriptor.GetConverter(unsanitizedElementUnsanitizedType));
        }
        DefaultValue = (T)(Parser.Parse(UnparsedDefaultValue, this, DefaultDelimiter) ?? throw new InternalException()).Value!;
    }

    public TypeData UnsanitizedTypeData { get; }
    public TypeData[] UnsanitizedElementUnsanitizedTypeDatas { get; }
    public Type[] UnsanitizedElementTypes { get; }
    public Type Type { get; }
    public Type? ElementType { get; }
    public string UnparsedDefaultValue { get; }
    public string[] UnparsedDefaultElements { get; }
    public string DefaultDelimiter { get; }
    public T DefaultValue { get; }
    public SanitizerContainer<TUnsanitized, T> SanitizerContainer { get; }

    object? IParsable.DefaultValue => DefaultValue;
    ISanitizerContainer IParsable.SanitizerContainer => SanitizerContainer;
}