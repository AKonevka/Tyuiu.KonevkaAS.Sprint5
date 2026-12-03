using Tyuiu.KonevkaAS.Sprint5.Task1.V26.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task1.V26.Test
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
            string path = @"C:\Users\Admin\AppData\Local\Temp\OutPutFileTask2.csv";
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(true, fileExists);
        }
    }
}