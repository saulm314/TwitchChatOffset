// This file is used by Code Analysis to maintain SuppressMessage
// attributes that are applied to this project.
// Project-level suppressions either have no target or are given
// a specific target and scoped to a namespace, type, member, etc.

using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage("Usage", "CA2211:Non-constant fields should not be visible", Justification = "This is a single-threaded application and non-constant fields are safe")]
[assembly: SuppressMessage("Style", "IDE0028:Simplify collection initialization", Justification = "It is actually more simplified to just call the constructor when we need a non-empty constructor for an empty collection", Scope = "member", Target = "~F:TwitchChatOffset.CommandLine.TcoCommand.Command")]
