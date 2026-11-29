using static TwitchChatOffset.Options.Groups.Opts;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public record SubtitleOptions : OptionGroup<SubtitleOptions>
{
    [Option(nameof(SubPosition))]
    public Plicit<AnchorPoint> Position;

    [Option(nameof(SubMaxMessages))]
    public Plicit<long> MaxMessages;

    [Option(nameof(SubMaxCharsPerLine))]
    public Plicit<long> MaxCharsPerLine;

    [Option(nameof(SubWindowOpacity))]
    public Plicit<long> WindowOpacity;

    [Option(nameof(SubTextColor))]
    public Plicit<string> TextColor;

    [Option(nameof(Opts.SubFontSize))]
    public Plicit<long> SubFontSize;

    [Option(nameof(Opts.SubBackgroundEnable))]
    public Plicit<bool> SubBackgroundEnable;

    [Option(nameof(Opts.SubOutlineDisable))]
    public Plicit<bool> SubOutlineDisable;

    [Option(nameof(Opts.SubColorSeed))]
    public Plicit<long> SubColorSeed;

    public SubtitleSectionOptions SectionOptions = new();
}