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
            ICliOptionContainer optionContainer = (ICliOptionContainer)fieldData.OptionContainer;
            command.Add(optionContainer.Option);
        }
    }

    public static TOptionGroup ParseOptions<TOptionGroup>(this ParseResult parseResult) where TOptionGroup : OptionGroup<TOptionGroup>, new()
    {
        string cliDelimiter = parseResult.GetSpecialValue<string>(OptionGroup<TOptionGroup>.CliDelimiterFieldData!);
        string subSplitStr = parseResult.GetSpecialValue<string>(OptionGroup<TOptionGroup>.SubSplitFieldData!);
        Array subSplit = (Array)Parser.Parse(subSplitStr, OptionGroup<TOptionGroup>.SubSplitFieldData!.OptionContainer, cliDelimiter)!.Value!;
        TOptionGroup options = new();
        foreach (FieldData fieldData in OptionGroup<TOptionGroup>.FieldDatas)
        {
            ICliOptionContainer optionContainer = (ICliOptionContainer)fieldData.OptionContainer;
            string rawValue = optionContainer.GetRawValue(parseResult);
            IBox? parsed = Parser.Parse(rawValue, optionContainer, cliDelimiter, subSplit.Length);
            if (parsed == null)
            {
                PrintError($"for option \"{optionContainer.Slug}\"", IndentNext);
                parseResult.CommandResult.Command.Parse("--help").Invoke();
                Environment.Exit(1);
            }
            options.WriteField(fieldData, parsed.Value);
        }
        return options;
    }

    private static T GetSpecialValue<T>(this ParseResult parseResult, FieldData fieldData)
    {
        ICliOptionContainer optionContainer = (ICliOptionContainer)fieldData.OptionContainer;
        Option<T> option = (Option<T>)optionContainer.Option;
        return parseResult.GetValue(option)!;
    }
}