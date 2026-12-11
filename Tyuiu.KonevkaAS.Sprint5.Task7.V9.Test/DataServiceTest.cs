using Tyuiu.KonevkaAS.Sprint5.Task7.V9.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task7.V9.Test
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
        
            string path = @"C:\Users\Admin\AppData\Local\Temp\OutPutDataFileTask7V9.txt";
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(true, fileExists);
        }
    }
}