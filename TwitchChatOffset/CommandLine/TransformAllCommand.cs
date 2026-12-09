using TwitchChatOffset.ConsoleUtils;
using TwitchChatOffset.Csv;
using TwitchChatOffset.Options;
using TwitchChatOffset.Options.Groups;
using TwitchChatOffset.Options.Optimisations;
using System;
using System.Collections.Generic;
using System.CommandLine;
using System.IO;
using System.Linq;

namespace TwitchChatOffset.CommandLine;

public static class TransformAllCommand
{
    public static readonly Command Command = new("transform-all", "Transform all files in a directory whose name matches a search pattern");

    static TransformAllCommand()
    {
        Command.AddOptions<TransformAllCliOptions>();
        Command.SetAction(Execute);
    }

    private static void Execute(ParseResult parseResult)
    {
        TransformAllCliOptions cliOptions = parseResult.ParseOptions<TransformAllCliOptions>();
        Verbose = cliOptions.Verbose;
        Quiet = cliOptions.Quiet;
        Suppress = cliOptions.Suppress;
        cliOptions.PrintVerbose("CLI Options:");

        TransformAllCommonOptions[] csvOptions;
        if (cliOptions.CsvPath != string.Empty)
        {
            PrintLine("Reading CSV data...");
            Indent++;
            csvOptions = [..CsvSerialization<TransformAllCommonOptions>.Deserialize(cliOptions.CsvPath, cliOptions.CsvFieldDelimiter, cliOptions.CommonOptions)];
            Indent--;
            csvOptions.PrintVerbose("CSV Options:");

            PrintLine("Sorting CSV data...");
            Array.Sort(csvOptions, TransformAllCommonOptionsComparer.Instance);
        }
        else
            csvOptions = [cliOptions.CommonOptions];

        HashSet<InputDirAndPath> inputDirAndPaths = [];
        HashSet<InputDirAndSearchPattern> inputDirAndSearchPatterns = [];
        foreach (TransformAllCommonOptions options in csvOptions)
        {
            InputDirAndSearchPattern inputDirAndSearchPattern = new(options.InputDir, options.SearchPattern);
            if (inputDirAndSearchPatterns.Contains(inputDirAndSearchPattern))
                continue;
            inputDirAndSearchPatterns.Add(inputDirAndSearchPattern);
            string[] inputPaths_ = Directory.GetFiles(options.InputDir, options.SearchPattern);
            foreach (string inputPath_ in inputPaths_)
                inputDirAndPaths.Add(new(options.InputDir, inputPath_));
        }
        PrintEnumerable(inputDirAndPaths.Select(inputDirAndPath => inputDirAndPath.InputPath), "Input files found");

        PrintLine("Writing files...");
        Indent++;
        TransformAllData data = new();
        foreach (InputDirAndPath inputDirAndPath in inputDirAndPaths)
        {
            string inputPath = inputDirAndPath.InputPath;
            int i = 0;
            foreach (TransformAllCommonOptions options in csvOptions)
            {
                if (inputDirAndPath.InputDir != options.InputDir)
                    continue;

                options.PrintVerbose($"CSV Option {++i}:", i);
                // detect optimisation based on the previous transform and skip if file can be skipped altogether
                Optimisation optimisation = BulkTransform.GetOptimisation(data.InputPath, data.CommonOptions, inputPath, options);
                if (optimisation >= Optimisation.SameInputFile && data.SkipFile)
                    continue;
                data.SkipFile = false;
                optimisation = optimisation <= data.MaxOptimisation ? optimisation : data.MaxOptimisation;
                if (optimisation == Optimisation.Same)
                    continue;

                // validate the input and output files and skip to the next file if invalid
                string inputFileName = Path.GetFileName(inputPath);
                string inputFileNameNoExt = Path.GetFileNameWithoutExtension(inputPath);
                string outputFileName = options.Suffix == "/auto" ? inputFileName : inputFileNameNoExt + options.Suffix;
                string outputPath = Path.Combine(options.OutputDir, outputFileName);
                Response? response = ResponseUtils.ValidateInputOutput(ref inputPath, ref outputPath, ref data.Response, cliOptions.Response);
                if (response == null)
                    return;
                if (response == Response.No)
                    continue;
                
                // carry out transformation (with appropriate optimisation), but skip to the next file if an error occurs
                // if there is an optimisation, then skip calculating the value and instead use the previously calculated value from the data variable
                // if there isn't an optimisation, then calculate the value and put it into the data variable, so that the next file can use it if needed
                // the CSV data is sorted in such a way that rows that are optimisable are placed next to each other,
                //   thus only the file directly previous to this one is relevant
                //   (or the one before that if there was an error, but that data will still be there)
                // if in the previous transformation there was an error,
                //   then data.MaxOptimisation is set up so that the step with the error doesn't get optimised away in the next iteration
                PrintLine(outputPath);
                _ = Directory.CreateDirectory(options.OutputDir);
                data.CommonOptions = options;
                data.InputPath = inputPath;
                if (optimisation < Optimisation.SameInputFile)
                {
                    string input = File.ReadAllText(inputPath);
                    if (!BulkTransform.TryGetSortedOriginalCommentsAndJson(data, input, inputPath))
                        continue;
                }
                if (optimisation < Optimisation.SameOffset)
                    if (!BulkTransform.TryApplyOffset(data, options.TransformOptions, inputPath, outputPath))
                        continue;
                if (optimisation < Optimisation.SameFormatSameSerializationOptions)
                    if (!BulkTransform.TrySerialize(data, options.TransformOptions, inputPath, outputPath))
                        continue;
                data.MaxOptimisation = Optimisation.Same;
                File.WriteAllText(outputPath, data.Output);
            }
        }
        Indent--;
    }
}