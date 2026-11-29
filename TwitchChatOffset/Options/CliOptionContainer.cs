using System.CommandLine;

namespace TwitchChatOffset.Options;

public class CliOptionContainer<T> : OptionContainer<T>, ICliOptionContainer where T : notnull
{
    public CliOptionContainer(string[] aliases, string description, T defaultValue) : base(aliases, defaultValue)
    {
        Option = new(aliases[0], aliases)
        {
            Description = description,
            DefaultValueFactory = _ => defaultValue
        };
    }

    public Option<T> Option { get; }
    Option ICliOptionContainer.Option => Option;
}