using System.CommandLine;

namespace TwitchChatOffset.CommandLine;

public static class TcoCommand
{
    static TcoCommand()
    {
        Command.Add(PostBuildCommand.Command);
        Command.Add(TransformCommand.Command);
        Command.Add(TransformManyCommand.Command);
        Command.Add(TransformAllCommand.Command);
    }

    public static readonly RootCommand Command = new("Tools for handling Twitch chat JSON files");
}