using System;
using System.CommandLine;
using System.Reflection;

namespace TwitchChatOffset.Options;

public class CliOptionContainer<T> : OptionContainer<T>, ICliOptionContainer where T : notnull
{
    public CliOptionContainer(string[] aliases, string description, T defaultValue, Type? customHelpNameType = null) : base(aliases, defaultValue)
    {
        Option = new(aliases[0], aliases)
        {
            Description = description,
            DefaultValueFactory = _ => defaultValue
        };
        if (customHelpNameType != null)
        {
            Type dummyOptionType = typeof(Option<>).MakeGenericType(customHelpNameType);
            ConstructorInfo dummyOptionConstructor = dummyOptionType.GetConstructor([typeof(string), typeof(string[])])!;
            Option dummyOption = (Option)dummyOptionConstructor.Invoke([aliases[0], aliases]);
            Option.HelpName = dummyOption.HelpName;
        }
    }

    public Option<T> Option { get; }
    Option ICliOptionContainer.Option => Option;
}