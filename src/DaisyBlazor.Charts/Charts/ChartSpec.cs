using System.Buffers;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace DaisyBlazor.Charts;

/// <summary>
/// A layout's input: the properties of an anonymous object, written as JSON (camelCase, in order).
/// JsonSerializer reflects over the runtime type, which the trimmer cannot follow; <see cref="Of"/>
/// names the type statically, so its properties survive trimming and Native AOT. Every nested
/// anonymous object goes through <see cref="Of"/> too: a value of any other type is refused.
/// </summary>
internal abstract class ChartSpec
{
    private List<(string Name, object? Value)>? _appended;

    internal static ChartSpec Of<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(T fields)
        where T : class => new Fields<T>(fields);

    /// <summary>Adds a field after the others; a field the spec already has is kept as it is.</summary>
    internal ChartSpec Append(string name, object? value)
    {
        if (!Has(name))
        {
            (_appended ??= []).Add((name, value));
        }

        return this;
    }

    /// <summary>The JSON of a chart's <c>BuildSpec()</c>.</summary>
    internal static string ToJson(object spec)
    {
        ArrayBufferWriter<byte> buffer = new();
        using (Utf8JsonWriter writer = new(buffer))
        {
            Write(writer, spec);
        }

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }

    private protected abstract bool Has(string name);

    private protected abstract void WriteFields(Utf8JsonWriter writer);

    private static void Write(Utf8JsonWriter writer, object? value)
    {
        switch (value)
        {
            case null:
                writer.WriteNullValue();
                break;
            case ChartSpec spec:
                writer.WriteStartObject();
                spec.WriteFields(writer);
                foreach ((string name, object? appended) in spec._appended ?? [])
                {
                    writer.WritePropertyName(name);
                    Write(writer, appended);
                }

                writer.WriteEndObject();
                break;
            case string text:
                writer.WriteStringValue(text);
                break;
            case double number:
                Write(writer, number);
                break;
            case int number:
                writer.WriteNumberValue(number);
                break;
            case bool flag:
                writer.WriteBooleanValue(flag);
                break;
            case DateTime time:
                writer.WriteStringValue(time);
                break;
            case DateOnly date:
                writer.WriteStringValue(date.ToString("O", CultureInfo.InvariantCulture));
                break;
            case JsonElement element:
                element.WriteTo(writer);
                break;
            case HierarchyNode node:
                JsonSerializer.Serialize(writer, node, ChartJsonContext.Default.HierarchyNode);
                break;
            case ShapePoint point:
                JsonSerializer.Serialize(writer, point, ChartJsonContext.Default.ShapePoint);
                break;
            case IEnumerable<double> numbers:
                writer.WriteStartArray();
                foreach (double number in numbers)
                {
                    Write(writer, number);
                }

                writer.WriteEndArray();
                break;
            case IEnumerable<KeyValuePair<string, double>> map:
                writer.WriteStartObject();
                foreach ((string key, double number) in map)
                {
                    writer.WritePropertyName(key);
                    Write(writer, number);
                }

                writer.WriteEndObject();
                break;
            case IEnumerable<KeyValuePair<string, object>> map:
                writer.WriteStartObject();
                foreach ((string key, object item) in map)
                {
                    writer.WritePropertyName(key);
                    Write(writer, item);
                }

                writer.WriteEndObject();
                break;
            case IEnumerable items:
                writer.WriteStartArray();
                foreach (object? item in items)
                {
                    Write(writer, item);
                }

                writer.WriteEndArray();
                break;
            default:
                throw new NotSupportedException($"A chart spec cannot hold a {value.GetType()}: wrap an anonymous object in ChartSpec.Of.");
        }
    }

    // JSON has no NaN or infinity: such values travel as null, which every layout treats as missing.
    private static void Write(Utf8JsonWriter writer, double value)
    {
        if (double.IsFinite(value))
        {
            writer.WriteNumberValue(value);
        }
        else
        {
            writer.WriteNullValue();
        }
    }

    private sealed class Fields<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(T fields) : ChartSpec
        where T : class
    {
        private static readonly (string Name, PropertyInfo Property)[] _properties =
            [.. typeof(T).GetProperties().Select(p => (JsonNamingPolicy.CamelCase.ConvertName(p.Name), p))];

        private protected override bool Has(string name) => _properties.Any(p => p.Name == name);

        private protected override void WriteFields(Utf8JsonWriter writer)
        {
            foreach ((string name, PropertyInfo property) in _properties)
            {
                writer.WritePropertyName(name);
                Write(writer, property.GetValue(fields));
            }
        }
    }
}
