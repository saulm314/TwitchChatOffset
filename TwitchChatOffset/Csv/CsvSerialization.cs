using TwitchChatOffset.Options;
using TwitchChatOffset.Parsing;
using System;
using System.Collections.Generic;
using CSVFile;

namespace TwitchChatOffset.Csv;

public static class CsvSerialization<TOptionGroup> where TOptionGroup : OptionGroup<TOptionGroup>, new()
{
    // deserialize CSV content into fields in a class TOptionGroup that extends from OptionGroup<TOptionGroup>
    // if no data is found, the value from @default is used
    public static IEnumerable<TOptionGroup> Deserialize(string path, char fieldDelimiter, TOptionGroup @default)
    {
        using CSVReader reader = CSVReader.FromFile(path, new CSVSettings() { FieldDelimiter = fieldDelimiter });
        HeaderInfo headerInfo = GetHeaderInfo(reader.Headers);
        int lineNumber = 2; // rows are 1-indexed and first row is the headers
        foreach (string[] line in reader.Lines())
            foreach (TOptionGroup data in ReadLine(headerInfo, line, lineNumber++, @default))
                yield return data;
        Plicits = [];
    }

    // after each iteration of Deserialize, find the plicitness for each FieldData here
    // given in the same order as OptionGroup<TOptionGroup>.FieldDatas
    public static CsvPlicit[] Plicits { get; private set; } = [];

    private static HeaderInfo GetHeaderInfo(string[] headers)
    {
        int[] fieldDataIndexes = new int[headers.Length];
        Array.Fill(fieldDataIndexes, -1);
        Range[] ranges = [..headers.Split("/next")];
        HeaderGroup[] headerGroups = new HeaderGroup[ranges.Length];
        for (int i = 0; i < ranges.Length; i++)
            headerGroups[i] = SetFieldDataIndexes(headers, ranges[i], fieldDataIndexes);
        return new(headers, fieldDataIndexes, headerGroups);
    }

    // array of indexes to access FieldData from OptionGroup<TOptionGroup>.FieldDatas
    private static HeaderGroup SetFieldDataIndexes(ReadOnlySpan<string> headers, Range range, int[] fieldDataIndexes)
    {
        HashSet<FieldData> addedFields = [];
        int arrayDelimiterIndex = -1;
    Headers:
        for (int headerIndex = range.Start.Value; headerIndex < range.End.Value; headerIndex++)
        {
            string header = headers[headerIndex];
            FieldData[] fieldDatas = OptionGroup<TOptionGroup>.FieldDatas;
            for (int fieldDataIndex = 0; fieldDataIndex < fieldDatas.Length; fieldDataIndex++)
            {
                FieldData fieldData = fieldDatas[fieldDataIndex];
                foreach (string alias in fieldData.OptionContainer.StrippedAliases)
                {
                    if (alias != header)
                        continue;
                    if (addedFields.Contains(fieldData))
                        throw new CsvContentException.DuplicateOption(header);
                    fieldDataIndexes[headerIndex] = fieldDataIndex;
                    addedFields.Add(fieldData);
                    if (fieldData == OptionGroup<TOptionGroup>.CsvArrayDelimiterFieldData)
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
        string defaultArrayDelimiter = @default.ReadField<string>(OptionGroup<TOptionGroup>.CsvArrayDelimiterFieldData!);
        foreach (HeaderGroup headerGroup in headerInfo.HeaderGroups)
        {
            Plicits = new CsvPlicit[OptionGroup<TOptionGroup>.FieldDatas.Length];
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

            string arrayDelimiter = defaultArrayDelimiter;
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
        int fieldDataIndex = headerInfo.FieldDataIndexes[headerIndex];
        if (fieldDataIndex < 0)
            return;
        FieldData fieldData = OptionGroup<TOptionGroup>.FieldDatas[fieldDataIndex];
        Plicits[fieldDataIndex] = CsvPlicit.Column;
        if (field == string.Empty)
            return;
        IBox? parsed = Parser.Parse(field, fieldData.OptionContainer, arrayDelimiter);
        if (parsed == null)
        {
            PrintError($"at row {lineNumber}, column \"{headerInfo.Headers[headerIndex]}\"", IndentNext);
            PrintWarning("Treating as an empty field...");
            return;
        }
        Plicits[fieldDataIndex] = CsvPlicit.Value;
        data.WriteField(fieldData, parsed.Value);
    }
}