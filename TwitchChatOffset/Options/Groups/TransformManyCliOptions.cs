using TwitchChatOffset.ConsoleUtils;

namespace TwitchChatOffset.Options.Groups;

public record TransformManyCliOptions : OptionGroup<TransformManyCliOptions>
{
    public TransformManyCommonOptions CommonOptions = new();

    [Option(nameof(Opts.Quiet))]
    public Plicit<bool> Quiet;

    [Option(nameof(Opts.Suppress))]
    public Plicit<bool> Suppress;

    [Option(nameof(Opts.MultiResponse))]
    public Plicit<CliMultiResponse> Response;

    [Option(nameof(Opts.CliDelimiter))]
    public Plicit<string> CliDelimiter;

    [Option(nameof(Opts.CsvFieldDelimiter))]
    public Plicit<char> CsvFieldDelimiter;
}