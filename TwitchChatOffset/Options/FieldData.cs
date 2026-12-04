using System.Collections.Immutable;
using System.Reflection;

namespace TwitchChatOffset.Options;

public class FieldData(ImmutableArray<FieldInfo> path, OptionContainer optionContainer)
{
    public readonly ImmutableArray<FieldInfo> Path = path;
    public readonly OptionContainer OptionContainer = optionContainer;
}