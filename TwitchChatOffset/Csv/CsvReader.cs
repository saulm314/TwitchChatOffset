using CSVFile;

namespace TwitchChatOffset.Csv;

public record CsvReader(CSVReader Reader, string CliCsvArrayDelimiter)
{
    public CsvReader(string path, char fieldDelimiter, string cliCsvArrayDelimiter)
        : this(CSVReader.FromFile(path, new CSVSettings() { FieldDelimiter = fieldDelimiter }), cliCsvArrayDelimiter) { }
}