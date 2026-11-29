namespace TwitchChatOffset.Options;

public interface IOptionContainer
{
    string[] Aliases { get; }
    string[] StrippedAliases { get; }
    object DefaultValue { get; }
    FieldData? FieldData { get; set; }
}