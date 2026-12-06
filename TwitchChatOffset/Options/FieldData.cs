using System.Collections.Immutable;
using System.Reflection;

namespace TwitchChatOffset.Options;

public class FieldData(ImmutableArray<FieldInfo> path, IOptionContainer optionContainer)
{
    public readonly ImmutableArray<FieldInfo> Path = path;
    public readonly IOptionContainer OptionContainer = optionContainer;
}