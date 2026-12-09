using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;

namespace TwitchChatOffset.Options;

public static class OptionGroup
{
    public static void PrintVerbose<TOptionGroup>(this IEnumerable<TOptionGroup> optionGroups, object? heading)
        where TOptionGroup : OptionGroup<TOptionGroup>, new()
    {
        if (!Verbose)
            return;
        PrintLine(heading);
        Indent++;
        int i = 1;
        foreach (TOptionGroup options in optionGroups)
        {
            if (i % 50 == 0)
            {
                PrintWarning("Press Enter to continue...");
                Console.ReadLine();
            }
            options.PrintVerbose($"Option {i++}:");
        }
        Indent--;
    }
}

public abstract record OptionGroup<TOptionGroup> : ICloneable where TOptionGroup : OptionGroup<TOptionGroup>, new()
{
    public static FieldData[] FieldDatas
    {
        get
        {
            if (field != null)
                return field;
            List<FieldData> fieldDatas = [];
            FieldInfo[] fields = typeof(TOptionGroup).GetFields(BindingFlags.Instance | BindingFlags.Public);
            foreach (FieldInfo @field in fields)
            {
                OptionAttribute? attribute = @field.GetCustomAttribute<OptionAttribute>();
                if (attribute != null)
                {
                    ImmutableArray<FieldInfo> path = [@field];
                    FieldData fieldData = new(path, attribute.OptionContainer);
                    fieldDatas.Add(fieldData);
                    SetSpecialFieldData(fieldData);
                    continue;
                }
                Type optionGroupType = typeof(OptionGroup<>).MakeGenericType(@field.FieldType);
                if (!@field.FieldType.IsClass || !@field.FieldType.IsAssignableTo(optionGroupType))
                    continue;
                FieldData[] innerFieldDatas = GetPropertyValue<FieldData[]>(optionGroupType, nameof(FieldDatas));
                fieldDatas.AddRange(innerFieldDatas.Select(fieldData => new FieldData(fieldData.Path.Insert(0, @field), fieldData.OptionContainer)));
                SetSpecialFieldDatas(optionGroupType);
            }
            HashSet<string> aliases = [];
            foreach (FieldData fieldData in fieldDatas)
                foreach (string alias in fieldData.OptionContainer.StrippedAliases)
                    if (!aliases.Add(alias))
                        throw new InternalException($"Internal error: duplicate alias \"{alias}\" found in {typeof(TOptionGroup)}");
            return field = [..fieldDatas];
        }
    }

    public static FieldData? CliDelimiterFieldData { get { _ = FieldDatas; return field; } private set; }
    public static FieldData? CsvArrayDelimiterFieldData { get { _ = FieldDatas; return field; } private set; }

    public static TOptionGroup CreateDefault()
    {
        TOptionGroup optionGroup = new();
        foreach (FieldData fieldData in FieldDatas)
            optionGroup.WriteField(fieldData, fieldData.OptionContainer.DefaultValue);
        return optionGroup;
    }

    public TOptionGroup DeepClone()
    {
        TOptionGroup clone = new();
        foreach (FieldData fieldData in FieldDatas)
        {
            object? value = ReadField(fieldData);
            clone.WriteField(fieldData, value);
        }
        return clone;
    }

    object ICloneable.Clone() => DeepClone();

    public void WriteField(FieldData fieldData, object? value)
    {
        object? o = this;
        for (int i = 0; i < fieldData.Path.Length - 1; i++)
            o = fieldData.Path[i].GetValue(o);
        fieldData.Path[^1].SetValue(o, value);
    }

    public object? ReadField(FieldData fieldData)
    {
        object? o = this;
        foreach (FieldInfo field in fieldData.Path)
            o = field.GetValue(o);
        return o;
    }

    public T ReadField<T>(FieldData fieldData) => (T)ReadField(fieldData)!;

    public void PrintVerbose(object? heading, int i = -1)
    {
        if (!Verbose)
            return;
        if (i % 50 == 0)
        {
            PrintWarning("Press Enter to continue...");
            Console.ReadLine();
        }
        PrintLine(heading);
        Indent++;
        foreach (FieldData fieldData in FieldDatas)
        {
            string name = fieldData.OptionContainer.Slug;
            object? value = ReadField(fieldData);
            if (value is ICollection collection)
                PrintCollectionVerbose(collection, $"{name}:");
            else
                PrintLine($"{name}: {value}");
        }
        Indent--;
    }

    private static void PrintCollectionVerbose(ICollection collection, object? heading)
    {
        PrintLine(heading);
        Indent++;
        foreach (object? value in collection)
        {
            if (value is ICollection innerCollection)
                PrintCollectionVerbose(innerCollection, $"{value}:");
            else
                PrintLine(value);
        }
        Indent--;
    }

    private static void SetSpecialFieldData(FieldData fieldData)
    {
        switch (fieldData.OptionContainer.Slug)
        {
        case "cli-delimiter":       CliDelimiterFieldData = fieldData;      break;
        case "csv-array-delimiter": CsvArrayDelimiterFieldData = fieldData; break;
        }
    }

    private static void SetSpecialFieldDatas(Type optionGroupType)
    {
        CliDelimiterFieldData = GetPropertyValue<FieldData?>(optionGroupType, nameof(CliDelimiterFieldData));
        CsvArrayDelimiterFieldData = GetPropertyValue<FieldData?>(optionGroupType, nameof(CsvArrayDelimiterFieldData));
    }

    private static T GetPropertyValue<T>(Type optionGroupType, string propertyName)
        => (T)optionGroupType.GetProperty(propertyName)!.GetMethod!.Invoke(null, [])!;
}