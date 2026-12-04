using System;
using System.IO;

namespace TwitchChatOffset.Parsing;

public class Sanitizers(int elementCount, RawSanitizers rawSanitizers)
{
    public static string SanitizeFilePath(string path)
    {
        if (path == string.Empty)
            return string.Empty;
        return Path.GetRelativePath(".", path);
    }

    public static object? ValidateNumNonNegative(object obj)
    {
        long num = (long)obj;
        if (num < 0)
        {
            PrintError($"Number {obj} must not be negative", IndentNext);
            return null;
        }
        return num;
    }

    public string? SanitizeString(string str)
    {
        if (rawSanitizers.StringSanitizer == null)
            return str;
        try
        {
            return rawSanitizers.StringSanitizer(str);
        }
        catch
        {
            return null;
        }
    }

    public Func<string, string?>[] SanitizeElementString
    {
        get
        {
            if (field != null)
                return field;
            static string? BlankSanitize(string str) => str;
            Func<string, string?>[] sanitizers = new Func<string, string?>[elementCount];
            Array.Fill(sanitizers, BlankSanitize);
            for (int i = 0; i < rawSanitizers.StringElementSanitizers?.Length; i++)
            {
                Func<string, string?>? sanitizer = rawSanitizers.StringElementSanitizers[i];
                if (sanitizer == null)
                    continue;
                int staticIndex = i;
                string? Sanitize(string str)
                {
                    try
                    {
                        return rawSanitizers.StringElementSanitizers![staticIndex]!(str);
                    }
                    catch
                    {
                        return null;
                    }
                }
                sanitizers[i] = Sanitize;
            }
            return field = sanitizers;
        }
    }

    public object? SanitizeObject(object obj)
    {
        if (rawSanitizers.ObjectSanitizer == null)
            return obj;
        try
        {
            return rawSanitizers.ObjectSanitizer(obj);
        }
        catch
        {
            return null;
        }
    }

    public Func<object, object?>[] SanitizeElementObject
    {
        get
        {
            if (field != null)
                return field;
            static object? BlankSanitize(object obj) => obj;
            Func<object, object?>[] sanitizers = new Func<object, object?>[elementCount];
            Array.Fill(sanitizers, BlankSanitize);
            for (int i = 0; i < rawSanitizers.ObjectElementSanitizers?.Length; i++)
            {
                Func<object, object?>? sanitizer = rawSanitizers.ObjectElementSanitizers[i];
                if (sanitizer == null)
                    continue;
                int staticIndex = i;
                object? Sanitize(object obj)
                {
                    try
                    {
                        return rawSanitizers.ObjectElementSanitizers![staticIndex]!(obj);
                    }
                    catch
                    {
                        return null;
                    }
                }
                sanitizers[i] = Sanitize;
            }
            return field = sanitizers;
        }
    }
}