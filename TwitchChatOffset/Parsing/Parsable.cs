using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace TwitchChatOffset.Parsing;

public class Parsable
{
    public Parsable(Type type, string unparsedDefaultValue, RawSanitizers? rawSanitizers = null, params string[] unparsedDefaultElements)
    {
        TypeData = new(type, TypeDescriptor.GetConverter(type));
        if (!type.IsArray)
            ElementTypeDatas = [];
        else if (!type.IsAssignableTo(typeof(ITuple)))
        {
            Type elementType = type.GetElementType()!;
            ElementTypeDatas = [new(elementType, TypeDescriptor.GetConverter(elementType))];
        }
        else
            ElementTypeDatas = [..type.GenericTypeArguments.Select(elementType => new TypeData(elementType, TypeDescriptor.GetConverter(elementType)))];
        UnparsedDefaultValue = unparsedDefaultValue;
        UnparsedDefaultElements = unparsedDefaultElements;
        Sanitizers = new(ElementTypeDatas.Length, rawSanitizers ?? new());
        DefaultValue = (Parser.ParseElement(unparsedDefaultValue, TypeData, unparsedDefaultValue, Sanitizers.SanitizeString, Sanitizers.SanitizeObject)
            ?? throw new InternalException()).Value;
        DefaultElements = new object?[unparsedDefaultElements.Length];
        for (int i = 0; i < DefaultElements.Length; i++)
            DefaultElements[i] = (Parser.ParseElement(unparsedDefaultElements[i], ElementTypeDatas[i], unparsedDefaultElements[i],
                Sanitizers.SanitizeElementString[i], Sanitizers.SanitizeElementObject[i]) ?? throw new InternalException()).Value;
        if (UnparsedDefaultElements.Length != ElementTypeDatas.Length || DefaultElements.Length != ElementTypeDatas.Length)
            throw new InternalException("Internal error: element lengths do not match");
    }

    public readonly TypeData TypeData; // possibly array; after parsing but before sanitization
    public readonly TypeData[] ElementTypeDatas; // not arrays, if more than one then these denote tuple sub-types
    public readonly string UnparsedDefaultValue;
    public readonly string[] UnparsedDefaultElements;
    public readonly object? DefaultValue;
    public readonly object?[] DefaultElements;
    public readonly Sanitizers Sanitizers;
}