using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace UsersService.Core.Helpers;


[TypeConverter(typeof(IPAddressTypeConverter))]
public class JsonIPAddressInput : IPAddress
{
    private static IPAddress ParseOrThrow(string address)
    {
        TryParse(address, out var ipAddress);
        if (ipAddress == null)
        {
            throw new InvalidOperationException($"Unable to parse {address ?? "NULL"} as IP address.");
        }
        return ipAddress;
    }

    public JsonIPAddressInput(string address) : base(ParseOrThrow(address).GetAddressBytes())
    {
    }

    public JsonIPAddressInput(byte[] address) : base(address)
    {
    }

    public JsonIPAddressInput(long newAddress) : base(newAddress)
    {
    }

    public JsonIPAddressInput(ReadOnlySpan<byte> address) : base(address)
    {
    }

    public JsonIPAddressInput(byte[] address, long scopeId) : base(address, scopeId)
    {
    }

    public JsonIPAddressInput(ReadOnlySpan<byte> address, long scopeId) : base(address, scopeId)
    {
    }
}

public class IPAddressTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
    {
        return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
    }

    public override object? ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
    {
        var casted = value as string;
        return casted != null ? new JsonIPAddressInput(casted) : base.ConvertFrom(context, culture, value);
    }
    public override object? ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
    {
        var casted = value as IPAddress;
        return destinationType == typeof(string) && casted != null
            ? String.Join("", casted.ToString())
            : base.ConvertTo(context, culture, value, destinationType);
    }
}

public class IPAddressJsonConverter : System.Text.Json.Serialization.JsonConverter<IPAddress>
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeof(JsonIPAddressInput) == typeToConvert
            || typeof(IPAddress) == typeToConvert
            || base.CanConvert(typeToConvert);
    }

    public override IPAddress? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var stringValue = reader.GetString()?.Trim();
        if (stringValue == null)
        {
            return null;
        }
        try
        {
            return new JsonIPAddressInput(stringValue);
        }
        catch
        {
            return null;
        }
    }

    public override void Write(Utf8JsonWriter writer, IPAddress value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}