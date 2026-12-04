using System;
using System.Collections.Immutable;
using System.Reflection;

namespace TwitchChatOffset.Options;

public class FieldData
{
    public FieldData(ImmutableArray<FieldInfo> path, OptionContainer optionContainer)
    {
        Path = path;
        OptionContainer = optionContainer;
        Type type = path[^1].FieldType;
        Type defaultValueType = optionContainer.DefaultValue.GetType();
        if (!defaultValueType.IsAssignableTo(type))
            throw new InternalException($"Internal error: for option \"{optionContainer.Slug}\", the default value of type {defaultValueType} "
                + $"is not assignable to field of type {type}");
    }

    public readonly ImmutableArray<FieldInfo> Path;
    public readonly OptionContainer OptionContainer;
}