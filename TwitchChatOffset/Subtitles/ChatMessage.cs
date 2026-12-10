using System;
using Newtonsoft.Json.Linq;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Subtitles;

public readonly record struct ChatMessage(Section Name, Section Message, TimeSpan Time, JToken Comment);