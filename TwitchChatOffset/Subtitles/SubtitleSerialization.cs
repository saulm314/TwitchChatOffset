using static System.Drawing.ColorTranslator;
using TwitchChatOffset.Json;
using TwitchChatOffset.Options;
using TwitchChatOffset.Options.Groups;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.IO;
using System.IO.Hashing;
using System.Text;
using Newtonsoft.Json.Linq;
using YTSubConverter.Shared;
using YTSubConverter.Shared.Formats;
using YTSubConverter.Shared.Formats.Ass;

namespace TwitchChatOffset.Subtitles;

public static class SubtitleSerialization
{
    public static string Serialize(JToken json, SubtitleOptions options, Format format)
    {
        Reallocate(options);
        JArray comments = json.D("comments").As<JArray>();
        SubtitleDocument sub = format.NewDocument();
        Queue<ChatMessage> prevVisibleMessages = new(0);
        int commentIndex = 0;
        for (int i = 0; i < options.Split.Length; i++)
        {
            if (format == Format.Ytt && options.WindowOpacity[i] == 255)
            {
                PrintWarning("Warning: sub-window-opacity is 255 which for some reason may get overridden in the YouTube player, treating it as 254 instead",
                    IndentNext);
                options.WindowOpacity[i] = 254;
            }
            if (options.SectionOptions.BackgroundOpacity[i] == 255)
            {
                PrintWarning("Warning: sub-background-opacity is 255 which for some reason may get overridden in the YouTube player, treating it as 254 instead",
                    IndentNext);
                options.SectionOptions.BackgroundOpacity[i] = 254;
            }
            if (format != Format.Ytt)
            {
                options.SectionOptions.BackgroundOpacity[i] = 0;
                options.SectionOptions.Shadow[i] = options.OutlineDisable[i] ? null : ShadowType.Glow;
            }
            sub.SerializeSplit(comments, options, i, format, ref prevVisibleMessages, ref commentIndex);
        }
        StringWriter stringWriter = new() { NewLine = "\n" };
        sub.Save(stringWriter);
        return stringWriter.ToString();
    }

    static SubtitleSerialization()
    {
        SubtitleOptions @default = OptionGroup<SubtitleOptions>.CreateDefault();
        FieldData[] fieldDatas = OptionGroup<SubtitleOptions>.FieldDatas;
        _defaultElements = new object?[fieldDatas.Length];
        for (int i = 0; i < fieldDatas.Length; i++)
            _defaultElements[i] = @default.ReadField<Array>(fieldDatas[i]).GetValue(0);
    }

    private static readonly object?[] _defaultElements;
    private static void Reallocate(SubtitleOptions options)
    {
        int count;
        if (options.Split[^1].Offset < 0)
            count = options.Split.Length;
        else
            count = options.Split.Length + 1;
        FieldData[] fieldDatas = OptionGroup<SubtitleOptions>.FieldDatas;
        for (int i = 0; i < fieldDatas.Length; i++)
        {
            FieldData fieldData = fieldDatas[i];
            Array smallArray = options.ReadField<Array>(fieldData);
            if (smallArray.Length >= count)
                continue;
            Array bigArray = Array.CreateInstance(fieldData.OptionContainer.ElementType!, count);
            for (int j = 0; j < smallArray.Length; j++)
                bigArray.SetValue(smallArray.GetValue(j), j);
            for (int j = smallArray.Length; j < bigArray.Length; j++)
                bigArray.SetValue(_defaultElements[i], j);
            options.WriteField(fieldData, bigArray);
        }
    }

    private static void SerializeSplit(this SubtitleDocument sub, JArray comments, SubtitleOptions options, int index, Format format,
        ref Queue<ChatMessage> prevVisibleMessages, ref int commentIndex)
    {
        AssStyle? assStyle = format.NewAssStyle(sub, options, index);
        Dictionary<string, Color> userColors = [];
        Queue<ChatMessage> visibleMessages = new(options.MaxMessages[index]);
        long split = options.Split[index].Offset;
        ChatMessage? chatMessage = null;
        if (commentIndex < comments.Count)
            chatMessage = GetChatMessage(comments[commentIndex], userColors, options, index, format);
        if (index > 0 && options.Split[index - 1].Continuity == Continuity.Continuous)
        {
            while (prevVisibleMessages.Count > options.MaxMessages[index])
                _ = prevVisibleMessages.Dequeue();
            while (prevVisibleMessages.Count > 0)
            {
                ChatMessage oldChatMessage = prevVisibleMessages.Dequeue();
                ChatMessage newChatMessage = GetChatMessage(oldChatMessage.Comment, userColors, options, index, format) with
                    { Time = TimeSpan.FromSeconds(options.Split[index - 1].Offset) };
                visibleMessages.Enqueue(newChatMessage);
            }
            AddLine(sub, visibleMessages, chatMessage, split, options, index, format, assStyle);
        }
        for (; commentIndex < comments.Count; commentIndex++)
        {
            if (split >= 0 && comments[commentIndex].D("content_offset_seconds").As<long>() >= split)
                break;

            ChatMessage? nextChatMessage = null;
            if (commentIndex + 1 < comments.Count)
                nextChatMessage = GetChatMessage(comments[commentIndex + 1], userColors, options, index, format);

            if (visibleMessages.Count >= options.MaxMessages[index])
                _ = visibleMessages.Dequeue();
            visibleMessages.Enqueue(chatMessage!.Value);

            AddLine(sub, visibleMessages, nextChatMessage, split, options, index, format, assStyle);

            chatMessage = nextChatMessage;
        }
        prevVisibleMessages = visibleMessages;
    }

