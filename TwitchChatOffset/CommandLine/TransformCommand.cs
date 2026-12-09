using static TwitchChatOffset.CommandLine.Arguments;
using TwitchChatOffset.ConsoleUtils;
using TwitchChatOffset.Options.Groups;
using System.CommandLine;
using System.IO;

namespace TwitchChatOffset.CommandLine;

public static class TransformCommand
{
    public static readonly Command Command = new("transform", "Transform a JSON Twitch chat file and put the new contents in a new file");

    static TransformCommand()
    {
        Command.Add(InputArgument);
        Command.Add(OutputArgument);
        Command.AddOptions<TransformOptions>();
        Command.SetAction(Execute);
    }

    private static void Execute(ParseResult parseResult)
    {
        string inputPath = parseResult.GetValue(InputArgument)!;
        string outputPath = parseResult.GetValue(OutputArgument)!;
        TransformOptions options = parseResult.ParseOptions<TransformOptions>();
        Verbose = options.Verbose;
        PrintVerbose("CLI Arguments:");
        PrintVerbose($"{InputArgument.Name}: {inputPath}", IndentNext);
        PrintVerbose($"{OutputArgument.Name}: {outputPath}", IndentNext);
        options.PrintVerbose("CLI Options:");
        Response response = ResponseUtils.ValidateInputOutput(ref inputPath, ref outputPath, options.Response);
        if (response == Response.No)
            return;
        string input = File.ReadAllText(inputPath);
        string output = Transform.DoTransform(input, options.Options);
        File.WriteAllText(outputPath, output);
    }
}