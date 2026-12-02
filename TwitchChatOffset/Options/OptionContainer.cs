using System.Linq;

namespace TwitchChatOffset.Options;

public class OptionContainer<T>(string[] aliases, T defaultValue) : IOptionContainer where T : notnull
{
    public string Slug { get; } = aliases[0].TrimStart('-');
    public string[] Aliases { get; } = aliases;
    public string[] StrippedAliases { get; } = [..aliases.Select(alias => alias.TrimStart('-'))];
    public T DefaultValue { get; } = defaultValue;
    public FieldData? FieldData { get; set; }

    object IOptionContainer.DefaultValue => DefaultValue;
}