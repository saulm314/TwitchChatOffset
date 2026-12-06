namespace TwitchChatOffset.Parsing;

public delegate Wrap<T>? Sanitize<TUnsanitized, T>(TUnsanitized obj);