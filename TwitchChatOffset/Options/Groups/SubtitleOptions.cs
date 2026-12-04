using static TwitchChatOffset.Options.Groups.Opts;
using System.Drawing;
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
    public byte WindowOpacity;

    [Option(nameof(SubTextColor))]
    public Color TextColor;

    [Option(nameof(SubFontSize))]
    public long FontSize;

    [Option(nameof(SubBackgroundEnable))]
    public bool BackgroundEnable;

    [Option(nameof(SubOutlineDisable))]
    public bool OutlineDisable;

    [Option(nameof(SubColorSeed))]
    public long ColorSeed;

    public SubtitleSectionOptions SectionOptions = new();
}