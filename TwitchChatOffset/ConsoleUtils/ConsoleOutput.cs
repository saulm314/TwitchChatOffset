using System;
using System.Collections;
using System.Reflection;

namespace TwitchChatOffset.ConsoleUtils;

public static class ConsoleOutput
{
    public static bool Verbose;

    // global values (pass force=true to override)
    public static bool Quiet { get; set => field = !Verbose && value; }
    public static bool Suppress { get; set => field = !Verbose && value; }

    // global value (pass non-negative indent to override)
    public static byte Indent;

    public static sbyte IndentNext => (sbyte)(Indent + 1);
    public static sbyte IndentPrev => (sbyte)(Indent - 1);

    public static void PrintLine(object? message, sbyte indent = -1, bool force = false)
    {
        if (!force && Quiet)
            return;
        SetIndent(indent, out byte original);
        PrintLine_(message);
        Indent = original;
    }

    public static void PrintVerbose(object? message, sbyte indent = -1)
    {
        if (!Verbose)
            return;
        SetIndent(indent, out byte original);
        PrintLine_(message);
        Indent = original;
    }

    public static void Print(object? message, sbyte indent = -1, bool force = false)
    {
        if (!force && Quiet)
            return;
        SetIndent(indent, out byte original);
        Print_(message);
        Indent = original;
    }

    public static void PrintWarning(object? message, sbyte indent = -1, bool force = false)
    {
        if (!force && Suppress)
            return;
        SetIndent(indent, out byte original);
        PrintWarning_(message);
        Indent = original;
    }

    public static void PrintError(object? message, sbyte indent = -1, bool force = false)
    {
        if (!force && Suppress)
            return;
        SetIndent(indent, out byte original);
        PrintError_(message);
        Indent = original;
    }

    public static void PrintEnumerable(IEnumerable enumerable, string? heading = null, sbyte indent = -1, bool force = false)
    {
        if (!force && Quiet)
            return;
        SetIndent(indent, out byte original);
        PrintEnumerable_(enumerable, heading);
        Indent = original;
    }

    public static void PrintEnumerableVerbose(IEnumerable enumerable, string? heading = null, sbyte indent = -1)
    {
        if (!Verbose)
            return;
        SetIndent(indent, out byte original);
        PrintEnumerable_(enumerable, heading);
        Indent = original;
    }

    public static void PrintEnumerableWarning(IEnumerable enumerable, string? heading = null, sbyte indent = -1, bool force = false)
    {
        if (!force && Suppress)
            return;
        SetIndent(indent, out byte original);
        PrintEnumerableWarning_(enumerable, heading);
        Indent = original;
    }

    public static void PrintEnumerableError(IEnumerable enumerable, string? heading = null, sbyte indent = -1, bool force = false)
    {
        if (!force && Suppress)
            return;
        SetIndent(indent, out byte original);
        PrintEnumerableError_(enumerable, heading);
        Indent = original;
    }

    public static void PrintType(Type type, object? obj, string? heading = null, sbyte indent = -1, bool force = false)
    {
        if (!force && Quiet)
            return;
        SetIndent(indent, out byte original);
        PrintType_(type, obj, heading);
        Indent = original;
    }

    public static void PrintTypeVerbose(Type type, object? obj, string? heading = null, sbyte indent = -1)
    {
        if (!Verbose)
            return;
        SetIndent(indent, out byte original);
        PrintType_(type, obj, heading);
        Indent = original;
    }

    public static void PrintObjectMembers(object obj, string? heading = null, sbyte indent = -1, bool force = false)
    {
        if (!force && Quiet)
            return;
        SetIndent(indent, out byte original);
        PrintObjectMembers_(obj, heading);
        Indent = original;
    }

    public static void PrintObjectMembersVerbose(object obj, string? heading = null, sbyte indent = -1)
    {
        if (!Verbose)
            return;
        SetIndent(indent, out byte original);
        PrintObjectMembers_(obj, heading);
        Indent = original;
    }

    private static void SetIndent(sbyte indent, out byte original)
    {
        original = Indent;
        if (indent >= 0)
            Indent = (byte)indent;
    }

    static ConsoleOutput()
    {
        Span<char> indentChars = stackalloc char[byte.MaxValue + 1];
        indentChars.Fill('\t');
        IndentStr = new(indentChars);
    }

    private static readonly string IndentStr;

    private static void PrintLine_(object? message) => Console.WriteLine(string.Concat(IndentStr.AsSpan(0, Indent), message?.ToString()));
    private static void Print_(object? message) => Console.Write(string.Concat(IndentStr.AsSpan(0, Indent), message?.ToString()));

    private static void PrintWarning_(object? message)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Yellow;
        PrintLine_(message);
        Console.ForegroundColor = originalColor;
    }

    private static void PrintError_(object? message)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        PrintLine_(message);
        Console.ForegroundColor = originalColor;
    }

    private static void PrintEnumerable_(IEnumerable enumerable, string? heading = null)
    {
        if (heading != null)
            PrintLine_(heading);
        ReadOnlySpan<char> indentStr = IndentStr.AsSpan(0, Indent + 1);
        foreach (object? item in enumerable)
            Console.WriteLine(string.Concat(indentStr, item?.ToString()));
    }

    private static void PrintEnumerableWarning_(IEnumerable enumerable, string? heading = null)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Yellow;
        PrintEnumerable_(enumerable, heading);
        Console.ForegroundColor = originalColor;
    }

    private static void PrintEnumerableError_(IEnumerable enumerable, string? heading = null)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        PrintEnumerable_(enumerable, heading);
        Console.ForegroundColor = originalColor;
    }

    private static void PrintType_(Type type, object? obj, string? heading = null)
    {
        if (heading != null)
            PrintLine_(heading);
        BindingFlags bindingFlags = BindingFlags.FlattenHierarchy | BindingFlags.Public | BindingFlags.NonPublic;
        bindingFlags = obj != null ? bindingFlags | BindingFlags.Instance : bindingFlags | BindingFlags.Static;
        foreach (FieldInfo field in type.GetFields(bindingFlags))
        {
            if (field.IsStatic)
                PrintLine_($"\tStatic Field:\t{field.Name} = {field.GetValue(null)}");
            else
                PrintLine_($"\tInstance Field:\t{field.Name} = {field.GetValue(obj)}");
        }
        foreach (PropertyInfo property in type.GetProperties(bindingFlags))
        {
            if (!property.CanRead)
                continue;
            if (property.GetMethod!.IsStatic)
                PrintLine_($"\tStatic Property: \t{property.Name} = {property.GetValue(null)}");
            else
                PrintLine_($"\tInstance Property:\t{property.Name} = {property.GetValue(obj)}");
        }
    }

    private static void PrintObjectMembers_(object obj, string? heading = null) => PrintType_(obj.GetType(), obj, heading);
}