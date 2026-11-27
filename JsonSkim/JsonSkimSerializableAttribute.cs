namespace JsonSkim;

/// <summary>Generate a validating UTF-8 decoder for the specified root type on a static partial context.</summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class JsonSkimSerializableAttribute(Type type) : Attribute
{
    public Type Type { get; } = type;
}
