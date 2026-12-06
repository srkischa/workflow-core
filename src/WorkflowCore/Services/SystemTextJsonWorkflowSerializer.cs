using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using WorkflowCore.Interface;

namespace WorkflowCore.Services
{
    /// <summary>
    /// The default Workflow Core serializer, implemented with <see cref="JsonSerializer"/>.
    /// Object-typed and abstract values include type metadata so workflow state can be restored.
    /// </summary>
    public sealed class SystemTextJsonWorkflowSerializer : IWorkflowSerializer
    {
        private readonly JsonSerializerOptions _options;

        public SystemTextJsonWorkflowSerializer()
            : this(null)
        {
        }

        public SystemTextJsonWorkflowSerializer(JsonSerializerOptions options)
        {
            _options = options == null
                ? new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                : new JsonSerializerOptions(options);

            // Workflow definitions and persisted payloads have historically used
            // enum names, so keep that wire format with the System.Text.Json default.
            if (!_options.Converters.Any(x => x is JsonStringEnumConverter))
                _options.Converters.Add(new JsonStringEnumConverter());

            if (!_options.Converters.Any(x => x.CanConvert(typeof(object))))
                _options.Converters.Insert(0, new WorkflowObjectJsonConverter());

            if (!_options.Converters.Any(x => x is WorkflowPolymorphicJsonConverterFactory))
                _options.Converters.Add(new WorkflowPolymorphicJsonConverterFactory());

            if (!_options.Converters.Any(x => x.CanConvert(typeof(ExpandoObject))))
                _options.Converters.Add(new ExpandoObjectJsonConverter());
        }

        public string Serialize<T>(T? value) => Serialize(value, typeof(T));

        public string Serialize(object? value, Type inputType)
        {
            if (inputType == null)
                throw new ArgumentNullException(nameof(inputType));

            if (value == null || !NeedsTypeMetadata(inputType))
                return JsonSerializer.Serialize(value, inputType, _options);

            return SerializeWithTypeMetadata(value, _options);
        }

        public T? Deserialize<T>(string? serialized) => (T?)Deserialize(serialized, typeof(T));

        public object? Deserialize(string? serialized, Type targetType)
        {
            if (targetType == null)
                throw new ArgumentNullException(nameof(targetType));

            if (string.IsNullOrWhiteSpace(serialized))
                return null;

            using (var document = JsonDocument.Parse(serialized))
            {
                var root = document.RootElement;
                if (TryGetTypeMetadata(root, targetType, out var actualType, out var value))
                {
                    if (value.HasValue)
                        return JsonSerializer.Deserialize(value.Value.GetRawText(), actualType, _options);

                    return JsonSerializer.Deserialize(root.GetRawText(), actualType, _options);
                }
            }

            return JsonSerializer.Deserialize(serialized, targetType, _options);
        }

        private static bool NeedsTypeMetadata(Type type) =>
            type == typeof(object) || type.IsAbstract || type.IsInterface;

        private static string SerializeWithTypeMetadata(object value, JsonSerializerOptions options)
        {
            using (var buffer = new System.IO.MemoryStream())
            {
                using (var writer = new Utf8JsonWriter(buffer))
                {
                    SerializeWithTypeMetadata(value, options, writer);
                }

                return Encoding.UTF8.GetString(buffer.ToArray());
            }
        }

        private static void SerializeWithTypeMetadata(object value, JsonSerializerOptions options, Utf8JsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WriteString("$type", value.GetType().AssemblyQualifiedName);
            writer.WritePropertyName("$value");
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
            writer.WriteEndObject();
        }

        private static bool TryGetTypeMetadata(
            JsonElement root,
            Type targetType,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Type? actualType,
            out JsonElement? value)
        {
            actualType = null;
            value = null;

            if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("$type", out var typeElement))
                return false;

            if (typeElement.ValueKind != JsonValueKind.String)
                return false;

            var typeName = typeElement.GetString();
            actualType = Type.GetType(typeName, throwOnError: false);
            if (actualType == null)
                throw new JsonException($"The serialized type '{typeName}' could not be resolved.");

            if (targetType != typeof(object) && !targetType.IsAssignableFrom(actualType))
                throw new JsonException($"The serialized type '{actualType}' is not assignable to '{targetType}'.");

            if (root.TryGetProperty("$value", out var valueElement))
            {
                value = valueElement;
                return true;
            }

            // Read the array metadata shape produced by older Newtonsoft.Json payloads.
            if (root.TryGetProperty("$values", out var valuesElement))
            {
                value = valuesElement;
                return true;
            }

            return true;
        }

        private sealed class WorkflowObjectJsonConverter : JsonConverter<object>
        {
            public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                using (var document = JsonDocument.ParseValue(ref reader))
                {
                    var root = document.RootElement;
                    if (root.ValueKind == JsonValueKind.Null)
                        return null;

                    if (TryGetTypeMetadata(root, typeof(object), out var actualType, out var value))
                    {
                        if (value.HasValue)
                            return JsonSerializer.Deserialize(value.Value.GetRawText(), actualType, options);

                        return JsonSerializer.Deserialize(root.GetRawText(), actualType, options);
                    }

                    return ReadUntyped(root, options);
                }
            }

