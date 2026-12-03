using Tyuiu.KonevkaAS.Sprint5.Task4.V11.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task4.V11.Test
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
            string path = @"C:\DataSprint5\InPutDataFileTask4V11.txt";
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(true, fileExists);
        }
    }
}