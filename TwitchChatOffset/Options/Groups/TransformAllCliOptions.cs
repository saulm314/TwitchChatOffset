using TwitchChatOffset.ConsoleUtils;

namespace TwitchChatOffset.Options.Groups;

public record TransformAllCliOptions : OptionGroup<TransformAllCliOptions>
{
    public TransformAllCommonOptions CommonOptions = new();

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

    [Option(nameof(Opts.CsvPath))]
    public string CsvPath = null!;
}