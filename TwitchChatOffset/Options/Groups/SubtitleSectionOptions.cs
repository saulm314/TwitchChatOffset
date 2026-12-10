using static TwitchChatOffset.Options.Groups.Opts;
using System.Drawing;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public record SubtitleSectionOptions : OptionGroup<SubtitleSectionOptions>
{
    [Option(nameof(SubScale))]
    public float[] Scale = null!;

    [Option(nameof(SubShadow))]
    public ShadowType?[] Shadow = null!;

    [Option(nameof(SubBackgroundOpacity))]
    public byte[] BackgroundOpacity = null!;

    [Option(nameof(SubShadowColor))]
    public Color[] ShadowColor = null!;

    [Option(nameof(SubBackgroundColor))]
    public Color[] BackgroundColor = null!;

    public void Deconstruct(out float[] scale, out ShadowType?[] shadow, out byte[] backgroundOpacity, out Color[] shadowColor, out Color[] backgroundColor)
    {
        scale = Scale;
        shadow = Shadow;
        backgroundOpacity = BackgroundOpacity;
        shadowColor = ShadowColor;
        backgroundColor = BackgroundColor;
    }
}