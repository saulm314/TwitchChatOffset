using System;

namespace TwitchChatOffset.Options;

[AttributeUsage(AttributeTargets.Field)]
public class OptionAttribute(string fieldName) : Attribute
{
    public readonly IOptionContainer OptionContainer = (IOptionContainer)typeof(Groups.Opts).GetProperty(fieldName)!.GetMethod!.Invoke(null, [])!;
}