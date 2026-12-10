using System;
using System.Drawing;
using System.Linq;
using System.Reflection;

namespace TwitchChatOffset.Parsing;

public static class Parser
{
    public static IBox? Parse(string input, IParsable parsable, string delimiter, int minArrayLength = 1)
    {
        if (parsable.UnsanitizedElementTypes.Length == 0)
            return ParseElement(input, parsable.UnsanitizedTypeData, parsable.UnparsedDefaultValue,
                parsable.SanitizerContainer.PreSanitizer, parsable.SanitizerContainer.PostSanitizer);
        if (parsable.UnsanitizedElementTypes.Length == 1)
            return ParseArray(input, parsable, delimiter, minArrayLength);
        if (parsable.UnsanitizedElementTypes.Length > 8)
            throw new InternalException("Internal error: tuple of size greater than 8 cannot be parsed");
        return ParseTupleArray(input, parsable, delimiter, minArrayLength);
    }

    internal static IBox? ParseElement(string input, TypeData typeData, string defaultValue, Sanitizer<string, string> preSanitizer, ISanitizer postSanitizer)
    {
        if (input == string.Empty)
            input = defaultValue;
        Wrap<string>? sanitizedInput = preSanitizer.Sanitize(input);
        if (sanitizedInput == null)
            goto Error;
        input = sanitizedInput.Value.Value;
        IBox? output;
        if (typeData.Type.IsAssignableTo(typeof(Enum)))
        {
            input = input.Replace("-", string.Empty).Trim().ToLower();
            if (input.Length > 0 && !char.IsAsciiLetterLower(input[0])) // this ensures that numbers can't get parsed as enums,
                goto Error;                                             //      which we intentionally do not support
        }
        else if (typeData.Type == typeof(Color))
        {
            try
            {
                output = postSanitizer.Sanitize(ColorTranslator.FromHtml(input));
                if (output != null)
                    return output;
                goto Error;
            }
            catch
            {
                goto Error;
            }
        }
        // we do not bother with the converter.IsValid(input) call, for two reasons:
        // 1. this method is case sensitive, meaning it does not accept an enum if the case doesn't match exactly
        // 2. this method just does a try catch anyway, also catching all types of exception
        try
        {
            output = postSanitizer.Sanitize(typeData.Converter.ConvertFromString(input));
            if (output != null)
                return output;
            goto Error;
        }
        catch
        {
            goto Error;
        }
    Error:
        PrintError($"Cannot parse \"{input}\" into element of type {typeData.Type}", IndentNext);
        return null;
    }

    private static IBox? ParseArray(string input, IParsable parsable, string delimiter, int minArrayLength)
    {
        if (input == string.Empty)
        {
            input = parsable.UnparsedDefaultValue;
            delimiter = parsable.DefaultDelimiter;
        }
        Wrap<string>? sanitizedInput = parsable.SanitizerContainer.PreSanitizer.Sanitize(input);
        if (sanitizedInput == null)
            goto Error;
        input = sanitizedInput.Value.Value;
        IBox? output;
        string[] unparsedArray = input.Split(delimiter);
        Array array = Array.CreateInstance(parsable.UnsanitizedElementTypes[0], int.Min(unparsedArray.Length, minArrayLength));
        for (int i = 0; i < unparsedArray.Length; i++)
        {
            IBox? element = ParseElement(unparsedArray[i], parsable.UnsanitizedElementUnsanitizedTypeDatas[0], parsable.UnparsedDefaultElements[0],
                parsable.SanitizerContainer.PreElementSanitizers[0], parsable.SanitizerContainer.PostElementSanitizers[0]);
            if (element == null)
                goto Error;
            array.SetValue(element.Value, i);
        }
        output = parsable.SanitizerContainer.PostSanitizer.Sanitize(array);
        if (output != null)
            return output;
        goto Error;
    Error:
        PrintError($"Cannot parse \"{input}\" into array of type {parsable.UnsanitizedTypeData.Type}", IndentNext);
        return null;
    }

    private static IBox? ParseTupleArray(string input, IParsable parsable, string delimiter, int minArrayLength)
    {
        if (input == string.Empty)
        {
            input = parsable.UnparsedDefaultValue;
            delimiter = parsable.DefaultDelimiter;
        }
        Wrap<string>? sanitizedInput = parsable.SanitizerContainer.PreSanitizer.Sanitize(input);
        if (sanitizedInput == null)
            goto Error;
        input = sanitizedInput.Value.Value;
        IBox? output;
        string[] unparsedArray = input.Split(delimiter);
        int tupleLength = parsable.UnsanitizedElementTypes.Length;
        MethodInfo valueTupleCreateMethodDefinition =
            typeof(ValueTuple)
            .GetMethods()
            .Where(method => method.Name == "Create")
            .First(method => method.ReturnType.GenericTypeArguments.Length == tupleLength);
        MethodInfo valueTupleCreateMethod = valueTupleCreateMethodDefinition.MakeGenericMethod(parsable.UnsanitizedElementTypes);
        Type tupleType = valueTupleCreateMethod.ReturnType;
        Array array = Array.CreateInstance(tupleType, int.Min((unparsedArray.Length - 1) / tupleLength + 1, minArrayLength));
        for (int i = 0; i < array.Length; i++)
        {
            object?[] tupleElements = new object?[tupleLength];
            for (int j = 0; j < tupleLength; j++)
            {
                string unparsedElement;
                int unparsedIndex = tupleLength * i + j;
                if (unparsedIndex >= unparsedArray.Length)
                    unparsedElement = parsable.UnparsedDefaultElements[j];
                else
                    unparsedElement = unparsedArray[unparsedIndex];
                IBox? element = ParseElement(unparsedElement, parsable.UnsanitizedElementUnsanitizedTypeDatas[j], parsable.UnparsedDefaultElements[j],
                    parsable.SanitizerContainer.PreElementSanitizers[j], parsable.SanitizerContainer.PostElementSanitizers[j]);
                if (element == null)
                    goto Error;
                tupleElements[j] = element.Value;
            }
            object tuple = valueTupleCreateMethod.Invoke(null, tupleElements)!;
            array.SetValue(tuple, i);
        }
        output = parsable.SanitizerContainer.PostSanitizer.Sanitize(array);
        if (output != null)
            return output;
        goto Error;
    Error:
        PrintError($"Cannot parse \"{input}\" into tuple-array of type {parsable.UnsanitizedTypeData.Type}", IndentNext);
        return null;
    }
}