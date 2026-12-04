namespace TwitchChatOffset.Csv;

// FieldDataIndexes are possibly -1, HeaderGroups are separated by "/next"
public readonly record struct HeaderInfo(string[] Headers, int[] FieldDataIndexes, HeaderGroup[] HeaderGroups);