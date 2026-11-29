namespace TwitchChatOffset.Options.Groups;

public record TransformCommonOptions : OptionGroup<TransformCommonOptions>
{
    [Option(nameof(Opts.Start))]
    public Plicit<long> Start;

    [Option(nameof(Opts.End))]
    public Plicit<long> End;

    [Option(nameof(Opts.Delay))]
    public Plicit<long> Delay;

    [Option(nameof(Opts.Format))]
    public Plicit<Format> Format;

    public SubtitleOptions SubtitleOptions = new();

    public void Deconstruct(out long start, out long end, out long delay)
    {
        start = Start;
        end = End;
        delay = Delay;
    }
}