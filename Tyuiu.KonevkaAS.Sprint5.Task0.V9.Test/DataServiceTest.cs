using Tyuiu.KonevkaAS.Sprint5.Task0.V9.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task0.V9.Test;
using System.IO;
{

    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
        string path = @"C:\Users\Admin\AppData\Local\Temp\OutPutFileTask0.txt";
        FileInfo fileinfo = new FileInfo(path);
        bool fileExists = fileinfo.Exists;
        bool wait = true;
        Assert.AreEqual(true, fileExists);
        
        }
    }

}