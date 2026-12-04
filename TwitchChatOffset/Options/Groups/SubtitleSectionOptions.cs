using static TwitchChatOffset.Options.Groups.Opts;
using TwitchChatOffset.Subtitles;
using System.Drawing;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public record SubtitleSectionOptions : OptionGroup<SubtitleSectionOptions>
{
    [Option(nameof(SubScale))]
    public float Scale;

    [Option(nameof(SubShadow))]
    public Shadow Shadow;

    [Option(nameof(SubBackgroundOpacity))]
    public byte BackgroundOpacity;

    [Option(nameof(SubShadowColor))]
    public Color ShadowColor;

    [Option(nameof(SubBackgroundColor))]
    public Color BackgroundColor;

    public void Deconstruct(out float scale, out ShadowType? shadow, out byte backgroundOpacity, out Color shadowColor, out Color backgroundColor)
    {
        scale = Scale;
        shadow = Shadow.Convert();
        backgroundOpacity = BackgroundOpacity;
        shadowColor = ShadowColor;
        backgroundColor = BackgroundColor;
    }
}