using TwitchChatOffset.ConsoleUtils;

namespace TwitchChatOffset.Options.Groups;

public record TransformManyCliOptions : OptionGroup<TransformManyCliOptions>
{
    public TransformManyCommonOptions CommonOptions = new();

    [Option(nameof(Opts.CliDelimiter))]
    public string CliDelimiter = null!;

    [Option(nameof(Opts.CsvFieldDelimiter))]
    public char CsvFieldDelimiter;

    [Option(nameof(Opts.Verbose))]
    public bool Verbose;

    [Option(nameof(Opts.Quiet))]
    public bool Quiet;

    [Option(nameof(Opts.Suppress))]
    public bool Suppress;

    [Option(nameof(Opts.MultiResponse))]
    public CliMultiResponse Response;
}