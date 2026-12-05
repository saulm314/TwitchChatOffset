using System;

namespace TwitchChatOffset.Parsing;

public readonly record struct RawSanitizers(Func<string, Wrap<string>?>? StringSanitizer = null, Func<string, Wrap<string>?>?[]? StringElementSanitizers = null,
    Func<object?, Wrap?>? ObjectSanitizer = null, Func<object?, Wrap?>?[]? ObjectElementSanitizers = null);