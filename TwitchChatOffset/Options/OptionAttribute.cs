using System;

namespace TwitchChatOffset.Options;

[AttributeUsage(AttributeTargets.Field)]
public class OptionAttribute(string fieldName) : Attribute
{
    public readonly OptionContainer OptionContainer = (OptionContainer)typeof(Groups.Opts).GetProperty(fieldName)!.GetMethod!.Invoke(null, [])!;
}