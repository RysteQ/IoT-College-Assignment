using IoT_College_Assignment.Services.Implementations.Storage.IOFileHandlers;
using IoT_College_Assignment.Services.Internal.Interfaces;

namespace Tests.UnitTests.Services;

[TestClass]
public sealed class MemoryFileHandletTests
{
    [TestMethod]
    public void T01_CheckIfFileDoesExist_DoesNotExist()
    {
        IFileAccess fileAccess = new MemoryFileHandler();
        bool doesFileExist;

        doesFileExist = fileAccess.Exists("test");

        Assert.IsFalse(doesFileExist);
    }

    [TestMethod]
    public void T02_WriteToFileThenCheckIfFileDoesExist_DoesExist()
    {
        IFileAccess fileAccess = new MemoryFileHandler();
        bool doesFileExist;

        fileAccess.WriteAllBytes("test", Array.Empty<byte>());
        doesFileExist = fileAccess.Exists("test");

        Assert.IsTrue(doesFileExist);
    }

    [TestMethod]
    public void T03_WriteToFileThenRead_SameData()
    {
        IFileAccess fileAccess = new MemoryFileHandler();
        byte[] bytesToWrite = [10, 20, 30, 40];
        byte[] readBytes;

        fileAccess.WriteAllBytes("test", bytesToWrite);
        readBytes = fileAccess.ReadAllBytes("test");

        CollectionAssert.AreEqual(readBytes, bytesToWrite);
    }
}
