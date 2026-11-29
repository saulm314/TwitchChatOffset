using static TwitchChatOffset.Options.Groups.Opts;
using static System.Drawing.ColorTranslator;
using TwitchChatOffset.Subtitles;
using System.Drawing;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public record SubtitleSectionOptions : OptionGroup<SubtitleSectionOptions>
{
    [Option(nameof(SubScale))]
    public Plicit<double> Scale;

    [Option(nameof(SubShadow))]
    public Plicit<Shadow> Shadow;

    [Option(nameof(SubBackgroundOpacity))]
    public Plicit<long> BackgroundOpacity;

    [Option(nameof(SubShadowColor))]
    public Plicit<string> ShadowColor;

    [Option(nameof(SubBackgroundColor))]
    public Plicit<string> BackgroundColor;

    public void Deconstruct(out float scale, out ShadowType? shadow, out byte backgroundOpacity, out Color shadowColor, out Color backgroundColor)
    {
        scale = (float)(double)Scale;
        shadow = Shadow.Value.Convert();
        backgroundOpacity = (byte)(long)BackgroundOpacity;
        shadowColor = FromHtml(ShadowColor);
        backgroundColor = FromHtml(BackgroundColor);
    }
}