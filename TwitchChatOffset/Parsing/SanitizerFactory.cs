namespace TwitchChatOffset.Parsing;

public readonly record struct SanitizerFactory<TUnsanitized, T>
(
    Sanitizer<string, string>? PreSanitizer = null,
    Sanitizer<string, string>[]? PreElementSanitizers = null,
    Sanitizer<TUnsanitized, T>? PostSanitizer = null,
    ISanitizer[]? PostElementSanitizers = null
);