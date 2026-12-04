using TwitchChatOffset.Parsing;
using System;
using System.CommandLine;
using System.Text;
using TwitchChatOffset.Options;

namespace TwitchChatOffset.CommandLine;

public class CliOptionContainer : OptionContainer
{
    public CliOptionContainer(string[] aliases, Type type, string description, string unparsedDefaultValue, RawSanitizers? sanitizers = null,
        Type? helpEnumType = null, params string[] unparsedDefaultElements)
        : base(aliases, type, unparsedDefaultValue, sanitizers, unparsedDefaultElements)
    {
        if (type == typeof(bool))
            Option = new Option<bool>(aliases[0], aliases) { DefaultValueFactory = _ => bool.Parse(unparsedDefaultValue) };
        else
            Option = new Option<string>(aliases[0], aliases) { DefaultValueFactory = _ => unparsedDefaultValue };
        Option.Description = description;
        if (helpEnumType != null)
            Option.HelpName = GetEnumHelpName(helpEnumType);
        else if (type.IsAssignableTo(typeof(Enum)) || (ElementTypeDatas.Length > 0 && ElementTypeDatas[0].Type.IsAssignableTo(typeof(Enum))))
            Option.HelpName = GetEnumHelpName(type);
    }

    public readonly Option Option;

    public string GetRawValue(ParseResult parseResult)
    {
        if (TypeData.Type == typeof(bool))
            return parseResult.GetValue((Option<bool>)Option).ToString();
        return parseResult.GetValue((Option<string>)Option)!;
    }

    private static string GetEnumHelpName(Type enumType)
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