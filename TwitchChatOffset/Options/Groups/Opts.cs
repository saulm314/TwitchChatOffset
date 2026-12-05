using static TwitchChatOffset.Parsing.Sanitizers;
using TwitchChatOffset.CommandLine;
using TwitchChatOffset.ConsoleUtils;
using TwitchChatOffset.Subtitles;
using System.Drawing;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public static class Opts
{
    public static CliOptionContainer Start => new(["--start"], typeof(long),
        "Starting point in seconds before which to dismiss chat messages (optional)",
        "0",
        new(ObjectSanitizer: num => Validate((long)num!, num => num >= 0, $"{num} must be at least 0")));

    public static CliOptionContainer End => new(["--end"], typeof(long),
        "Ending point in seconds after which to dismiss chat messages, or any negative number for no ending point (optional)",
        "-1");

    public static CliOptionContainer Delay => new(["--delay"], typeof(long),
        "Delay in seconds to apply to all messages after cutting out unneeded messages (optional)",
        "0",
        new(ObjectSanitizer: num => Validate((long)num!, num => num >= 0, $"{num} must be at least 0")));

    public static CliOptionContainer Format => new(["--format", "--formatting", "-f"], typeof(Format),
        "Format for the output file (optional)",
        "json");

    public static CliOptionContainer SubPosition => new(["--sub-position"], typeof(AnchorPoint),
        "[YTT|ASS] Position on the screen for subtitles (optional)",
        "top-left");

    public static CliOptionContainer SubMaxMessages => new(["--sub-max-messages"], typeof(long),
        "[YTT|ASS] Maximum number of messages to display at once for subtitles (must be at least 1) (optional)",
        "4",
        new(ObjectSanitizer: num => Validate((long)num!, num => num >= 1, $"{num} must be at least 1")));

    public static CliOptionContainer SubMaxCharsPerLine => new(["--sub-max-chars-per-line", "--sub-max-chars"], typeof(long),
        "[YTT|ASS] Maximum number of characters to display in a single subtitle line before it wraps to a New line (optional)",
        "40",
        new(ObjectSanitizer: num => Validate((long)num!, num => num >= 6, $"{num} must be at least 6")));

    public static CliOptionContainer SubScale => new(["--sub-scale"], typeof(float),
        "[YTT] YTT subtitle size (e.g. 0, 0.5, 1.5, etc.) (must be at least 0) (YTT only) (optional)",
        "0",
        new(ObjectSanitizer: num => Validate((float)num!, num => num >= 0f, $"{num} must be at least 0")));

    public static CliOptionContainer SubFontSize => new(["--sub-font-size"], typeof(long),
        "[ASS] ASS subtitle font size (e.g. 18, 15, 25, etc.) (must be a positive integer) (ASS only) (optional)",
        "18",
        new(ObjectSanitizer: num => Validate((long)num!, num => num >= 1, $"{num} must be at least 1")));

    public static CliOptionContainer SubShadow => new(["--sub-shadow"], typeof(Shadow),
        "[YTT] YTT Shadow type (or none) for subtitles (YTT only) (optional)",
        "glow",
        new(ObjectSanitizer: shadow => Sanitize((Shadow)shadow!, shadow => shadow.Convert())));

    public static CliOptionContainer SubOutlineDisable => new(["--sub-outline-disable"], typeof(bool),
        "[ASS] Disable outline for ASS subtitles (ASS only) (optional)",
        "false");

    public static CliOptionContainer SubWindowOpacity => new(["--sub-window-opacity"], typeof(byte),
        "[YTT|ASS] Window opacity for subtitles (the text box containing the subtitles), ranging from 0 (fully transparent) to 255 (fully opaque) (optional)",
        "0");

    public static CliOptionContainer SubBackgroundOpacity => new(["--sub-background-opacity", "--sub-bg-opacity"], typeof(byte),
        "[YTT] Background opacity for YTT subtitles (the text only, not the entire text box), ranging from 0 (fully transparent) to 254 (fully opaque) (YTT only) (optional)",
        "0");

    public static CliOptionContainer SubBackgroundEnable => new(["--sub-background-enable", "--sub-bg-enable"], typeof(bool),
        "[ASS] Enable black opaque background for ASS subtitles (the text only, not the entire text box, overrides sub-window-opacity to 0) (ASS only) (optional)",
        "false");

    public static CliOptionContainer SubTextColor => new(["--sub-text-color"], typeof(Color),
        "[YTT|ASS] Text color for subtitles, (e.g. \"white\", \"#B0B0B0\", etc.) (optional)",
        "white");

    public static CliOptionContainer SubShadowColor => new(["--sub-shadow-color"], typeof(Color),
        "[YTT|ASS] Shadow color for subtitles, (e.g. \"black\", \"#B0B0B0\", etc.) (optional)",
        "black");

    public static CliOptionContainer SubBackgroundColor => new(["--sub-background-color", "--sub-bg-color"], typeof(Color),
        "[YTT] Background color for YTT subtitles, (e.g. \"black\", \"#B0B0B0\", etc.) (YTT only) (optional)",
        "black");

    public static CliOptionContainer SubColorSeed => new(["--sub-color-seed"], typeof(long),
        "[YTT|ASS] Seed for generating deterministic colors for users with no specified color (positive or negative integer) (optional)",
        "0");

    public static CliOptionContainer InputFile => new(["--input-file"], typeof(string),
        "Input file (optional)",
        string.Empty,
        new(StringSanitizer: SanitizeFilePath));

    public static CliOptionContainer InputDir => new(["--input-directory", "--input-dir", "--input", "-i"], typeof(string),
        "Input directory (optional)",
        ".",
        new(StringSanitizer: SanitizeFilePath));

    public static CliOptionContainer OutputFile => new(["--output-file"], typeof(string),
        "Output file (optional)",
        string.Empty,
        new(StringSanitizer: SanitizeFilePath));

    public static CliOptionContainer OutputDir => new(["--output-directory", "--output-dir", "--output", "-o"], typeof(string),
        "Output directory (will create if doesn't exist) (optional)",
        ".",
        new(StringSanitizer: SanitizeFilePath));

    public static CliOptionContainer Suffix => new(["--suffix"], typeof(string),
        "Suffix override for output file, e.g. \".json\", \".ytt\", \"-transformed.json\", etc., or \"/auto\" for no suffix override (optional)",
        "/auto");

    public static CliOptionContainer Quiet => new(["--quiet", "-q"], typeof(bool),
        "Do not print a message for intermediate steps such as individual files being written (optional)",
        "false");

    public static CliOptionContainer Suppress => new(["--suppress", "-Q"], typeof(bool),
        "Suppress warnings and errors (except essential) (optional)",
        "false");

    public static CliOptionContainer SearchPattern => new(["--search-pattern", "--pattern"], typeof(string),
        "Filter which files to transform by name; may contain wildcards '*' (zero or more characters) and '?' (exactly one character) (optional)",
        "*.json");

    public static CliOptionContainer Response => new(["--response"], typeof(CliResponse),
        "Set automatic response to any prompts (optional)",
        "manual");

    public static CliOptionContainer MultiResponse => new(["--response"], typeof(CliMultiResponse),
        "Set automatic response to any prompts (optional)",
        "manual");

    public static CliOptionContainer CsvPath => new(["--csv-path", "--csv"], typeof(string),
        "CSV path to specify options for multiple outputs per input (optional)",
        string.Empty,
        new(StringSanitizer: SanitizeFilePath));

    public static CliOptionContainer CliDelimiter => new(["--cli-delimiter"], typeof(string),
        "Delimiter for separating arrays specified on the CLI (one or more characters) (optional)",
        ",");

    public static CliOptionContainer CsvArrayDelimiter => new(["--csv-array-delimiter"], typeof(string),
        "Delimiter for separating any array specified within a CSV field (one or more characters) (optional)",
        ";");

    public static CliOptionContainer CsvFieldDelimiter => new(["--csv-field-delimiter"], typeof(char),
        "CSV field delimiter (exactly one character) (optional)",
        ",");
}