using static TwitchChatOffset.Options.Groups.Opts;
using System.Drawing;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public record SubtitleOptions : OptionGroup<SubtitleOptions>
{
    [Option(nameof(SubPosition))]
    public AnchorPoint Position;

    [Option(nameof(SubMaxMessages))]
    public int MaxMessages;

    [Option(nameof(SubMaxCharsPerLine))]
    public int MaxCharsPerLine;

    [Option(nameof(SubWindowOpacity))]
    public byte WindowOpacity;

    [Option(nameof(SubTextColor))]
    public Color TextColor;

    [Option(nameof(SubFontSize))]
    public int FontSize;

    [Option(nameof(SubBackgroundEnable))]
    public bool BackgroundEnable;

    [Option(nameof(SubOutlineDisable))]
    public bool OutlineDisable;

    [Option(nameof(SubColorSeed))]
    public int ColorSeed;

    public SubtitleSectionOptions SectionOptions = new();
}