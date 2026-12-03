using TwitchChatOffset.Options.Groups;
using System.Collections.Generic;
using System.IO;

namespace TwitchChatOffset.Options.Optimisations;

public class TransformManyCommonOptionsComparer : Comparer<TransformManyCommonOptions>
{
    public static readonly TransformManyCommonOptionsComparer Instance = new();

    public override int Compare(TransformManyCommonOptions? x, TransformManyCommonOptions? y)
    {
        int compare;
        string xInputPath = Path.Combine(x!.InputDir, x.InputFile);
        string yInputPath = Path.Combine(y!.InputDir, y.InputFile);
        compare = string.Compare(xInputPath, yInputPath);
        if (compare != 0)
            return compare;

        (long xStart, long xEnd, long xDelay) = x.TransformOptions;
        (long yStart, long yEnd, long yDelay) = y.TransformOptions;
        compare = xStart.CompareTo(yStart);
        if (compare != 0)
            return compare;

        compare = xEnd.CompareTo(yEnd);
        if (compare != 0)
            return compare;

        compare = xDelay.CompareTo(yDelay);
        if (compare != 0)
            return compare;

        compare = x.TransformOptions.Format.CompareTo(y.TransformOptions.Format);
        if (compare != 0)
            return compare;

        compare = x.TransformOptions.SubtitleOptions.GetHashCode().CompareTo(y.TransformOptions.SubtitleOptions.GetHashCode());
        if (compare != 0)
            return compare;

        string xOutputNoExt = Path.GetFileNameWithoutExtension(x.OutputFile);
        string yOutputNoExt = Path.GetFileNameWithoutExtension(y.OutputFile);
        int xRemaining = xOutputNoExt.GetHashCode() ^ x.OutputDir.GetHashCode() ^ x.Suffix.GetHashCode();
        int yRemaining = yOutputNoExt.GetHashCode() ^ y.OutputDir.GetHashCode() ^ y.Suffix.GetHashCode();
        compare = xRemaining.CompareTo(yRemaining);
        return compare;
    }
}