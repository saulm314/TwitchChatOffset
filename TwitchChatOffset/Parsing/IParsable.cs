using System;

namespace TwitchChatOffset.Parsing;

// parse flow:
// element: non-empty string (unless default is empty) -sanitize-> string (possibly empty but not null) -parse-> unsanitized object? -sanitize-> object?
// array: " -sanitize-> " -element-flow-for-each-element-> unsanitized Array? -sanitize-> object?
public interface IParsable
{
    TypeData UnsanitizedTypeData { get; } // possibly array; after parsing but before sanitization
    TypeData[] UnsanitizedElementUnsanitizedTypeDatas { get; } // not arrays, if more than one then these denote tuple sub-types
    Type[] UnsanitizedElementTypes { get; } // element types after elements have been parsed and sanitized, but before the whole array has been sanitized
    Type Type { get; }
    Type? ElementType { get; }
    string UnparsedDefaultValue { get; }
    string[] UnparsedDefaultElements { get; }
    string DefaultDelimiter { get; } // to be used if parsing default value
    object? DefaultValue { get; }
    ISanitizerContainer SanitizerContainer { get; }
}