using System;
using System.CommandLine;
using System.ComponentModel;
using System.Reflection;

namespace TwitchChatOffset.Options;

public class FieldData
{
    public FieldData(Type type, OptionAttribute attribute)
    {   
        Attribute = attribute;
        Type = type;
        ElementType = Type;
        if (ElementType.IsArray)
            ElementType = ElementType.GetElementType()!;
        ElementConverter = TypeDescriptor.GetConverter(ElementType);
        if (attribute.OptionContainer is ICliOptionContainer cliOptionContainer)
            _parseResultGetValueMethod = ParseResultGetValueMethodDefinition.MakeGenericMethod(cliOptionContainer.Option.ValueType);
    }

    public readonly OptionAttribute Attribute;
    public readonly Type Type; // possibly array
    public readonly Type ElementType; // not array
    public readonly TypeConverter ElementConverter;

    public void LinkToOptionContainer()
    {
        if (Attribute.OptionContainer.FieldData != null && Attribute.OptionContainer.FieldData != this)
            throw new InternalException($"Internal error: multiple fieldDatas point to option with alias {Attribute.OptionContainer.StrippedAliases[0]}");
        Attribute.OptionContainer.FieldData = this;
    }

    public void UnlinkFromOptionContainer() => Attribute.OptionContainer.FieldData = null;

    public object GetValue(ParseResult parseResult, string? cliDelimiter)
    {
        ICliOptionContainer optionContainer = (ICliOptionContainer)Attribute.OptionContainer;
        object value = GetCliOptionValue(parseResult, optionContainer.Option);
        if (Type.IsArray)
            value = Parser.ParseArray((string)value, cliDelimiter!, ElementType, ElementConverter, (string)Attribute.OptionContainer.DefaultValue);
        return value;
    }

    public T GetValue<T>(ParseResult parseResult, string? cliDelimiter) => (T)GetValue(parseResult, cliDelimiter);
    
    static FieldData()
    {
        MethodInfo[] parseResultMethods = typeof(ParseResult).GetMethods(BindingFlags.Instance | BindingFlags.Public);
        ParseResultGetValueMethodDefinition = Array.Find(parseResultMethods, IsGetValueOptionMethod)!;

        static bool IsGetValueOptionMethod(MethodInfo method)
        {
            if (method.Name != nameof(ParseResult.GetValue))
                return false;
            MethodInfo genericMethod = method.MakeGenericMethod(typeof(long));
            ParameterInfo[] parameters = genericMethod.GetParameters();
            if (parameters.Length != 1)
                return false;
            if (parameters[0].ParameterType != typeof(Option<long>))
                return false;
            return true;
        }
    }

    public static readonly MethodInfo ParseResultGetValueMethodDefinition;

    private readonly MethodInfo? _parseResultGetValueMethod;

    private object GetCliOptionValue(ParseResult parseResult, Option option) => _parseResultGetValueMethod!.Invoke(parseResult, [option])!;
}