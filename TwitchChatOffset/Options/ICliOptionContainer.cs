using System.CommandLine;

namespace TwitchChatOffset.Options;

public interface ICliOptionContainer : IOptionContainer
{
    Option Option { get; }
}