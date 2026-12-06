using TwitchChatOffset.Parsing;
using System.Linq;

namespace TwitchChatOffset.Options;

public class OptionContainer<T>(string[] aliases, string unparsedDefaultValue, SanitizerFactory<T, T>? sanitizerFactory = null,
    params string[] unparsedDefaultElements)
    : OptionContainer<T, T>(aliases, unparsedDefaultValue, sanitizerFactory, unparsedDefaultElements);

public class OptionContainer<TUnsanitized, T>(string[] aliases, string unparsedDefaultValue, SanitizerFactory<TUnsanitized, T>? sanitizerFactory = null,
    params string[] unparsedDefaultElements)
    : Parsable<TUnsanitized, T>(unparsedDefaultValue, sanitizerFactory, unparsedDefaultElements), IOptionContainer
{
    public string Slug { get; } = aliases[0].TrimStart('-');
    public string[] Aliases { get; } = aliases;
    public string[] StrippedAliases { get; } = [..aliases.Select(alias => alias.TrimStart('-'))];
}