            public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
            {
                if (value == null)
                {
                    writer.WriteNullValue();
                    return;
                }

                writer.WriteStartObject();
                writer.WriteString("$type", value.GetType().AssemblyQualifiedName);
                writer.WritePropertyName("$value");
                JsonSerializer.Serialize(writer, value, value.GetType(), options);
                writer.WriteEndObject();
            }
        }

        private sealed class WorkflowPolymorphicJsonConverterFactory : JsonConverterFactory
        {
            public override bool CanConvert(Type typeToConvert) =>
                typeToConvert != typeof(object) && (typeToConvert.IsAbstract || typeToConvert.IsInterface);

            public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
            {
                var converterType = typeof(WorkflowPolymorphicJsonConverter<>).MakeGenericType(typeToConvert);
                return (JsonConverter)Activator.CreateInstance(converterType, nonPublic: true);
            }
        }

        private sealed class WorkflowPolymorphicJsonConverter<T> : JsonConverter<T>
        {
            public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                using (var document = JsonDocument.ParseValue(ref reader))
                {
                    if (!TryGetTypeMetadata(document.RootElement, typeToConvert, out var actualType, out var value))
                    {
                        actualType = GetDefaultCollectionType(typeToConvert);
                        if (actualType == null)
                            throw new JsonException($"Polymorphic values of type '{typeToConvert}' require '$type' metadata.");
                        return (T)JsonSerializer.Deserialize(document.RootElement.GetRawText(), actualType, options);
                    }

                    var json = value.HasValue ? value.Value.GetRawText() : document.RootElement.GetRawText();
                    return (T)JsonSerializer.Deserialize(json, actualType, options);
                }
            }

            public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
            {
                if (value is null)
                {
                    writer.WriteNullValue();
                    return;
                }

                SerializeWithTypeMetadata(value, options, writer);
            }
        }

        private static Type? GetDefaultCollectionType(Type type)
        {
            if (!type.IsGenericType)
            {
                if (type == typeof(System.Collections.IEnumerable) ||
                    type == typeof(System.Collections.ICollection) ||
                    type == typeof(System.Collections.IList))
                    return typeof(List<object>);

                return null;
            }

            var definition = type.GetGenericTypeDefinition();
            var arguments = type.GetGenericArguments();
            if (definition == typeof(IDictionary<,>) || definition == typeof(IReadOnlyDictionary<,>))
                return typeof(Dictionary<,>).MakeGenericType(arguments);
            if (definition == typeof(ISet<>))
                return typeof(HashSet<>).MakeGenericType(arguments);
            if (definition == typeof(IEnumerable<>) ||
                definition == typeof(ICollection<>) ||
                definition == typeof(IList<>) ||
                definition == typeof(IReadOnlyCollection<>) ||
                definition == typeof(IReadOnlyList<>))
                return typeof(List<>).MakeGenericType(arguments);

            return null;
        }

        private sealed class ExpandoObjectJsonConverter : JsonConverter<ExpandoObject>
        {
            public override ExpandoObject Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                using (var document = JsonDocument.ParseValue(ref reader))
                {
                    if (document.RootElement.ValueKind != JsonValueKind.Object)
                        throw new JsonException("An ExpandoObject must be represented by a JSON object.");

                    var result = new ExpandoObject();
                    var dictionary = (IDictionary<string, object>)result;
                    foreach (var property in document.RootElement.EnumerateObject())
                        dictionary[property.Name] = ReadUntyped(property.Value, options);

                    return result;
                }
            }

            public override void Write(Utf8JsonWriter writer, ExpandoObject value, JsonSerializerOptions options)
            {
                JsonSerializer.Serialize(writer, (IDictionary<string, object>)value, options);
            }
        }

        private static object? ReadUntyped(JsonElement element, JsonSerializerOptions options)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    if (TryGetTypeMetadata(element, typeof(object), out var actualType, out var value))
                    {
                        if (value.HasValue)
                            return JsonSerializer.Deserialize(value.Value.GetRawText(), actualType, options);

                        return JsonSerializer.Deserialize(element.GetRawText(), actualType, options);
                    }

                    var dictionary = new Dictionary<string, object>();
                    foreach (var property in element.EnumerateObject())
                        dictionary[property.Name] = ReadUntyped(property.Value, options);
                    return dictionary;

                case JsonValueKind.Array:
                    return element.EnumerateArray().Select(x => ReadUntyped(x, options)).ToList();

                case JsonValueKind.String:
                    return element.GetString();

                case JsonValueKind.Number:
                    if (element.TryGetInt64(out var integer))
                        return integer;
                    if (element.TryGetDecimal(out var decimalValue))
                        return decimalValue;
                    return element.GetDouble();

                case JsonValueKind.True:
                    return true;

                case JsonValueKind.False:
                    return false;

                default:
                    return null;
            }
        }
    }
}
