using System;

namespace TwitchChatOffset.Parsing;

public readonly record struct RawSanitizers(Func<string, string?>? StringSanitizer = null, Func<string, string?>?[]? StringElementSanitizers = null,
    Func<object, object?>? ObjectSanitizer = null, Func<object, object?>?[]? ObjectElementSanitizers = null);