using System;
using System.ComponentModel;
using System.Reflection;

namespace TwitchChatOffset;

public static class Parser
{
    public static object ParseElement(string input, Type type, TypeConverter converter)
    {
        object? element = TryParseElement_(input, converter);
        if (element != null)
            return element;
        PrintError($"Cannot parse \"{input}\" into element of type {type.FullName}", IndentNext, true);
        throw new ParserException();
    }

    public static Array ParseArray(string input, string delimiter, Type elementType, TypeConverter elementConverter, string defaultElement)
    {
        Array? array = TryParseArray_(input, delimiter, elementType, elementConverter, defaultElement);
        if (array != null)
            return array;
        PrintError($"Cannot parse \"{input}\" into array of element-type {elementType.FullName}", IndentNext, true);
        throw new ParserException();
    }

    public static object Parse(string input, string delimiter, Type type, Type elementType, TypeConverter elementConverter, object defaultElement)
    {
        object? obj = TryParse_(input, delimiter, type, elementType, elementConverter, defaultElement);
        if (obj != null)
            return obj;
        string typeDescription = !type.IsArray ? "element of type" : "array of element-type";
        PrintError($"Cannot parse \"{input}\" into {typeDescription} {elementType.FullName}", IndentNext, true);
        throw new ParserException();
    }

    public static Array ParseAltArray(string input, string delimiter, ConstructorInfo wrapConstructor, Type type, Type wrapType, Type elementType,
        TypeConverter elementConverter, string defaultElement, long defaultNum)
    {
        Array? array = TryParseAltArray_(input, delimiter, wrapConstructor, type, wrapType, elementType, elementConverter, defaultElement, defaultNum);
        if (array != null)
            return array;
        PrintError($"Cannot parse \"{input}\" into array of num-wrap-type {wrapType.FullName}", IndentNext, true);
        throw new ParserException();
    }

    public static object? TryParseElement(string input, Type type, TypeConverter converter)
    {
        object? element = TryParseElement_(input, converter);
        if (element != null)
            return element;
        PrintWarning($"Cannot parse \"{input}\" into element of type {type.FullName}", IndentNext);
        return null;
    }

    public static Array? TryParseArray(string input, string delimiter, Type elementType, TypeConverter elementConverter, string defaultElement)
    {
        Array? array = TryParseArray_(input, delimiter, elementType, elementConverter, defaultElement);
        if (array != null)
            return array;
        PrintWarning($"Cannot parse \"{input}\" into array of element-type {elementType.FullName}", IndentNext);
        return null;
    }

    public static object? TryParse(string input, string delimiter, Type type, Type elementType, TypeConverter elementConverter, object defaultElement)
    {
        object? obj = TryParse_(input, delimiter, type, elementType, elementConverter, defaultElement);
        if (obj != null)
            return obj;
        string typeDescription = !type.IsArray ? "element of type" : "array of element-type";
        PrintWarning($"Cannot parse \"{input}\" into {typeDescription} {elementType.FullName}", IndentNext);
        return null;
    }

    public static Array? TryParseAltArray(string input, string delimiter, ConstructorInfo wrapConstructor, Type type, Type wrapType, Type elementType,
        TypeConverter elementConverter, string defaultElement, long defaultNum)
    {
        Array? array = TryParseAltArray_(input, delimiter, wrapConstructor, type, wrapType, elementType, elementConverter, defaultElement, defaultNum);
        if (array != null)
            return array;
        PrintWarning($"Cannot parse \"{input}\" into array of num-wrap-type {wrapType.FullName}", IndentNext);
        return null;
    }

    private static object? TryParseElement_(string input, TypeConverter converter)
    {
        // we do not bother with the converter.IsValid(input) call, for two reasons:
        // 1. this method is case sensitive, meaning it does not accept an enum if the case doesn't match exactly
        // 2. this method just does a try catch anyway, also catching all types of exception
        try
        {
            return converter.ConvertFromString(input);
        }
        catch
        {
            return null;
        }
    }

    private static Array? TryParseArray_(string input, string delimiter, Type elementType, TypeConverter elementConverter, string defaultElement)
    {
        string[] unparsedArray = input.Split(delimiter);
        Array array = Array.CreateInstance(elementType, unparsedArray.Length);
        for (int i = 0; i < unparsedArray.Length; i++)
        {
            object? element;
            if (unparsedArray[i] == string.Empty)
                unparsedArray[i] = defaultElement;
            element = TryParseElement(unparsedArray[i], elementType, elementConverter);
            if (element == null)
                return null;
            array.SetValue(element, i);
        }
        return array;
    }

    // must be element or array
    private static object? TryParse_(string input, string delimiter, Type type, Type elementType, TypeConverter elementConverter, object defaultElement)
        => !type.IsArray ?
        TryParseElement_(input, elementConverter) :
        TryParseArray_(input, delimiter, elementType, elementConverter, (string)defaultElement);

    private static readonly TypeConverter _numConverter = TypeDescriptor.GetConverter(typeof(long));
    private static Array? TryParseAltArray_(string input, string delimiter, ConstructorInfo wrapConstructor, Type type, Type wrapType, Type elementType,
        TypeConverter elementConverter, string defaultElement, long defaultNum)
    {
        string[] unparsedArray = input.Split(delimiter);
        Array array = Array.CreateInstance(wrapType, (unparsedArray.Length + 1) / 2);
        for (int i = 0; i < array.Length; i++)
        {
            object? value, num;
            if (unparsedArray[2 * i] == string.Empty)
                unparsedArray[2 * i] = defaultElement;
            value = TryParseElement(unparsedArray[2 * i], elementType, elementConverter);
            if (value == null)
                return null;
            if (unparsedArray.Length < 2 * i + 2 || unparsedArray[2 * i + 1] == string.Empty)
                num = defaultNum;
            else
                num = TryParseElement(unparsedArray[2 * i + 1], typeof(long), _numConverter);
            if (num == null)
                return null;
            object numWrap = wrapConstructor.Invoke([value, num]);
            array.SetValue(numWrap, i);
        }
        return array;
    }
}