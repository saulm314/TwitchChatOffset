using static TwitchChatOffset.Options.Groups.Opts;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public record SubtitleOptions : OptionGroup<SubtitleOptions>
{
    [Option(nameof(SubPosition))]
    public AnchorPoint Position;

    [Option(nameof(SubMaxMessages))]
    public long MaxMessages;

    [Option(nameof(SubMaxCharsPerLine))]
    public long MaxCharsPerLine;

    [Option(nameof(SubWindowOpacity))]
    public long WindowOpacity;

    [Option(nameof(SubTextColor))]
    public string TextColor = null!;

    [Option(nameof(Opts.SubFontSize))]
    public long SubFontSize;

    [Option(nameof(Opts.SubBackgroundEnable))]
    public bool SubBackgroundEnable;

    [Option(nameof(Opts.SubOutlineDisable))]
    public bool SubOutlineDisable;

    [Option(nameof(Opts.SubColorSeed))]
    public long SubColorSeed;

    public SubtitleSectionOptions SectionOptions = new();
}