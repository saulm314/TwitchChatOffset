namespace TwitchChatOffset.Csv;

// FieldPathIndexes are possibly -1, HeaderGroups are separated by "/next"
public readonly record struct HeaderInfo(string[] Headers, int[] FieldPathIndexes, HeaderGroup[] HeaderGroups);