using static TwitchChatOffset.Options.Groups.Opts;
using static System.Drawing.ColorTranslator;
using TwitchChatOffset.Subtitles;
using System.Drawing;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public record SubtitleSectionOptions : OptionGroup<SubtitleSectionOptions>
{
    [Option(nameof(SubScale))]
    public double Scale;

    [Option(nameof(SubShadow))]
    public Shadow Shadow;

    [Option(nameof(SubBackgroundOpacity))]
    public long BackgroundOpacity;

    [Option(nameof(SubShadowColor))]
    public string ShadowColor = null!;

    [Option(nameof(SubBackgroundColor))]
    public string BackgroundColor = null!;

    public void Deconstruct(out float scale, out ShadowType? shadow, out byte backgroundOpacity, out Color shadowColor, out Color backgroundColor)
    {
        scale = (float)(double)Scale;
        shadow = Shadow.Convert();
        backgroundOpacity = (byte)(long)BackgroundOpacity;
        shadowColor = FromHtml(ShadowColor);
        backgroundColor = FromHtml(BackgroundColor);
    }
}