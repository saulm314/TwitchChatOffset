using static TwitchChatOffset.Options.Groups.Opts;
using TwitchChatOffset.Subtitles;
using System.Drawing;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public record SubtitleOptions : OptionGroup<SubtitleOptions>
{
    [Option(nameof(SubPosition))]
    public AnchorPoint[] Position = null!;

    [Option(nameof(SubMaxMessages))]
    public int[] MaxMessages = null!;

    [Option(nameof(SubMaxCharsPerLine))]
    public int[] MaxCharsPerLine = null!;

    [Option(nameof(SubWindowOpacity))]
    public byte[] WindowOpacity = null!;

    [Option(nameof(SubTextColor))]
    public Color[] TextColor = null!;

    [Option(nameof(SubFontSize))]
    public float[] FontSize = null!;

    [Option(nameof(SubBackgroundEnable))]
    public bool[] BackgroundEnable = null!;

    [Option(nameof(SubOutlineDisable))]
    public bool[] OutlineDisable = null!;

    [Option(nameof(SubColorSeed))]
    public int[] ColorSeed = null!;

    [Option(nameof(SubDisable))]
    public bool[] Disable = null!;

    [Option(nameof(SubSplit))]
    public Split[] Split = null!;

    public SubtitleSectionOptions SectionOptions = new();
}