using System;
using System.Linq;
using System.Reflection;

namespace TwitchChatOffset.Parsing;

public readonly record struct SanitizerContainer<TUnsanitized, T> : ISanitizerContainer
{
    public SanitizerContainer(SanitizerFactory<TUnsanitized, T> factory, TypeData[] unsanitizedElementTypeDatas)
    {
        int elementCount = unsanitizedElementTypeDatas.Length;
        if (factory.PreElementSanitizers?.Length > elementCount || factory.PostElementSanitizers?.Length > elementCount)
            throw new InternalException("Internal error: element lengths do not match");
        PreSanitizer = factory.PreSanitizer ?? new();
        PostSanitizer = factory.PostSanitizer ?? new();
        PreElementSanitizers = new Sanitizer<string, string>[elementCount];
        Array.Fill(PreElementSanitizers, new());
        for (int i = 0; i < factory.PreElementSanitizers?.Length; i++)
            PreElementSanitizers[i] = factory.PreElementSanitizers[i];
        PostElementSanitizers = new ISanitizer[elementCount];
        for (int i = 0; i < elementCount; i++)
        {
            if (factory.PostElementSanitizers?.Length > i)
            {
                PostElementSanitizers[i] = factory.PostElementSanitizers[i];
                continue;
            }
            Type sanitizerType = typeof(Sanitizer<,>).MakeGenericType(unsanitizedElementTypeDatas[i].Type, unsanitizedElementTypeDatas[i].Type);
            ConstructorInfo[] sanitizerConstructors = [..sanitizerType.GetConstructors().Where(constructor => constructor.GetParameters().Length == 1)];
            if (sanitizerConstructors.Length > 1)
                throw new InternalException("Internal error: one Sanitizer<,> constructor with one parameter expected but found multiple");
            ISanitizer sanitizer = (ISanitizer)sanitizerConstructors[0].Invoke([null]);
            PostElementSanitizers[i] = sanitizer;
        }
    }

    public Sanitizer<string, string> PreSanitizer { get; }
    public Sanitizer<string, string>[] PreElementSanitizers { get; }
    public Sanitizer<TUnsanitized, T> PostSanitizer { get; }
    public ISanitizer[] PostElementSanitizers { get; }

    ISanitizer ISanitizerContainer.PostSanitizer => PostSanitizer;
}