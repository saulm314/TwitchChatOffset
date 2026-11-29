using TwitchChatOffset.ConsoleUtils;

namespace TwitchChatOffset.Options.Groups;

public record TransformAllCliOptions : OptionGroup<TransformAllCliOptions>
{
    public TransformAllCommonOptions CommonOptions = new();

    [Option(nameof(Opts.Quiet))]
    public Plicit<bool> Quiet;

    [Option(nameof(Opts.Suppress))]
    public Plicit<bool> Suppress;

    [Option(nameof(Opts.MultiResponse))]
    public Plicit<CliMultiResponse> Response;

    [Option(nameof(Opts.CsvPath))]
    public Plicit<string> CsvPath;

    [Option(nameof(Opts.CliDelimiter))]
    public Plicit<string> CliDelimiter;

    [Option(nameof(Opts.CsvFieldDelimiter))]
    public Plicit<char> CsvFieldDelimiter;
}