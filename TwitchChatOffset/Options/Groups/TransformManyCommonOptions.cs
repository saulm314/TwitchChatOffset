namespace TwitchChatOffset.Options.Groups;

public record TransformManyCommonOptions : OptionGroup<TransformManyCommonOptions>
{
    [Option(nameof(Opts.InputFile))]
    public string InputFile = null!;

    [Option(nameof(Opts.OutputFile))]
    public string OutputFile = null!;

    public TransformCommonOptions TransformOptions = new();

    [Option(nameof(Opts.InputDir))]
    public string InputDir = null!;

    [Option(nameof(Opts.OutputDir))]
    public string OutputDir = null!;

    [Option(nameof(Opts.Suffix))]
    public string Suffix = null!;

    [Option(nameof(Opts.CsvArrayDelimiter))]
    public string CsvArrayDelimiter = null!;
}