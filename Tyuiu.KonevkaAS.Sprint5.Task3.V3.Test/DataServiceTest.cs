using Tyuiu.KonevkaAS.Sprint5.Task3.V3.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task3.V3.Test;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void Test1()
    {
        string path = @"C:\Users\Admin\AppData\Local\Temp\OutPutFileTask3.bin";
        FileInfo fileinfo = new FileInfo(path);
        bool fileExists = fileinfo.Exists;
        bool wait = true;
        Assert.AreEqual(true, fileExists);
    }
}