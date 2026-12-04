using System;
using System.ComponentModel;

namespace TwitchChatOffset.Parsing;

public readonly record struct TypeData(Type Type, TypeConverter Converter);