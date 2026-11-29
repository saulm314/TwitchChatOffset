using TwitchChatOffset.Options.Groups;
using System.CommandLine;
using TwitchChatOffset.Options;

namespace TwitchChatOffset.CommandLine;

public static class CliOptionUtils
{
    public static void AddOptions<TOptionGroup>(this Command command) where TOptionGroup : OptionGroup<TOptionGroup>, new()
    {
        foreach (FieldPath fieldPath in OptionGroup<TOptionGroup>.FieldPaths)
        {
            ICliOptionContainer optionContainer = (ICliOptionContainer)fieldPath.FieldData.Attribute.OptionContainer;
            command.Add(optionContainer.Option);
        }
    }

    public static TOptionGroup ParseOptions<TOptionGroup>(this ParseResult parseResult) where TOptionGroup : OptionGroup<TOptionGroup>, new()
    {
        OptionGroup<TOptionGroup>.StartParse();
        
        // we need to parse the CLI delimiter first, since parsing the other options may rely on knowing the CLI delimiter
        string? cliDelimiter = (Plicit<string>?)Opts.CliDelimiter.FieldData!.GetValue(parseResult, null);
        TOptionGroup options = new();
        foreach (FieldPath fieldPath in OptionGroup<TOptionGroup>.FieldPaths)
        {
            IPlicit value = fieldPath.FieldData.GetValue(parseResult, cliDelimiter);
            options.WriteField(fieldPath, value);
        }
        OptionGroup<TOptionGroup>.EndParse();
        return options;
    }
}