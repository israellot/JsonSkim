namespace IsraelLot.SimdJson;

/// <summary>Generates a UTF-8 deserializer for the selected POCO on a static partial context.</summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class SimdJsonSerializableAttribute(Type type) : Attribute
{
    /// <summary>The root type materialized from JSON.</summary>
    public Type Type { get; } = type;

    /// <summary>Also generate ProjectFirst methods that stop once the requested fields are assigned.</summary>
    public bool GenerateFirstMatch { get; set; }
}
