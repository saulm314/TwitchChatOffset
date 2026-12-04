using System;

namespace TwitchChatOffset.Parsing;

public class Sanitizers(int elementCount, Func<string, string?>? stringSanitizer = null, Func<string, string?>?[]? stringElementSanitizers = null,
    Func<object, object?>? objectSanitizer = null, Func<object, object?>?[]? objectElementSanitizers = null)
{
    public string? SanitizeString(string str)
    {
        if (stringSanitizer == null)
            return str;
        try
        {
            return stringSanitizer(str);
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
            for (int i = 0; i < stringElementSanitizers?.Length; i++)
            {
                Func<string, string?>? sanitizer = stringElementSanitizers[i];
                if (sanitizer == null)
                    continue;
                int staticIndex = i;
                string? Sanitize(string str)
                {
                    try
                    {
                        return stringElementSanitizers![staticIndex]!(str);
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
        if (objectSanitizer == null)
            return obj;
        try
        {
            return objectSanitizer(obj);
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
            for (int i = 0; i < objectElementSanitizers?.Length; i++)
            {
                Func<object, object?>? sanitizer = objectElementSanitizers[i];
                if (sanitizer == null)
                    continue;
                int staticIndex = i;
                object? Sanitize(object obj)
                {
                    try
                    {
                        return objectElementSanitizers![staticIndex]!(obj);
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