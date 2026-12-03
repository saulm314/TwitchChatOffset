namespace TwitchChatOffset.Options.Groups;

public record TransformCommonOptions : OptionGroup<TransformCommonOptions>
{
    [Option(nameof(Opts.Start))]
    public long Start;

    [Option(nameof(Opts.End))]
    public long End;

    [Option(nameof(Opts.Delay))]
    public long Delay;

    [Option(nameof(Opts.Format))]
    public Format Format;

    public SubtitleOptions SubtitleOptions = new();

    public void Deconstruct(out long start, out long end, out long delay)
    {
        start = Start;
        end = End;
        delay = Delay;
    }
}