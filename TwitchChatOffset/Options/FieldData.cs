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
        Type? defaultValueType = optionContainer.DefaultValue?.GetType();
        if (defaultValueType == null)
        {
            if (type.IsByRef)
                goto Ok;
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
                goto Ok;
            throw new InternalException($"Internal error: for option \"{optionContainer.Slug}\", the default value is null which is not assignable to type {type}");
        Ok:;
        }
        else if (!defaultValueType.IsAssignableTo(type))
            throw new InternalException($"Internal error: for option \"{optionContainer.Slug}\", the default value of type {defaultValueType} "
                + $"is not assignable to field of type {type}");
    }

    public readonly ImmutableArray<FieldInfo> Path;
    public readonly OptionContainer OptionContainer;
}