namespace JsonSkim;

/// <summary>Includes a model or a closed root type even without a concrete parser call.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Assembly,
    AllowMultiple = true, Inherited = false)]
public sealed class JsonSkimSerializableAttribute : Attribute
{
    public JsonSkimSerializableAttribute() { }
    public JsonSkimSerializableAttribute(Type type) => Type = type;
    public Type? Type { get; }
}

/// <summary>Sets the name of the parser generated in this project's root namespace.</summary>
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class JsonSkimParserNameAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
