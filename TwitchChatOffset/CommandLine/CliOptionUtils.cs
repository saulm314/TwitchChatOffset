using TwitchChatOffset.Options;
using TwitchChatOffset.Parsing;
using System;
using System.CommandLine;

namespace TwitchChatOffset.CommandLine;

public static class CliOptionUtils
{
    public static void AddOptions<TOptionGroup>(this Command command) where TOptionGroup : OptionGroup<TOptionGroup>, new()
    {
        foreach (FieldData fieldData in OptionGroup<TOptionGroup>.FieldDatas)
        {
            CliOptionContainer optionContainer = (CliOptionContainer)fieldData.OptionContainer;
            command.Add(optionContainer.Option);
        }
    }

    public static TOptionGroup ParseOptions<TOptionGroup>(this ParseResult parseResult) where TOptionGroup : OptionGroup<TOptionGroup>, new()
    {
        // we need to parse the CLI delimiter first, since parsing the other options may rely on knowing the CLI delimiter
        CliOptionContainer cliDelimiterOptionContainer = (CliOptionContainer)OptionGroup<TOptionGroup>.CliDelimiterFieldData!.OptionContainer;
        Option<string> cliDelimiterOption = (Option<string>)cliDelimiterOptionContainer.Option;
        string cliDelimiter = parseResult.GetValue(cliDelimiterOption)!;
        TOptionGroup options = new();
        foreach (FieldData fieldData in OptionGroup<TOptionGroup>.FieldDatas)
        {
            CliOptionContainer optionContainer = (CliOptionContainer)fieldData.OptionContainer;
            string rawValue = optionContainer.GetRawValue(parseResult);
            object? value = Parser.Parse(rawValue, optionContainer, cliDelimiter);
            if (value == null)
            {
                parseResult.CommandResult.Command.Parse("--help").Invoke();
                Environment.Exit(1);
            }
            options.WriteField(fieldData, value);
        }
        return options;
    }
}