using IoT_College_Assignment.Entities.Implementations;
using IoT_College_Assignment.Entities.Internal.Enums;
using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Implementations;
using IoT_College_Assignment.Services.Implementations.Storage;
using IoT_College_Assignment.Services.Implementations.Storage.DataSerialisers;
using IoT_College_Assignment.Services.Implementations.Storage.IOFileHandlers;
using IoT_College_Assignment.Services.Internal.Interfaces;

namespace Tests.UnitTests.Services;

[TestClass]
public sealed class PersistentStorageTests
{
    [TestMethod()]
    public void T01_ChangeSerialiserOfSameType_SameDeserialisation()
    {
        IFileAccess memoryAccess = DIFactory.GenerateFileAccess<MemoryFileHandler>();
        IPersistentStorage persistentStorage = new PersistentStorage(new JsonDataSerialiser(), memoryAccess);
        ILocalNetworkDevice localNetworkDevice;
        IEnumerable<ILocalNetworkDevice> jsonSerialisedLocalNetworkDevicesFirstRun;
        IEnumerable<ILocalNetworkDevice> jsonSerialisedLocalNetworkDevicesSecondRun;
        string firstSerialiserOutput = string.Empty;
        string secondSerialiserOutput = string.Empty;
    
        localNetworkDevice = new LocalNetworkDevice()
        {
            Id = Guid.NewGuid(),
            Nickname = Random.Shared.Next().ToString(),
            IP = 
            [
                (byte)Random.Shared.Next(), 
                (byte)Random.Shared.Next(), 
                (byte)Random.Shared.Next(), 
                (byte)Random.Shared.Next()
            ], 
            Status = (DeviceStatus)Random.Shared.Next(2) 
        };

        Logger.SetFileAccess(memoryAccess);

        persistentStorage.SaveDataToFile("test_json_1", [localNetworkDevice]);
        jsonSerialisedLocalNetworkDevicesFirstRun = persistentStorage.LoadDataFromFile("test_json_1");

        persistentStorage.DataSerialiser = new JsonDataSerialiser();

        persistentStorage.SaveDataToFile("test_json_2", [localNetworkDevice]);
        jsonSerialisedLocalNetworkDevicesSecondRun = persistentStorage.LoadDataFromFile("test_json_2");

        Assert.AreEqual<int>(jsonSerialisedLocalNetworkDevicesFirstRun.Count(), jsonSerialisedLocalNetworkDevicesSecondRun.Count());

        for (int i = 0; i < jsonSerialisedLocalNetworkDevicesFirstRun.Count(); i++)
        {
            Assert.AreEqual(jsonSerialisedLocalNetworkDevicesFirstRun.ElementAt(i).Id, jsonSerialisedLocalNetworkDevicesSecondRun.ElementAt(i).Id);
            Assert.AreEqual(jsonSerialisedLocalNetworkDevicesFirstRun.ElementAt(i).Nickname, jsonSerialisedLocalNetworkDevicesSecondRun.ElementAt(i).Nickname);
            CollectionAssert.AreEqual(jsonSerialisedLocalNetworkDevicesFirstRun.ElementAt(i).IP, jsonSerialisedLocalNetworkDevicesSecondRun.ElementAt(i).IP);
            Assert.AreEqual(jsonSerialisedLocalNetworkDevicesFirstRun.ElementAt(i).Status, jsonSerialisedLocalNetworkDevicesSecondRun.ElementAt(i).Status);
        }
    }

    [TestMethod]
    public void T02_ChangeSerialiserOfDifferentType_SameDeserialisation()
    {
        IFileAccess memoryAccess = DIFactory.GenerateFileAccess<MemoryFileHandler>();
        IPersistentStorage persistentStorage = new PersistentStorage(new JsonDataSerialiser(), memoryAccess);
        ILocalNetworkDevice localNetworkDevice;
        IEnumerable<ILocalNetworkDevice> jsonSerialisedLocalNetworkDevicesFirstRun;
        IEnumerable<ILocalNetworkDevice> jsonSerialisedLocalNetworkDevicesSecondRun;
        string firstSerialiserOutput = string.Empty;
        string secondSerialiserOutput = string.Empty;

        localNetworkDevice = new LocalNetworkDevice()
        {
            Id = Guid.NewGuid(),
            Nickname = Random.Shared.Next().ToString(),
            IP =
            [
                (byte)Random.Shared.Next(),
                (byte)Random.Shared.Next(),
                (byte)Random.Shared.Next(),
                (byte)Random.Shared.Next()
            ],
            Status = (DeviceStatus)Random.Shared.Next(2)
        };

        Logger.SetFileAccess(memoryAccess);

        persistentStorage.SaveDataToFile("test_json_1", [localNetworkDevice]);
        jsonSerialisedLocalNetworkDevicesFirstRun = persistentStorage.LoadDataFromFile("test_json_1");

        persistentStorage.DataSerialiser = new CsvDataSerialiser();

        persistentStorage.SaveDataToFile("test_json_2", [localNetworkDevice]);
        jsonSerialisedLocalNetworkDevicesSecondRun = persistentStorage.LoadDataFromFile("test_json_2");

        Assert.AreEqual<int>(jsonSerialisedLocalNetworkDevicesFirstRun.Count(), jsonSerialisedLocalNetworkDevicesSecondRun.Count());

        for (int i = 0; i < jsonSerialisedLocalNetworkDevicesFirstRun.Count(); i++)
        {
            Assert.AreEqual(jsonSerialisedLocalNetworkDevicesFirstRun.ElementAt(i).Id, jsonSerialisedLocalNetworkDevicesSecondRun.ElementAt(i).Id);
            Assert.AreEqual(jsonSerialisedLocalNetworkDevicesFirstRun.ElementAt(i).Nickname, jsonSerialisedLocalNetworkDevicesSecondRun.ElementAt(i).Nickname);
            CollectionAssert.AreEqual(jsonSerialisedLocalNetworkDevicesFirstRun.ElementAt(i).IP, jsonSerialisedLocalNetworkDevicesSecondRun.ElementAt(i).IP);
            Assert.AreEqual(jsonSerialisedLocalNetworkDevicesFirstRun.ElementAt(i).Status, jsonSerialisedLocalNetworkDevicesSecondRun.ElementAt(i).Status);
        }
    }
}
