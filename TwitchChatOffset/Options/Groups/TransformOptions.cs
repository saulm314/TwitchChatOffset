using TwitchChatOffset.ConsoleUtils;

namespace TwitchChatOffset.Options.Groups;

public record TransformOptions : OptionGroup<TransformOptions>
{
    public TransformCommonOptions Options = new();

    [Option(nameof(Opts.Response))]
    public CliResponse Response;

    [Option(nameof(Opts.CliDelimiter))]
    public string CliDelimiter = null!;

    [Option(nameof(Opts.Verbose))]
    public bool Verbose;
}