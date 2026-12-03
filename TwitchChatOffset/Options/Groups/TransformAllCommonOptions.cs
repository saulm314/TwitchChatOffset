namespace TwitchChatOffset.Options.Groups;

public record TransformAllCommonOptions : OptionGroup<TransformAllCommonOptions>
{
    public TransformCommonOptions TransformOptions = new();

    [Option(nameof(Opts.InputDir))]
    public string InputDir = null!;

    [Option(nameof(Opts.SearchPattern))]
    public string SearchPattern = null!;

    [Option(nameof(Opts.OutputDir))]
    public string OutputDir = null!;

    [Option(nameof(Opts.Suffix))]
    public string Suffix = null!;

    [Option(nameof(Opts.CsvArrayDelimiter))]
    public string CsvArrayDelimiter = null!;
}