namespace TwitchChatOffset.Parsing;

public interface ISanitizer
{
    IBox? Sanitize(object? obj);
}