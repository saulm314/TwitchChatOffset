using TwitchChatOffset.ConsoleUtils;

namespace TwitchChatOffset.Options.Groups;

public record TransformOptions : OptionGroup<TransformOptions>
{
    public TransformCommonOptions Options = new();

    [Option(nameof(Opts.Response))]
    public Plicit<CliResponse> Response;

    [Option(nameof(Opts.CliDelimiter))]
    public Plicit<string> CliDelimiter;
}