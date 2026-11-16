using IoT_College_Assignment.Entities.Internal.Enums;
using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Internal.Interfaces;
using System.Text;

namespace IoT_College_Assignment.Services.Implementations.Storage.DataSerialisers;

public sealed class CsvDataSerialiser : IDataSerialiser
{
    public string Serialise(IEnumerable<ILocalNetworkDevice> data)
    {
        StringBuilder csvData = new();

        foreach (ILocalNetworkDevice item in data)
        {
            csvData.AppendLine(SerialiseObjectIntoCSV(item));
        }

        return csvData.ToString();
    }

    public IEnumerable<ILocalNetworkDevice> Deserialise(string data)
    {
        IEnumerable<string> lines = data.Split(Environment.NewLine);
        List<ILocalNetworkDevice> toReturn = [];

        foreach (string line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                toReturn.Add(DeserialiseObjectFromCSV(line));
            }
        }

        return toReturn;
    }

    private string SerialiseObjectIntoCSV(ILocalNetworkDevice objectToSerialise)
    {
        return $"{objectToSerialise.Id},{objectToSerialise.Nickname},{string.Join('.', objectToSerialise.IP)},{objectToSerialise.Status}";
    }

    private ILocalNetworkDevice DeserialiseObjectFromCSV(string csvLine)
    {
        ILocalNetworkDevice toReturn;
        Guid id = Guid.Empty;

        id = Guid.Parse(csvLine.Split(',').First());
        toReturn = DIFactory.GenerateLocalNetworkDevice(id);

        toReturn.Nickname = csvLine.Split(',')[1];
        toReturn.IP = [.. csvLine.Split(',')[2].Split('.').Select(byte.Parse)];
        toReturn.Status = Enum.Parse<DeviceStatus>(csvLine.Split(',')[3]);

        return toReturn;
    }
}
