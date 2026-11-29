using System;
using System.CommandLine;
using System.ComponentModel;
using System.Reflection;

namespace TwitchChatOffset.Options;

public class FieldData
{
    public FieldData(Type plicitType, OptionAttribute attribute)
    {   
        Attribute = attribute;
        PlicitType = plicitType;
        Type = PlicitType.GenericTypeArguments[0];
        ElementType = Type;
        if (ElementType.IsArray)
            ElementType = ElementType.GetElementType()!;
        ElementConverter = TypeDescriptor.GetConverter(ElementType);
        PlicitConstructor = plicitType.GetConstructor([Type, typeof(bool)])!;
        if (attribute.OptionContainer is ICliOptionContainer cliOptionContainer)
            _parseResultGetValueMethod = ParseResultGetValueMethodDefinition.MakeGenericMethod(cliOptionContainer.Option.ValueType);
    }

    public readonly OptionAttribute Attribute;
    public readonly ConstructorInfo PlicitConstructor;
    public readonly Type PlicitType;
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

    public IPlicit GetValue(ParseResult parseResult, string? cliDelimiter)
    {
        ICliOptionContainer optionContainer = (ICliOptionContainer)Attribute.OptionContainer;
        object rawValue = GetCliOptionValue(parseResult, optionContainer.Option);
        if (Type.IsArray)
            rawValue = Parser.ParseArray((string)rawValue, cliDelimiter!, ElementType, ElementConverter, (string)Attribute.OptionContainer.DefaultValue);
        bool @explicit = !parseResult.GetResult(optionContainer.Option)!.Implicit;
        return CreatePlicit(rawValue, @explicit);
    }

    public IPlicit CreatePlicit(object rawValue, bool @explicit) => (IPlicit)PlicitConstructor.Invoke([rawValue, @explicit]);
    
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