using TwitchChatOffset.Parsing;
using System;
using System.Linq;

namespace TwitchChatOffset.Options;

public class OptionContainer(string[] aliases, Type type, string unparsedDefaultValue, RawSanitizers? sanitizers = null, params string[] unparsedDefaultElements)
    : Parsable(type, unparsedDefaultValue, sanitizers, unparsedDefaultElements)
{
    public readonly string Slug = aliases[0].TrimStart('-');
    public readonly string[] Aliases = aliases;
    public readonly string[] StrippedAliases = [..aliases.Select(alias => alias.TrimStart('-'))];
}