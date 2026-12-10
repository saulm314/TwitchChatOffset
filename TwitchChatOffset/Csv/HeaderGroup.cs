using System;

namespace TwitchChatOffset.Csv;

// ArrayDelimiterIndex is possibly -1
public readonly record struct HeaderGroup(Range Range, int ArrayDelimiterIndex, int SubSplitIndex);