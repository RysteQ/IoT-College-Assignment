using IoT_College_Assignment.Entities.Implementations;
using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Internal.Interfaces;
using System.Text.Json;

namespace IoT_College_Assignment.Services.Implementations.Storage.DataSerialisers;

public sealed class JsonDataSerialiser : IDataSerialiser
{
    public string Serialise(IEnumerable<ILocalNetworkDevice> data)
    {
        return JsonSerializer.Serialize(data);
    }

    public IEnumerable<ILocalNetworkDevice> Deserialise(string data)
    {
        if (string.IsNullOrEmpty(data))
        {
            throw new ArgumentException("Data cannot be null or empty.", nameof(data));
        }

        return JsonSerializer.Deserialize<IEnumerable<LocalNetworkDevice>>(data) ?? [];
    }
}
