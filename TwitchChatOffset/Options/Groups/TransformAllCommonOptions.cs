namespace TwitchChatOffset.Options.Groups;

public record TransformAllCommonOptions : OptionGroup<TransformAllCommonOptions>
{
    public TransformCommonOptions TransformOptions = new();

    [Option(nameof(Opts.InputDir))]
    public Plicit<string> InputDir;

    [Option(nameof(Opts.SearchPattern))]
    public Plicit<string> SearchPattern;

    [Option(nameof(Opts.OutputDir))]
    public Plicit<string> OutputDir;

    [Option(nameof(Opts.Suffix))]
    public Plicit<string> Suffix;

    [Option(nameof(Opts.CsvArrayDelimiter))]
    public Plicit<string> CsvArrayDelimiter;
}