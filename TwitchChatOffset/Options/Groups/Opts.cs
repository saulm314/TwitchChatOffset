using TwitchChatOffset.CommandLine;
using TwitchChatOffset.ConsoleUtils;
using TwitchChatOffset.Parsing;
using TwitchChatOffset.Subtitles;
using System;
using System.Drawing;
using System.IO;
using YTSubConverter.Shared;

namespace TwitchChatOffset.Options.Groups;

public static class Opts
{
    public static CliOptionContainer<long> Start => new(["--start"],
        "Starting point in seconds before which to dismiss chat messages",
        "0",
        new(PostSanitizer: new(num => Validate(num, num => num >= 0, $"{num} must be at least 0 "))));

    public static CliOptionContainer<long> End => new(["--end"],
        "Ending point in seconds after which to dismiss chat messages, or any negative number for no ending point",
        "-1");

    public static CliOptionContainer<long> Delay => new(["--delay"],
        "Delay in seconds to apply to all messages after cutting out unneeded messages",
        "0",
        new(PostSanitizer: new(num => Validate(num, num => num >= 0, $"{num} must be at least 0"))));

    public static CliOptionContainer<Format> Format => new(["--format", "--formatting", "-f"],
        "Format for the output file",
        "json");

    public static CliOptionContainer<AnchorPoint[]> SubPosition => new(["--sub-position"],
        "[YTT|ASS] Position on the screen for subtitles",
        "top-left");

    public static CliOptionContainer<int[]> SubMaxMessages => new(["--sub-max-messages"],
        "[YTT|ASS] Maximum number of messages to display at once for subtitles (must be at least 1)",
        "4",
        new(PostElementSanitizers: [new Sanitizer<int, int>(num => Validate(num, num => num >= 1, $"{num} must be at least 1"))]));

    public static CliOptionContainer<int[]> SubMaxCharsPerLine => new(["--sub-max-chars-per-line", "--sub-max-chars"],
        "[YTT|ASS] Maximum number of characters to display in a single subtitle line before it wraps to a New line",
        "40",
        new(PostElementSanitizers: [new Sanitizer<int, int>(num => Validate(num, num => num >= 6, $"{num} must be at least 6"))]));

    public static CliOptionContainer<float[]> SubScale => new(["--sub-scale"],
        "[YTT] YTT subtitle size (e.g. 0, 0.5, 1.5, etc.) (must be at least 0) (YTT only)",
        "0",
        new(PostElementSanitizers: [new Sanitizer<float, float>(num => Validate(num, num => num >= 0f, $"{num} must be at least 0"))]));

    public static CliOptionContainer<float[]> SubFontSize => new(["--sub-font-size"],
        "[ASS] ASS subtitle font size (e.g. 18, 15, 25.3, etc.) (ASS only)",
        "18",
        new(PostElementSanitizers: [new Sanitizer<int, int>(num => Validate(num, num => num >= 1, $"{num} must be at least 1"))]));

    public static CliOptionContainer<ShadowType?[]> SubShadow => new(["--sub-shadow"],
        "[YTT] YTT Shadow type (or none) for subtitles (YTT only)",
        "glow",
        new(PostElementSanitizers: [new Sanitizer<Shadow, ShadowType?>(shadow => new(shadow.Convert()))]));

    public static CliOptionContainer<bool[]> SubOutlineDisable => new(["--sub-outline-disable"],
        "[ASS] Disable outline for ASS subtitles (ASS only)",
        "false");

    public static CliOptionContainer<byte[]> SubWindowOpacity => new(["--sub-window-opacity"],
        "[YTT|ASS] Window opacity for subtitles (the text box containing the subtitles), ranging from 0 (fully transparent) to 255 (fully opaque)",
        "0");

    public static CliOptionContainer<byte[]> SubBackgroundOpacity => new(["--sub-background-opacity", "--sub-bg-opacity"],
        "[YTT] Background opacity for YTT subtitles (the text only, not the entire text box), ranging from 0 (fully transparent) to 254 (fully opaque) (YTT only)",
        "0");

    public static CliOptionContainer<bool[]> SubBackgroundEnable => new(["--sub-background-enable", "--sub-bg-enable"],
        "[ASS] Enable black opaque background for ASS subtitles (the text only, not the entire text box, overrides sub-window-opacity to 0) (ASS only)",
        "false");

    public static CliOptionContainer<Color[]> SubTextColor => new(["--sub-text-color"],
        "[YTT|ASS] Text color for subtitles, (e.g. \"white\", \"#B0B0B0\", etc.)",
        "white");

    public static CliOptionContainer<Color[]> SubShadowColor => new(["--sub-shadow-color"],
        "[YTT|ASS] Shadow color for subtitles, (e.g. \"black\", \"#B0B0B0\", etc.)",
        "black");

    public static CliOptionContainer<Color[]> SubBackgroundColor => new(["--sub-background-color", "--sub-bg-color"],
        "[YTT] Background color for YTT subtitles, (e.g. \"black\", \"#B0B0B0\", etc.) (YTT only)",
        "black");

    public static CliOptionContainer<int[]> SubColorSeed => new(["--sub-color-seed"],
        "[YTT|ASS] Seed for generating deterministic colors for users with no specified color (positive or negative integer)",
        "0");

    public static CliOptionContainer<bool[]> SubDisable => new(["--sub-disable"],
        "[YTT|ASS] Disable subtitles (useful if combined with --sub-split); specify array of true/false values",
        "false");

