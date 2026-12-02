using TwitchChatOffset.Options;
using TwitchChatOffset.Options.Groups;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using CSVFile;

namespace TwitchChatOffset.Csv;

public static class CsvSerialization<TOptionGroup> where TOptionGroup : OptionGroup<TOptionGroup>, new()
{
    // deserialize CSV content into fields in a class TOptionGroup that extends from OptionGroup<TOptionGroup>
    // type TOptionGroup may not have any duplicate aliases (across multiple fields or in the same field), or an internal exception will be thrown
    // if no data for a field is found, then it is left with its default value and explicit is set to false, else explicit is set to true
    public static IEnumerable<TOptionGroup> Deserialize(CsvReader csvReader)
    {
        OptionGroup<TOptionGroup>.StartParse();
        try
        {
            using CSVReader reader = csvReader.Reader;
            (CSVReader _, string cliCsvArrayDelimiter) = csvReader;
            ThrowIfDuplicateAliases();
            List<HeaderGroup> headerGroups = GetHeaderGroups(reader.Headers);
            int lineNumber = 2; // rows are 1-indexed and first row is the headers
            foreach (string[] line in reader.Lines())
                foreach (TOptionGroup data in ReadLine(reader.Headers, headerGroups, line, lineNumber++, cliCsvArrayDelimiter))
                    yield return data;
        }
        finally
        {
            OptionGroup<TOptionGroup>.EndParse();
        }
    }

    private static void ThrowIfDuplicateAliases()
    {
        HashSet<string> aliases = [];
        foreach (FieldPath fieldPath in OptionGroup<TOptionGroup>.FieldPaths)
        {
            foreach (string alias in fieldPath.FieldData.Attribute.OptionContainer.StrippedAliases)
            {
                if (!aliases.Add(alias))
                    throw new CsvSerializationInternalException.DuplicateAlias<TOptionGroup>(alias);
            }
        }
    }

    private static List<HeaderGroup> GetHeaderGroups(ReadOnlySpan<string> headers)
    {
        List<HeaderGroup> headerGroups = [];
        foreach (Range range in headers.Split("/next"))
        {
            Dictionary<string, FieldPath> dataMap = GetDataMap(headers, range, out int? arrayDelimiterIndex);
            headerGroups.Add(new(range, dataMap, arrayDelimiterIndex));
        }
        return headerGroups;
    }

    private static Dictionary<string, FieldPath> GetDataMap(ReadOnlySpan<string> headers, Range range, out int? arrayDelimiterIndex)
    {
        Dictionary<string, FieldPath> dataMap = [];
        HashSet<FieldData> addedFields = [];
        arrayDelimiterIndex = null;
    Headers:
        for (int i = range.Start.Value; i < range.End.Value; i++)
        {
            string header = headers[i];
            foreach (FieldPath fieldPath in OptionGroup<TOptionGroup>.FieldPaths)
            {
                foreach (string alias in fieldPath.FieldData.Attribute.OptionContainer.StrippedAliases)
                {
                    if (alias != header)
                        continue;
                    if (addedFields.Contains(fieldPath.FieldData))
                        throw new CsvContentException.DuplicateOption(header);
                    dataMap.Add(header, fieldPath);
                    addedFields.Add(fieldPath.FieldData);
                    if (Opts.CsvArrayDelimiter.FieldData == fieldPath.FieldData)
                        arrayDelimiterIndex = i;
                    continue Headers;
                }
            }
        }
        return dataMap;
    }

    private static IEnumerable<TOptionGroup> ReadLine(string[] allHeaders, List<HeaderGroup> headerGroups, string[] wholeLine, int lineNumber,
        string cliCsvArrayDelimiter)
    {
        TOptionGroup? previousData = null;
        string? previousArrayDelimiter = null;
        foreach (HeaderGroup headerGroup in headerGroups)
        {
            (Range range, Dictionary<string, FieldPath> dataMap, int? arrayDelimiterIndex) = headerGroup;
            TOptionGroup data = previousData?.DeepClone() ?? new();
            ReadOnlySpan<string> headers = allHeaders.AsSpan()[range];
            ReadOnlySpan<string> line;
            if (range.Start.Value >= wholeLine.Length)
                line = [];
            else if (range.End.Value >= wholeLine.Length)
                line = wholeLine.AsSpan()[range.Start..];
            else
                line = wholeLine.AsSpan()[range];
            int fieldCount = int.Min(line.Length, headers.Length);
            string arrayDelimiter = cliCsvArrayDelimiter;
            if (previousArrayDelimiter != null)
                arrayDelimiter = previousArrayDelimiter;
            if (arrayDelimiterIndex != null && line[(int)arrayDelimiterIndex] != string.Empty)
                arrayDelimiter = previousArrayDelimiter = line[(int)arrayDelimiterIndex];
            for (int i = 0; i < fieldCount; i++)
                ReadField(data, line[i], headers[i], dataMap, lineNumber, arrayDelimiter);
            previousData = data;
            yield return data;
        }
    }

    private static void ReadField(TOptionGroup data, string field, string header, Dictionary<string, FieldPath> dataMap, int lineNumber, string arrayDelimiter)
    {
        if (!dataMap.TryGetValue(header, out FieldPath? fieldPath))
            return;
        if (field == string.Empty)
            return;
        FieldData fieldData = fieldPath.FieldData;
        object defaultValue = fieldData.Attribute.OptionContainer.DefaultValue;
        object? rawValue = Parser.TryParse(field, arrayDelimiter, fieldData.Type, fieldData.ElementType, fieldData.ElementConverter, defaultValue);
        if (rawValue == null)
        {
            PrintWarning($"at row {lineNumber}, column \"{header}\"", IndentNext);
            PrintWarning("Treating as an empty field...");
            return;
        }
        IPlicit plicit = fieldData.CreatePlicit(rawValue, true);
        data.WriteField(fieldPath, plicit);
    }
}