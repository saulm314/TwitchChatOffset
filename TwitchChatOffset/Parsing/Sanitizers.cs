using System;
using System.IO;

namespace TwitchChatOffset.Parsing;

public class Sanitizers(int elementCount, RawSanitizers rawSanitizers)
{
    public static Wrap<string>? SanitizeFilePath(string path)
    {
        if (path == string.Empty)
            return new(string.Empty);
        return new(Path.GetRelativePath(".", path));
    }

    public static Wrap? Validate<T>(T value, Predicate<T> predicate, string error)
    {
        if (!predicate(value))
        {
            PrintError(error, IndentNext);
            return null;
        }
        return new(value);
    }

    public static Wrap? Sanitize<T>(T value, Func<T, object?> sanitizer) => new(sanitizer(value));

    public Wrap<string>? SanitizeString(string str)
    {
        if (rawSanitizers.StringSanitizer == null)
            return new(str);
        try
        {
            return rawSanitizers.StringSanitizer(str);
        }
        catch
        {
            return null;
        }
    }

    public Func<string, Wrap<string>?>[] SanitizeElementString
    {
        get
        {
            if (field != null)
                return field;
            static Wrap<string>? BlankSanitize(string str) => new(str);
            Func<string, Wrap<string>?>[] sanitizers = new Func<string, Wrap<string>?>[elementCount];
            Array.Fill(sanitizers, BlankSanitize);
            for (int i = 0; i < rawSanitizers.StringElementSanitizers?.Length; i++)
            {
                Func<string, Wrap<string>?>? sanitizer = rawSanitizers.StringElementSanitizers[i];
                if (sanitizer == null)
                    continue;
                int staticIndex = i;
                Wrap<string>? Sanitize(string str)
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

    public Wrap? SanitizeObject(object? obj)
    {
        if (rawSanitizers.ObjectSanitizer == null)
            return new(obj);
        try
        {
            return rawSanitizers.ObjectSanitizer(obj);
        }
        catch
        {
            return null;
        }
    }

    public Func<object?, Wrap?>[] SanitizeElementObject
    {
        get
        {
            if (field != null)
                return field;
            static Wrap? BlankSanitize(object? obj) => new(obj);
            Func<object?, Wrap?>[] sanitizers = new Func<object?, Wrap?>[elementCount];
            Array.Fill(sanitizers, BlankSanitize);
            for (int i = 0; i < rawSanitizers.ObjectElementSanitizers?.Length; i++)
            {
                Func<object?, Wrap?>? sanitizer = rawSanitizers.ObjectElementSanitizers[i];
                if (sanitizer == null)
                    continue;
                int staticIndex = i;
                Wrap? Sanitize(object? obj)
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