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
            if (field != null)
                return field;
            List<FieldPath> fieldPaths = [];
            FieldInfo[] fields = typeof(TOptionGroup).GetFields(BindingFlags.Instance | BindingFlags.Public);
            foreach (FieldInfo @field in fields)
            {
                OptionAttribute? attribute = @field.GetCustomAttribute<OptionAttribute>();
                if (attribute != null)
                {
                    ImmutableArray<FieldInfo> path = [@field];
                    FieldData fieldData = new(@field.FieldType, attribute);
                    FieldPath fieldPath = new(path, fieldData);
                    fieldPaths.Add(fieldPath);
                    SetSpecialFieldPath(fieldPath);
                    continue;
                }
                Type optionGroupType = typeof(OptionGroup<>).MakeGenericType(@field.FieldType);
                if (!@field.FieldType.IsClass || !@field.FieldType.IsAssignableTo(optionGroupType))
                    continue;
                FieldPath[] innerFieldPaths = GetPropertyValue<FieldPath[]>(optionGroupType, nameof(FieldPaths));
                fieldPaths.AddRange(innerFieldPaths.Select(fieldPath => fieldPath with { Path = fieldPath.Path.Insert(0, @field) }));
                SetSpecialFieldPaths(optionGroupType);
            }
            HashSet<string> aliases = [];
            foreach (FieldPath fieldPath in fieldPaths)
                foreach (string alias in fieldPath.FieldData.Attribute.OptionContainer.StrippedAliases)
                    if (!aliases.Add(alias))
                        throw new InternalException($"Internal error: duplicate alias \"{alias}\" found in {typeof(TOptionGroup)}");
            return field = [..fieldPaths];
        }
    }

    public static FieldPath? CliDelimiterFieldPath { get { _ = FieldPaths; return field; } private set; }
    public static FieldPath? CsvArrayDelimiterFieldPath { get { _ = FieldPaths; return field; } private set; }

    public static TOptionGroup CreateDefault()
    {
        TOptionGroup optionGroup = new();
        foreach (FieldPath fieldPath in FieldPaths)
            optionGroup.WriteField(fieldPath, fieldPath.FieldData.Attribute.OptionContainer.DefaultValue);
        return optionGroup;
    }

    public TOptionGroup DeepClone()
    {
        TOptionGroup clone = new();
        foreach (FieldPath fieldPath in FieldPaths)
        {
            object value = ReadField(fieldPath);
            clone.WriteField(fieldPath, value);
        }
        return clone;
    }

    object ICloneable.Clone() => DeepClone();

    public void WriteField(FieldPath fieldPath, object value)
    {
        object o = this;
        for (int i = 0; i < fieldPath.Path.Length - 1; i++)
            o = fieldPath.Path[i].GetValue(o)!;
        fieldPath.Path[^1].SetValue(o, value);
    }

    public object ReadField(FieldPath fieldPath)
    {
        object o = this;
        foreach (FieldInfo field in fieldPath.Path)
            o = field.GetValue(o)!;
        return o;
    }

    public T ReadField<T>(FieldPath fieldPath) => (T)ReadField(fieldPath);

    private static void SetSpecialFieldPath(FieldPath fieldPath)
    {
        switch (fieldPath.FieldData.Attribute.OptionContainer.Slug)
        {
        case "cli-delimiter":       CliDelimiterFieldPath = fieldPath; break;
        case "csv-array-delimiter": CsvArrayDelimiterFieldPath = fieldPath; break;
        }
    }

    private static void SetSpecialFieldPaths(Type optionGroupType)
    {
        CliDelimiterFieldPath = GetPropertyValue<FieldPath?>(optionGroupType, nameof(CliDelimiterFieldPath));
        CsvArrayDelimiterFieldPath = GetPropertyValue<FieldPath?>(optionGroupType, nameof(CsvArrayDelimiterFieldPath));
    }

    private static T GetPropertyValue<T>(Type optionGroupType, string propertyName)
        => (T)optionGroupType.GetProperty(propertyName)!.GetMethod!.Invoke(null, [])!;
}