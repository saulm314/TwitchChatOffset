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
            return _fieldPaths = [..fieldPaths];
        }
    }

    public static FieldPath? CliDelimiterFieldPath { get; private set; }
    public static FieldPath? CsvArrayDelimiterFieldPath { get; private set; }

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
    {
        PropertyInfo property = optionGroupType.GetProperty(propertyName, BindingFlags.Static | BindingFlags.Public)!;
        return (T)property.GetMethod!.Invoke(null, [])!;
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

    public static TOptionGroup CreateDefault()
    {
        TOptionGroup optionGroup = new();
        foreach (FieldPath fieldPath in FieldPaths)
        {
            FieldData fieldData = fieldPath.FieldData;
            object defaultValue = fieldData.Attribute.OptionContainer.DefaultValue;
            IPlicit plicit = fieldData.CreatePlicit(defaultValue, false);
            optionGroup.WriteField(fieldPath, plicit);
        }
        return optionGroup;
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

    public Plicit<T> ReadField<T>(FieldPath fieldPath) => (Plicit<T>)ReadField(fieldPath);

    private static FieldPath[]? _fieldPaths;
}