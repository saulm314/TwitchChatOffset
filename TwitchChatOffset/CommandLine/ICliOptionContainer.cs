using TwitchChatOffset.Options;
using System.CommandLine;

namespace TwitchChatOffset.CommandLine;

public interface ICliOptionContainer : IOptionContainer
{
    Option Option { get; }
    string GetRawValue(ParseResult parseResult);
}