    public static CliOptionContainer<(long, TimeStampType, Continuity)[], Split[]> SubSplit => new(["--sub-split"],
        "[YTT|ASS] Array of timestamps at which to split subtitles (or negative number to never split), specified as a number then timestamp type ('a' for absolute (default), 'r' for relative) then start type ('c' for continuous (default), 'r' for reset), e.g. \"100,a,r,250,a,c,100,r,c\", e.g. \"100,,,200,,,300\"",
        "-1",
        new(PreElementSanitizers: [new(), new(SanitizeTimeStampType), new(SanitizeContinuity)], PostSanitizer: new(SanitizeSubSplit)),
        "sub-split,a|r,c|r..",
        null,
        "-1", "a", "c");

    public static CliOptionContainer<string> InputFile => new(["--input-file"],
        "Input file",
        string.Empty,
        new(PreSanitizer: new(SanitizeFilePath)));

    public static CliOptionContainer<string> InputDir => new(["--input-directory", "--input-dir", "--input", "-i"],
        "Input directory",
        ".",
        new(PreSanitizer: new(SanitizeFilePath)));

    public static CliOptionContainer<string> OutputFile => new(["--output-file"],
        "Output file",
        string.Empty,
        new(PreSanitizer: new(SanitizeFilePath)));

    public static CliOptionContainer<string> OutputDir => new(["--output-directory", "--output-dir", "--output", "-o"],
        "Output directory (will create if doesn't exist)",
        ".",
        new(PreSanitizer: new(SanitizeFilePath)));

    public static CliOptionContainer<string> Suffix => new(["--suffix"],
        "Suffix override for output file, e.g. \".json\", \".ytt\", \"-transformed.json\", etc., or \"/auto\" for no suffix override",
        "/auto");

    public static CliOptionContainer<bool> Verbose => new(["--verbose", "-v"],
        "Print extra messages to help debug (requires user input to confirm if 50 or more transforms are done)",
        "false");

    public static CliOptionContainer<bool> Quiet => new(["--quiet", "-q"],
        "Do not print a message for intermediate steps such as individual files being written",
        "false");

    public static CliOptionContainer<bool> Suppress => new(["--suppress", "-Q"],
        "Suppress warnings and errors (except essential)",
        "false");

    public static CliOptionContainer<string> SearchPattern => new(["--search-pattern", "--pattern"],
        "Filter which files to transform by name; may contain wildcards '*' (zero or more characters) and '?' (exactly one character)",
        "*.json");

    public static CliOptionContainer<CliResponse> Response => new(["--response"],
        "Set automatic response to any prompts",
        "manual");

    public static CliOptionContainer<CliMultiResponse> MultiResponse => new(["--response"],
        "Set automatic response to any prompts",
        "manual");

    public static CliOptionContainer<string> CsvPath => new(["--csv-path", "--csv"],
        "CSV path to specify options for multiple outputs per input",
        string.Empty,
        new(PreSanitizer: new(SanitizeFilePath)));

    public static CliOptionContainer<string> CliDelimiter => new(["--cli-delimiter"],
        "Delimiter for separating arrays specified on the CLI (one or more characters)",
        ",");

    public static CliOptionContainer<string> CsvArrayDelimiter => new(["--csv-array-delimiter"],
        "Delimiter for separating any array specified within a CSV field (one or more characters)",
        ";");

    public static CliOptionContainer<char> CsvFieldDelimiter => new(["--csv-field-delimiter"],
        "CSV field delimiter (exactly one character)",
        ",");

    private static Wrap<T>? Validate<T>(T value, Predicate<T> predicate, string error)
    {
        if (!predicate(value))
        {
            PrintError(error, IndentNext);
            return null;
        }
        return new(value);
    }

    private static Wrap<Split[]>? SanitizeSubSplit((long, TimeStampType, Continuity)[] splits)
    {
        Split[] absoluteSplits = new Split[splits.Length];
        for (int i = 0; i < splits.Length; i++)
        {
            if (i == 0 || splits[i].Item2 == TimeStampType.Absolute)
            {
                absoluteSplits[i] = new(splits[i].Item1, splits[i].Item3);
                continue;
            }
            absoluteSplits[i] = new(absoluteSplits[i - 1].Offset + splits[i].Item1, splits[i].Item3);
        }
        return ValidateSubSplit(absoluteSplits);
    }

    private static Wrap<Split[]>? ValidateSubSplit(Split[] splits)
    {
        for (int i = 0; i < splits.Length; i++)
        {
            if (i > 0 && splits[i].Offset <= splits[i - 1].Offset)
            {
                PrintError("sub-split splits are not in increasing order", IndentNext);
                return null;
            }
            if (i < splits.Length - 1 && splits[i].Offset < 0)
            {
                PrintError("sub-split non-final negative split detected", IndentNext);
                return null;
            }
        }
        return new(splits);
    }

    private static Wrap<string>? SanitizeFilePath(string path)
    {
        if (path == string.Empty)
            return new(string.Empty);
        return new(Path.GetRelativePath(".", path));
    }

    private static Wrap<string>? SanitizeTimeStampType(string input) => input.ToLower() switch
    {
        "a" => new("absolute"),
        "r" => new("relative"),
        _ => null
    };

    private static Wrap<string>? SanitizeContinuity(string input) => input.ToLower() switch
    {
        "c" => new("continuous"),
        "r" => new("reset"),
        _ => null
    };
}