    private static ChatMessage GetChatMessage(JToken comment, Dictionary<string, Color> userColors, SubtitleOptions options, int index, Format format)
    {
        long offset = comment.D("content_offset_seconds").As<long>();
        TimeSpan timeSpan = TimeSpan.FromSeconds(offset);

        JToken message = comment.D("message");
        string displayName = comment.D("commenter").D("display_name").As<string>();
        string messageStr = message.D("body").As<string>();
        GetWrappedMessage(displayName, messageStr, options.MaxCharsPerLine[index], out string wrappedDisplayName, out string wrappedMessage);

        Color userColor = GetUserColor(userColors, displayName, message, options, index);

        Section displayNameSection = format.NewSection(wrappedDisplayName, options.SectionOptions, index, userColor);
        Section messageSection = format.NewSection(wrappedMessage, options.SectionOptions, index, options.TextColor[index]);

        return new(displayNameSection, messageSection, timeSpan, comment);
    }

    private static Color GetUserColor(Dictionary<string, Color> userColors, string user, JToken message, SubtitleOptions options, int index)
    {
        if (userColors.TryGetValue(user, out Color color))
            return color;
        string? userColorStr = message.D("user_color").AsN<string>()?.Value;
        if (userColorStr == null)
        {
            color = GetRandomDeterministicColor(user, options.ColorSeed[index]);
            userColors.Add(user, color);
            return color;
        }
        color = FromHtml(userColorStr);
        userColors.Add(user, color);
        return color;
    }

    private static Color GetRandomDeterministicColor(string seed, int seed2)
    {
        Span<byte> bytes = stackalloc byte[seed.Length * 2];    // each char is 2 bytes, so byte count is double the char count
        _ = Encoding.Unicode.GetBytes(seed, bytes);             // .NET uses UTF-16 (16-bit/2-byte) encoding, which is represented in Encoding.Unicode
        uint argb = XxHash32.HashToUInt32(bytes, seed2);        // deterministic hash into a random 32-bit value
        argb |= 0xFF000000;                                     // set the first byte to FF to make alpha=255 (fully opaque), RGB values remain unchanged
        return Color.FromArgb((int)argb);                       // cast to Int32 preserves all the same bits since sizeof(UInt32)=sizeof(Int32)=4
    }

    private static void GetWrappedMessage(string displayName, string message, int maxCharsPerLine, out string wrappedDisplayName, out string wrappedMessage)
    {
        string total = displayName + ": " + message;
        string wrappedTotal = GetWrappedText(total.AsSpan(), maxCharsPerLine);
        int colonIndex = wrappedTotal.IndexOf(':');
        wrappedDisplayName = wrappedTotal[..(colonIndex + 2)];
        wrappedMessage = wrappedTotal[(colonIndex + 2)..];
    }

    private static string GetWrappedText(ReadOnlySpan<char> text, int maxCharsPerLine)
    {
        StringBuilder builder = new();
        int index = 0;
        while (text.Length - index > maxCharsPerLine)
        {
            int whiteSpaceIndex = FindLastIndex(text, index, maxCharsPerLine, char.IsWhiteSpace);
            if (whiteSpaceIndex == -1)
            {
                builder.Append(text[index..(index += maxCharsPerLine)]);
                builder.Append('\n');
                continue;
            }
            builder.Append(text[index..whiteSpaceIndex]);
            builder.Append('\n');
            index = whiteSpaceIndex + 1;
        }
        builder.Append(text[index..]);
        return builder.ToString();
    }

    private static int FindLastIndex<T>(ReadOnlySpan<T> span, int startIndex, int count, Predicate<T> match)
    {
        for (int i = startIndex + count - 1; i >= startIndex; i--)
            if (match(span[i]))
                return i;
        return -1;
    }

    [SuppressMessage("Style", "IDE0028:Simplify collection initialization", Justification = "See GlobalSuppressions.cs")]
    private static void AddLine(SubtitleDocument sub, Queue<ChatMessage> chatMessages, ChatMessage? nextChatMessage, long split, SubtitleOptions options,
        int index, Format format, AssStyle? assStyle)
    {
        if (options.Disable[index])
            return;
        if (chatMessages.Count == 0)
            return;
        List<Section> sections = new(chatMessages.Count * 3);
        ChatMessage lastChatMessage = default;
        foreach (ChatMessage chatMessage in chatMessages)
        {
            sections.Add(chatMessage.Name);
            sections.Add(chatMessage.Message);
            sections.Add(format.NewSection("\n", options.SectionOptions, index));
            lastChatMessage = chatMessage;
        }
        TimeSpan endTime;
        TimeSpan nextMessageTime = nextChatMessage?.Time ?? format.GetMaxTimeSpan(lastChatMessage);
        TimeSpan splitTime = split >= 0 ? TimeSpan.FromSeconds(split) : nextMessageTime;
        endTime = nextMessageTime < splitTime ? nextMessageTime : splitTime;
        DateTime start = SubtitleDocument.TimeBase + lastChatMessage.Time;
        DateTime end = SubtitleDocument.TimeBase + endTime;
        // if any line has the same start and end value, YTSubConverter appears to automatically get rid of that line when saving the YTT file
        Line line = format.NewLine(start, end, sections, options.Position[index], options.WindowOpacity[index], assStyle);
        sub.Lines.Add(line);
    }
}