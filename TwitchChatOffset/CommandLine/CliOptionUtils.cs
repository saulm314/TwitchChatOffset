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
        CliOptionContainer cliDelimiterOptionContainer = (CliOptionContainer)OptionGroup<TOptionGroup>.CliDelimiterFieldData!.OptionContainer;
        Option<string> cliDelimiterOption = (Option<string>)cliDelimiterOptionContainer.Option;
        string cliDelimiter = parseResult.GetValue(cliDelimiterOption)!;
        TOptionGroup options = new();
        foreach (FieldData fieldData in OptionGroup<TOptionGroup>.FieldDatas)
        {
            CliOptionContainer optionContainer = (CliOptionContainer)fieldData.OptionContainer;
            string rawValue = optionContainer.GetRawValue(parseResult);
            Wrap? parsed = Parser.Parse(rawValue, optionContainer, cliDelimiter);
            if (parsed == null)
            {
                PrintError($"for option \"{optionContainer.Slug}\"", IndentNext);
                parseResult.CommandResult.Command.Parse("--help").Invoke();
                Environment.Exit(1);
            }
            options.WriteField(fieldData, parsed.Value.Value);
        }
        return options;
    }
}