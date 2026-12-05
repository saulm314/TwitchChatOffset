using System;
using System.Drawing;
using System.Linq;
using System.Reflection;

namespace TwitchChatOffset.Parsing;

public static class Parser
{
    public static Wrap? Parse(string input, Parsable parsable, string delimiter)
    {
        if (parsable.ElementTypeDatas.Length == 0)
            return ParseElement(input, parsable.TypeData, parsable.UnparsedDefaultValue, parsable.Sanitizers.SanitizeString, parsable.Sanitizers.SanitizeObject);
        if (parsable.ElementTypeDatas.Length == 1)
            return ParseArray(input, parsable, delimiter);
        if (parsable.ElementTypeDatas.Length > 8)
            throw new InternalException("Internal error: tuple of size greater than 8 cannot be parsed");
        return ParseTupleArray(input, parsable, delimiter);
    }

    internal static Wrap? ParseElement(string input, TypeData typeData, string defaultValue, Func<string, Wrap<string>?> stringSanitizer,
        Func<object?, Wrap?> objectSanitizer)
    {
        if (input == string.Empty)
            input = defaultValue;
        Wrap<string>? sanitizedInput = stringSanitizer(input);
        if (sanitizedInput == null)
            goto Error;
        input = sanitizedInput.Value.Value;
        Wrap? output;
        if (typeData.Type.IsAssignableTo(typeof(Enum)))
            input = input.Replace("-", string.Empty);
        else if (typeData.Type == typeof(Color))
        {
            try
            {
                output = objectSanitizer(ColorTranslator.FromHtml(input));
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
            output = objectSanitizer(typeData.Converter.ConvertFromString(input));
            if (output != null)
                return output;
            goto Error;
        }
        catch
        {
            goto Error;
        }
    Error:
        PrintError($"Cannot parse \"{input}\" into element of type {typeData.Type.FullName}", IndentNext);
        return null;
    }

    private static Wrap? ParseArray(string input, Parsable parsable, string delimiter)
    {
        if (input == string.Empty)
            input = parsable.UnparsedDefaultValue;
        Wrap<string>? sanitizedInput = parsable.Sanitizers.SanitizeString(input);
        if (sanitizedInput == null)
            goto Error;
        input = sanitizedInput.Value.Value;
        Wrap? output;
        string[] unparsedArray = input.Split(delimiter);
        Array array = Array.CreateInstance(parsable.ElementTypeDatas[0].Type, unparsedArray.Length);
        for (int i = 0; i < unparsedArray.Length; i++)
        {
            Wrap? element = ParseElement(unparsedArray[i], parsable.ElementTypeDatas[0], parsable.UnparsedDefaultElements[0],
                parsable.Sanitizers.SanitizeElementString[0], parsable.Sanitizers.SanitizeElementObject[0]);
            if (element == null)
                goto Error;
            array.SetValue(element.Value.Value, i);
        }
        output = parsable.Sanitizers.SanitizeObject(array);
        if (output != null)
            return output;
        goto Error;
    Error:
        PrintError($"Cannot parse \"{input}\" into array of type {parsable.TypeData.Type.FullName}", IndentNext);
        return null;
    }

    private static Wrap? ParseTupleArray(string input, Parsable parsable, string delimiter)
    {
        if (input == string.Empty)
            input = parsable.UnparsedDefaultValue;
        Wrap<string>? sanitizedInput = parsable.Sanitizers.SanitizeString(input);
        if (sanitizedInput == null)
            goto Error;
        input = sanitizedInput.Value.Value;
        Wrap? output;
        string[] unparsedArray = input.Split(delimiter);
        int tupleLength = parsable.ElementTypeDatas.Length;
        Type[] elementTypes = [..parsable.ElementTypeDatas.Select(typeData => typeData.Type)];
        MethodInfo valueTupleCreateMethodDefinition =
            typeof(ValueTuple)
            .GetMethods()
            .Where(method => method.Name == "Create")
            .First(method => method.ReturnType.GetTypeInfo().GenericTypeParameters.Length == tupleLength);
        MethodInfo valueTupleCreateMethod = valueTupleCreateMethodDefinition.MakeGenericMethod(elementTypes);
        Type tupleType = valueTupleCreateMethod.ReturnType;
        Array array = Array.CreateInstance(tupleType, (unparsedArray.Length - 1) / tupleLength + 1);
        for (int i = 0; i < array.Length; i++)
        {
            object?[] tupleElements = new object?[tupleLength];
            for (int j = 0; j < tupleLength; j++)
            {
                int unparsedIndex = tupleLength * i + j;
                if (unparsedIndex >= unparsedArray.Length)
                {
                    tupleElements[j] = parsable.UnparsedDefaultElements[j];
                    continue;
                }
                Wrap? element = ParseElement(unparsedArray[unparsedIndex], parsable.ElementTypeDatas[j], parsable.UnparsedDefaultElements[j],
                    parsable.Sanitizers.SanitizeElementString[j], parsable.Sanitizers.SanitizeElementObject[j]);
                if (element == null)
                    goto Error;
                tupleElements[j] = element.Value.Value;
            }
            object tuple = valueTupleCreateMethod.Invoke(null, tupleElements)!;
            array.SetValue(tuple, i);
        }
        output = parsable.Sanitizers.SanitizeObject(array);
        if (output != null)
            return output;
        goto Error;
    Error:
        PrintError($"Cannot parse \"{input}\" into tuple-array of type {parsable.TypeData.Type.FullName}", IndentNext);
        return null;
    }
}