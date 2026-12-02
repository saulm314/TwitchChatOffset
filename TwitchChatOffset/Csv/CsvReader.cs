using TwitchChatOffset.Options;
using CSVFile;

namespace TwitchChatOffset.Csv;

public record CsvReader<TOptionGroup>(CSVReader Reader, TOptionGroup Default) where TOptionGroup : OptionGroup<TOptionGroup>, new()
{
    public CsvReader(string path, char fieldDelimiter, TOptionGroup @default)
        : this(CSVReader.FromFile(path, new CSVSettings() { FieldDelimiter = fieldDelimiter }), @default) { }
}