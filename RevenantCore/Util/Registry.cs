using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace RevenantCore.Util;

/// <summary>
/// A finalized spec registry. Contains all type mappings populated during the registry phase.
/// </summary>
/// <param name="registry">The finalized tag to type map.</param>
/// <param name="processors">The finalized list of processors to apply specifically to deserializers.</param>
internal class SpecRegistry(FrozenDictionary<string, Type> registry, Action<DeserializerBuilder>[] processors) : ISpec
{
    public T PopulateOptions<T>(T builder) where T : BuilderSkeleton<T>
    {
        if (builder is DeserializerBuilder deserializer)
            foreach (Action<DeserializerBuilder> action in processors)
                action(deserializer);
        foreach (KeyValuePair<string, Type> item in registry)
            builder.WithTagMapping(item.Key, item.Value);
        return builder;
    }
}

/// <summary>
/// A builder object used to create the registry.
/// </summary>
public class SpecRegistryBuilder
{
    private readonly Dictionary<string, Type> registry = [];
    private readonly List<Action<DeserializerBuilder>> processors = [];

    /// <summary>
    /// Registers a new tag-to-type mapping.
    /// </summary>
    /// <param name="tag">The tag to map, without the "!" prefix.</param>
    /// <param name="type">The spec type to map. Must have no constructor arguments.</param>
    /// <returns>This builder object.</returns>
    /// <exception cref="ArgumentException">Thrown if the tag has already been registered.</exception>
    public SpecRegistryBuilder Register(string tag, Type type)
    {
        if (!registry.TryAdd("!" + tag, type))
            throw new ArgumentException("Duplicate tag name " + tag, nameof(tag));
        return this;
    }

    /// <summary>
    /// Sets the default type to interpret the static type as.
    /// This is most useful in situations where an abstract type is typically interpreted as one subclass, 
    /// but that may need to be overridden in some situations.
    /// </summary>
    /// <typeparam name="S">The parent type which should be interpreted as a different type.</typeparam>
    /// <typeparam name="D">The default type to interpret the static type as.</typeparam>
    /// <returns>The builder object.</returns>
    public SpecRegistryBuilder SetDefault<S, D>() where D : S
    {
        processors.Add(d => d.WithTypeMapping<S, D>());
        return this;
    }

    /// <summary>
    /// Builds and finalizes the registry.
    /// </summary>
    /// <returns>The finalized registry.</returns>
    public ISpec Build() => new SpecRegistry(registry.ToFrozenDictionary(), [..processors]);
}