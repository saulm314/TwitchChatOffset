namespace TwitchChatOffset.Options;

public interface IOptionContainer
{
    string Slug { get; }
    string[] Aliases { get; }
    string[] StrippedAliases { get; }
    object DefaultValue { get; }
}