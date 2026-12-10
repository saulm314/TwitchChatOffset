using TwitchChatOffset.Options.Groups;
using System;
using System.Collections.Generic;
using System.Drawing;
using YTSubConverter.Shared;
using YTSubConverter.Shared.Formats;
using YTSubConverter.Shared.Formats.Ass;

namespace TwitchChatOffset.Subtitles;

public static class Factories
{
    public static SubtitleDocument NewDocument(this Format format)
        => format switch
        {
            Format.Ytt => new YttDocument(),
            Format.Ass => new AssDocument(new YttDocument()),
            _ => throw new InternalException($"Internal error: non-subtitle format {format} not allowed")
        };

    public static Line NewLine(this Format format, DateTime start, DateTime end, IEnumerable<Section> sections, AnchorPoint anchorPoint, byte windowOpacity,
        AssStyle? assStyle)
    {
        switch (format)
        {
        case Format.Ytt:
            return new(start, end, sections)
            {
                AndroidDarkTextHackAllowed = false,
                AnchorPoint = anchorPoint,
                WindowOpacity = windowOpacity
            };
        case Format.Ass:
            AssLine assLine = new(start, end)
            {
                Style = assStyle
            };
            assLine.Sections.AddRange(sections);
            return assLine;
        default:
            throw new InternalException($"Internal error: non-subtitle format {format} not allowed");
        }
    }

    public static AssStyle? NewAssStyle(this Format format, SubtitleDocument sub, SubtitleOptions options, int index)
    {
        if (format != Format.Ass)
            return null;
        AssStyle assStyle = new()
        {
            Name = $"TCO{index}",
            LineHeight = options.FontSize[index],
            OutlineColor = options.SectionOptions.ShadowColor[index],
            WindowOpacity = options.WindowOpacity[index],
            BackgroundEnable = options.BackgroundEnable[index],
            OutlineThickness = options.OutlineDisable[index] ? 0 : 2,
            AnchorPoint = options.Position[index]
        };
        AssDocument ass = (AssDocument)sub;
        ass.StyleMap.Add(assStyle.Name, assStyle);
        if (index == 0)
            ass.DefaultStyle = assStyle;
        return assStyle;
    }

    public static Section NewSection(this Format format, string text, SubtitleSectionOptions options, int index, Color? color = null)
    {
        Section section = format switch
        {
            Format.Ytt => new Section(text),
            Format.Ass => new AssSection(text),
            _ => throw new InternalException($"Internal error: non-subtitle format {format} not allowed")
        };
        if (color != null)
            section.ForeColor = (Color)color;
        section.ApplyOptions(options, index, format);
        return section;
    }
}