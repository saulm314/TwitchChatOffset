using TwitchChatOffset.Parsing;

namespace TwitchChatOffset.Options;

public interface IOptionContainer : IParsable
{
    string Slug { get; }
    string[] Aliases { get; }
    string[] StrippedAliases { get; }
}