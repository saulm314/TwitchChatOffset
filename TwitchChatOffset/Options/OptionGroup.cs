using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;

namespace TwitchChatOffset.Options;

public abstract record OptionGroup<TOptionGroup> : ICloneable where TOptionGroup : OptionGroup<TOptionGroup>, new()
{
    public static FieldPath[] FieldPaths
    {
        get
        {
            if (_fieldPaths != null)
                return _fieldPaths;
            List<FieldPath> fieldPaths = [];
            FieldInfo[] fields = typeof(TOptionGroup).GetFields(BindingFlags.Instance | BindingFlags.Public);
            foreach (FieldInfo @field in fields)
            {
                OptionAttribute? attribute = @field.GetCustomAttribute<OptionAttribute>();
                if (attribute != null)
                {
                    ImmutableArray<FieldInfo> path = [@field];
                    FieldData fieldData = new(@field.FieldType, attribute);
                    fieldPaths.Add(new(path, fieldData));
                    continue;
                }
                Type optionGroupType = typeof(OptionGroup<>).MakeGenericType(@field.FieldType);
                if (!@field.FieldType.IsClass || !@field.FieldType.IsAssignableTo(optionGroupType))
                    continue;
                PropertyInfo innerFieldPathsProperty = optionGroupType.GetProperty(nameof(FieldPaths), BindingFlags.Static | BindingFlags.Public)!;
                FieldPath[] innerFieldPaths = (FieldPath[])innerFieldPathsProperty.GetMethod!.Invoke(null, [])!;
                fieldPaths.AddRange(innerFieldPaths.Select(fieldPath => fieldPath with { Path = fieldPath.Path.Insert(0, @field) }));
            }
            return _fieldPaths = [..fieldPaths];
        }
    }

    // must be called at the start of parsing
    public static void StartParse()
    {
        foreach (FieldPath fieldPath in FieldPaths)
            fieldPath.FieldData.LinkToOptionContainer();
    }

    // must be called at the end of parsing
    // else in a subsequent parse of a different option group, creating a link will throw an internal exception
    // this is an intended design to prevent us from writing parsers and forgetting to create the link
    // in that case, instead of getting sneaky bugs, a null reference exception will be thrown when fetching field data
    // both methods here should have references equal to the number of parsers (at time of writing 2: CLI and CSV)
    public static void EndParse()
    {
        foreach (FieldPath fieldPath in FieldPaths)
            fieldPath.FieldData.UnlinkFromOptionContainer();
    }

    public TOptionGroup DeepClone()
    {
        TOptionGroup clone = new();
        foreach (FieldPath fieldPath in FieldPaths)
        {
            IPlicit value = ReadField(fieldPath);
            clone.WriteField(fieldPath, value);
        }
        return clone;
    }

    object ICloneable.Clone() => DeepClone();

    public void WriteField(FieldPath fieldPath, IPlicit value)
    {
        object o = this;
        for (int i = 0; i < fieldPath.Path.Length - 1; i++)
            o = fieldPath.Path[i].GetValue(o)!;
        fieldPath.Path[^1].SetValue(o, value);
    }

    public IPlicit ReadField(FieldPath fieldPath)
    {
        object o = this;
        foreach (FieldInfo field in fieldPath.Path)
            o = field.GetValue(o)!;
        return (IPlicit)o;
    }

    private static FieldPath[]? _fieldPaths;
}