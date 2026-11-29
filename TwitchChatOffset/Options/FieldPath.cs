using System.Collections.Immutable;
using System.Reflection;

namespace TwitchChatOffset.Options;

public record FieldPath(ImmutableArray<FieldInfo> Path, FieldData FieldData);