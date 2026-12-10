using TwitchChatOffset.Options;
using TwitchChatOffset.Parsing;
using System;
using System.CommandLine;
using System.Text;

namespace TwitchChatOffset.CommandLine;

public class CliOptionContainer<T>(string[] aliases, string description, string unparsedDefaultValue, SanitizerFactory<T, T>? sanitizerFactory = null,
    string? helpName = null, string? defaultDelimiter = null, params string[] unparsedDefaultElements)
    : CliOptionContainer<T, T>(aliases, description, unparsedDefaultValue, sanitizerFactory, helpName, defaultDelimiter, unparsedDefaultElements);

public class CliOptionContainer<TUnsanitized, T> : OptionContainer<TUnsanitized, T>, ICliOptionContainer
{
    public CliOptionContainer(string[] aliases, string description, string unparsedDefaultValue, SanitizerFactory<TUnsanitized, T>? sanitizerFactory = null,
        string? helpName = null, string? defaultDelimiter = null, params string[] unparsedDefaultElements)
        : base(aliases, unparsedDefaultValue, sanitizerFactory, defaultDelimiter, unparsedDefaultElements)
    {
        if (typeof(TUnsanitized) == typeof(bool))
            Option = new Option<bool>(aliases[0], aliases) { DefaultValueFactory = _ => bool.Parse(unparsedDefaultValue) };
        else
            Option = new Option<string>(aliases[0], aliases) { DefaultValueFactory = _ => unparsedDefaultValue };
        Option.Description = description;
        if (helpName == null)
        {
            string arrayAppendix = typeof(TUnsanitized).IsArray ? ".." : string.Empty;

            Type? enumHelpNameType = null;
            if (typeof(TUnsanitized).IsAssignableTo(typeof(Enum)))
                enumHelpNameType = typeof(TUnsanitized);
            else if (UnsanitizedElementUnsanitizedTypeDatas.Length > 0 && UnsanitizedElementUnsanitizedTypeDatas[0].Type.IsAssignableTo(typeof(Enum)))
                enumHelpNameType = UnsanitizedElementUnsanitizedTypeDatas[0].Type;
            if (enumHelpNameType != null)
            {
                Option.HelpName = GetEnumHelpName(enumHelpNameType) + arrayAppendix;
                goto HelpDone;
            }

            bool boolArrayHelpName =
                typeof(TUnsanitized) == typeof(bool[]) ||
                (UnsanitizedElementUnsanitizedTypeDatas.Length > 0 && UnsanitizedElementUnsanitizedTypeDatas[0].Type == typeof(bool));
            if (boolArrayHelpName)
            {
                Option.HelpName = "false|true" + arrayAppendix;
                goto HelpDone;
            }

            Option.HelpName = Slug + arrayAppendix;
        HelpDone:;
        }
        else
            Option.HelpName = helpName;
    }

    public Option Option { get; }

    public string GetRawValue(ParseResult parseResult)
    {
        if (typeof(TUnsanitized) == typeof(bool))
            return parseResult.GetValue((Option<bool>)Option).ToString();
        return parseResult.GetValue((Option<string>)Option)!;
    }

    public static string GetEnumHelpName(Type enumType)
    {
        StringBuilder builder = new();
        string[] enumNames = Enum.GetNames(enumType);
        for (int i = 0; i < enumNames.Length; i++)
        {
            string enumName = enumNames[i];
            for (int j = 0; j < enumName.Length; j++)
            {
                char c = enumName[j];
                if (char.IsUpper(c))
                {
                    if (j > 0)
                        builder.Append('-');
                    builder.Append(char.ToLower(c));
                    continue;
                }
                builder.Append(c);
            }
            if (i < enumNames.Length - 1)
                builder.Append('|');
        }
        return builder.ToString();
    }
}