namespace TwitchChatOffset.Parsing;

public interface ISanitizerContainer
{
    Sanitizer<string, string> PreSanitizer { get; }
    Sanitizer<string, string>[] PreElementSanitizers { get; }
    ISanitizer PostSanitizer { get; }
    ISanitizer[] PostElementSanitizers { get; }
}