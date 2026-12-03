namespace JsonSlim;

/// <summary>Includes a model or a closed root type even without a concrete parser call.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Assembly,
    AllowMultiple = true, Inherited = false)]
public sealed class JsonSlimSerializableAttribute : Attribute
{
    /// <summary>Registers the annotated model.</summary>
    public JsonSlimSerializableAttribute() { }
    /// <summary>Registers a closed root type on the consuming assembly.</summary>
    public JsonSlimSerializableAttribute(Type type) => Type = type;
    /// <summary>Gets the explicitly registered root, or null when applied to the model itself.</summary>
    public Type? Type { get; }
}

/// <summary>Sets the name of the parser generated in this project's root namespace.</summary>
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class JsonSlimParserNameAttribute(string name) : Attribute
{
    /// <summary>Gets the generated parser class name.</summary>
    public string Name { get; } = name;
}
