using TwitchChatOffset.ConsoleUtils;
using TwitchChatOffset.Subtitles;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public static class Opts
{
    public static readonly CliOptionContainer<long> Start = new(["--start"],
        "Starting point in seconds before which to dismiss chat messages (optional)",
        0);

    public static readonly CliOptionContainer<long> End = new(["--end"],
        "Ending point in seconds after which to dismiss chat messages, or any negative number for no ending point (optional)",
        -1);

    public static readonly CliOptionContainer<long> Delay = new(["--delay"],
        "Delay in seconds to apply to all messages after cutting out unneeded messages (optional)",
        0);

    public static readonly CliOptionContainer<Format> Format = new(["--format", "--formatting", "-f"],
        "Format for the output file (optional)",
        TwitchChatOffset.Format.Json);

    public static readonly CliOptionContainer<AnchorPoint> SubPosition = new(["--sub-position"],
        "[YTT|ASS] Position on the screen for subtitles (optional)",
        AnchorPoint.TopLeft);

    public static readonly CliOptionContainer<long> SubMaxMessages = new(["--sub-max-messages"],
        "[YTT|ASS] Maximum number of messages to display at once for subtitles (must be at least 1) (optional)",
        4);

    public static readonly CliOptionContainer<long> SubMaxCharsPerLine = new(["--sub-max-chars-per-line", "--sub-max-chars"],
        "[YTT|ASS] Maximum number of characters to display in a single subtitle line before it wraps to a New line (optional)",
        40);

    public static readonly CliOptionContainer<double> SubScale = new(["--sub-scale"],
        "[YTT] YTT subtitle size (e.g. 0, 0.5, 1.5, etc.) (must be at least 0) (YTT only) (optional)",
        0.0);

    public static readonly CliOptionContainer<long> SubFontSize = new(["--sub-font-size"],
        "[ASS] ASS subtitle font size (e.g. 18, 15, 25, etc.) (must be a positive integer) (ASS only) (optional)",
        18);

    public static readonly CliOptionContainer<Shadow> SubShadow = new(["--sub-shadow"],
        "[YTT] YTT Shadow type (or none) for subtitles (YTT only) (optional)",
        Shadow.Glow);

    public static readonly CliOptionContainer<bool> SubOutlineDisable = new(["--sub-outline-disable"],
        "[ASS] Disable outline for ASS subtitles (ASS only) (optional)",
        false);

    public static readonly CliOptionContainer<long> SubWindowOpacity = new(["--sub-window-opacity"],
        "[YTT|ASS] Window opacity for subtitles (the text box containing the subtitles), ranging from 0 (fully transparent) to 255 (fully opaque) (optional)",
        0);

    public static readonly CliOptionContainer<long> SubBackgroundOpacity = new(["--sub-background-opacity", "--sub-bg-opacity"],
        "[YTT] Background opacity for YTT subtitles (the text only, not the entire text box), ranging from 0 (fully transparent) to 254 (fully opaque) (YTT only) (optional)",
        0);

    public static readonly CliOptionContainer<bool> SubBackgroundEnable = new(["--sub-background-enable", "--sub-bg-enable"],
        "[ASS] Enable black opaque background for ASS subtitles (the text only, not the entire text box, overrides sub-window-opacity to 0) (ASS only) (optional)",
        false);

    public static readonly CliOptionContainer<string> SubTextColor = new(["--sub-text-color"],
        "[YTT|ASS] Text color for subtitles, (e.g. \"white\", \"#B0B0B0\", etc.) (optional)",
        "white");

    public static readonly CliOptionContainer<string> SubShadowColor = new(["--sub-shadow-color"],
        "[YTT|ASS] Shadow color for subtitles, (e.g. \"black\", \"#B0B0B0\", etc.) (optional)",
        "black");

    public static readonly CliOptionContainer<string> SubBackgroundColor = new(["--sub-background-color", "--sub-bg-color"],
        "[YTT] Background color for YTT subtitles, (e.g. \"black\", \"#B0B0B0\", etc.) (YTT only) (optional)",
        "black");

    public static readonly CliOptionContainer<long> SubColorSeed = new(["--sub-color-seed"],
        "[YTT|ASS] Seed for generating deterministic colors for users with no specified color (positive or negative integer) (optional)",
        0);

    public static readonly CliOptionContainer<string> InputFile = new(["--input-file"],
        "Input file (optional)",
        string.Empty);

    public static readonly CliOptionContainer<string> InputDir = new(["--input-directory", "--input-dir", "--input", "-i"],
        "Input directory (optional)",
        ".");

    public static readonly CliOptionContainer<string> OutputFile = new(["--output-file"],
        "Output file (optional)",
        string.Empty);

    public static readonly CliOptionContainer<string> OutputDir = new(["--output-directory", "--output-dir", "--output", "-o"],
        "Output directory (will create if doesn't exist) (optional)",
        ".");

    public static readonly CliOptionContainer<string> Suffix = new(["--suffix"],
        "Suffix override for output file, e.g. \".json\", \".ytt\", \"-transformed.json\", etc., or \"/auto\" for no suffix override (optional)",
        "/auto");

    public static readonly CliOptionContainer<bool> Quiet = new(["--quiet", "-q"],
        "Do not print a message for intermediate steps such as individual files being written (optional)",
        false);

    public static readonly CliOptionContainer<bool> Suppress = new(["--suppress", "-Q"],
        "Suppress warnings and errors (except essential) (optional)",
        false);

    public static readonly CliOptionContainer<string> SearchPattern = new(["--search-pattern", "--pattern"],
        "Filter which files to transform by name; may contain wildcards '*' (zero or more characters) and '?' (exactly one character) (optional)",
        "*.json");

    public static readonly CliOptionContainer<CliResponse> Response = new(["--response"],
        "Set automatic response to any prompts (optional)",
        CliResponse.Manual);

    public static readonly CliOptionContainer<CliMultiResponse> MultiResponse = new(["--response"],
        "Set automatic response to any prompts (optional)",
        CliMultiResponse.Manual);

    public static readonly CliOptionContainer<string> CsvPath = new(["--csv-path", "--csv"],
        "CSV path to specify options for multiple outputs per input (optional)",
        string.Empty);

    public static readonly CliOptionContainer<string> CliDelimiter = new(["--cli-delimiter"],
        "Delimiter for separating arrays specified on the CLI (one or more characters) (optional)",
        ",");

    public static readonly CliOptionContainer<string> CsvArrayDelimiter = new(["--csv-array-delimiter"],
        "Delimiter for separating any array specified within a CSV field (one or more characters) (optional)",
        ";");

    public static readonly CliOptionContainer<char> CsvFieldDelimiter = new(["--csv-field-delimiter"],
        "CSV field delimiter (exactly one character) (optional)",
        ',');
}