using IoT_College_Assignment.Entities.Implementations;
using IoT_College_Assignment.Entities.Internal.Enums;
using IoT_College_Assignment.Entities.Internal.Interfaces;
using IoT_College_Assignment.Services.Implementations.Storage.DataSerialisers;

namespace Tests.UnitTests.Services;

[TestClass]
public sealed class JsonSerialiserTests
{
    [TestMethod]
    public void T01_SerialiseDeserialise_SameObject()
    {
        JsonDataSerialiser jsonDataSerializer = new();
        string serialisedData = string.Empty;
        IEnumerable<ILocalNetworkDevice> testDataToCheck;
        IEnumerable<ILocalNetworkDevice> testDataToSerialise =
        [
            new LocalNetworkDevice()
            {
                Id = Guid.NewGuid(),
                IP = [(byte)Random.Shared.Next(), (byte)Random.Shared.Next(), (byte)Random.Shared.Next(), (byte)Random.Shared.Next()],
                Nickname = Random.Shared.NextInt64().ToString(),
                Status = (DeviceStatus)Random.Shared.Next(2)
            }
        ];

        serialisedData = jsonDataSerializer.Serialise(testDataToSerialise);
        testDataToCheck = jsonDataSerializer.Deserialise(serialisedData);

        Assert.AreEqual<int>(testDataToSerialise.Count(), testDataToCheck.Count());

        for (int i = 0; i < testDataToCheck.Count(); i++)
        {
            Assert.AreEqual(testDataToCheck.ElementAt(i).Id, testDataToSerialise.ElementAt(i).Id);
            Assert.AreEqual(testDataToCheck.ElementAt(i).Nickname, testDataToSerialise.ElementAt(i).Nickname);
            CollectionAssert.AreEqual(testDataToCheck.ElementAt(i).IP, testDataToSerialise.ElementAt(i).IP);
            Assert.AreEqual(testDataToCheck.ElementAt(i).Status, testDataToSerialise.ElementAt(i).Status);
        }
    }
}
