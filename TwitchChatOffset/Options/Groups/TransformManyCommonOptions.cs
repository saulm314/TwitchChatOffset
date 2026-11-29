namespace TwitchChatOffset.Options.Groups;

public record TransformManyCommonOptions : OptionGroup<TransformManyCommonOptions>
{
    [Option(nameof(Opts.InputFile))]
    public Plicit<string> InputFile;

    [Option(nameof(Opts.OutputFile))]
    public Plicit<string> OutputFile;

    public TransformCommonOptions TransformOptions = new();

    [Option(nameof(Opts.InputDir))]
    public Plicit<string> InputDir;

    [Option(nameof(Opts.OutputDir))]
    public Plicit<string> OutputDir;

    [Option(nameof(Opts.Suffix))]
    public Plicit<string> Suffix;

    [Option(nameof(Opts.CsvArrayDelimiter))]
    public Plicit<string> CsvArrayDelimiter;
}