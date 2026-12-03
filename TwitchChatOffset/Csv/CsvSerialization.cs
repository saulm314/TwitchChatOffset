using TwitchChatOffset.Options;
using TwitchChatOffset.Options.Groups;
using System;
using System.Collections.Generic;
using CSVFile;

namespace TwitchChatOffset.Csv;

public static class CsvSerialization<TOptionGroup> where TOptionGroup : OptionGroup<TOptionGroup>, new()
{
    // deserialize CSV content into fields in a class TOptionGroup that extends from OptionGroup<TOptionGroup>
    // type TOptionGroup may not have any duplicate aliases (across multiple fields or in the same field), or an internal exception will be thrown
    // if no data for a field is found, then it is left with its default value and explicit is set to false, else explicit is set to true
    public static IEnumerable<TOptionGroup> Deserialize(string path, char fieldDelimiter, TOptionGroup @default)
    {
        OptionGroup<TOptionGroup>.StartParse();
        try
        {
            using CSVReader reader = CSVReader.FromFile(path, new CSVSettings() { FieldDelimiter = fieldDelimiter });
            HeaderInfo headerInfo = GetHeaderInfo(reader.Headers);
            int lineNumber = 2; // rows are 1-indexed and first row is the headers
            foreach (string[] line in reader.Lines())
                foreach (TOptionGroup data in ReadLine(headerInfo, line, lineNumber++, @default))
                    yield return data;
            Plicits = [];
        }
        finally
        {
            OptionGroup<TOptionGroup>.EndParse();
        }
    }

    // after each iteration of Deserialize, find the plicitness for each FieldPath here
    // given in the same order as OptionGroup<TOptionGroup>.FieldPaths
    public static CsvPlicit[] Plicits { get; private set; } = [];

    private static HeaderInfo GetHeaderInfo(string[] headers)
    {
        int[] fieldPathIndexes = new int[headers.Length];
        Array.Fill(fieldPathIndexes, -1);
        Range[] ranges = [..headers.Split("/next")];
        HeaderGroup[] headerGroups = new HeaderGroup[ranges.Length];
        for (int i = 0; i < ranges.Length; i++)
            headerGroups[i] = SetFieldPathIndexes(headers, ranges[i], fieldPathIndexes);
        return new(headers, fieldPathIndexes, headerGroups);
    }

    // array of indexes to access FieldPath from OptionGroup<TOptionGroup>.FieldPaths
    private static HeaderGroup SetFieldPathIndexes(ReadOnlySpan<string> headers, Range range, int[] fieldPathIndexes)
    {
        HashSet<FieldData> addedFields = [];
        int arrayDelimiterIndex = -1;
    Headers:
        for (int headerIndex = range.Start.Value; headerIndex < range.End.Value; headerIndex++)
        {
            string header = headers[headerIndex];
            FieldPath[] fieldPaths = OptionGroup<TOptionGroup>.FieldPaths;
            for (int fieldPathIndex = 0; fieldPathIndex < fieldPaths.Length; fieldPathIndex++)
            {
                FieldPath fieldPath = fieldPaths[fieldPathIndex];
                foreach (string alias in fieldPath.FieldData.Attribute.OptionContainer.StrippedAliases)
                {
                    if (alias != header)
                        continue;
                    if (addedFields.Contains(fieldPath.FieldData))
                        throw new CsvContentException.DuplicateOption(header);
                    fieldPathIndexes[headerIndex] = fieldPathIndex;
                    addedFields.Add(fieldPath.FieldData);
                    if (Opts.CsvArrayDelimiter.FieldData == fieldPath.FieldData)
                        arrayDelimiterIndex = headerIndex;
                    continue Headers;
                }
            }
        }
        return new(range, arrayDelimiterIndex);
    }

    private static IEnumerable<TOptionGroup> ReadLine(HeaderInfo headerInfo, string[] line, int lineNumber, TOptionGroup @default)
    {
        TOptionGroup? previousData = null;
        string? previousArrayDelimiter = null;
        foreach (HeaderGroup headerGroup in headerInfo.HeaderGroups)
        {
            Plicits = new CsvPlicit[OptionGroup<TOptionGroup>.FieldPaths.Length];
            (Range range, int arrayDelimiterIndex) = headerGroup;
            TOptionGroup data = previousData?.DeepClone() ?? @default.DeepClone();
            ReadOnlySpan<string> groupHeaders = headerInfo.Headers.AsSpan(range);
            ReadOnlySpan<string> subline;
            if (range.Start.Value >= line.Length)
                subline = [];
            else if (range.End.Value >= line.Length)
                subline = line.AsSpan(range.Start..);
            else
                subline = line.AsSpan(range);
            int fieldCount = int.Min(subline.Length, groupHeaders.Length);
            string arrayDelimiter = @default.ReadField<string>(OptionGroup<TOptionGroup>.CsvArrayDelimiterFieldPath!);
            if (previousArrayDelimiter != null)
                arrayDelimiter = previousArrayDelimiter;
            if (arrayDelimiterIndex >= 0 && subline[arrayDelimiterIndex] != string.Empty)
                arrayDelimiter = previousArrayDelimiter = subline[arrayDelimiterIndex];

            for (int i = 0; i < fieldCount; i++)
                ReadField(headerInfo, data, subline[i], range.Start.Value + i, lineNumber, arrayDelimiter);
            previousData = data;
            yield return data;
        }
    }

    private static void ReadField(HeaderInfo headerInfo, TOptionGroup data, string field, int headerIndex, int lineNumber, string arrayDelimiter)
    {
        int fieldPathIndex = headerInfo.FieldPathIndexes[headerIndex];
        if (fieldPathIndex < 0)
            return;
        FieldPath fieldPath = OptionGroup<TOptionGroup>.FieldPaths[fieldPathIndex];
        Plicits[fieldPathIndex] = CsvPlicit.Column;
        if (field == string.Empty)
            return;
        FieldData fieldData = fieldPath.FieldData;
        object defaultValue = fieldData.Attribute.OptionContainer.DefaultValue;
        object? value = Parser.TryParse(field, arrayDelimiter, fieldData.Type, fieldData.ElementType, fieldData.ElementConverter, defaultValue);
        if (value == null)
        {
            PrintWarning($"at row {lineNumber}, column \"{headerInfo.Headers[headerIndex]}\"", IndentNext);
            PrintWarning("Treating as an empty field...");
            return;
        }
        Plicits[fieldPathIndex] = CsvPlicit.Value;
        data.WriteField(fieldPath, value);
    }
}