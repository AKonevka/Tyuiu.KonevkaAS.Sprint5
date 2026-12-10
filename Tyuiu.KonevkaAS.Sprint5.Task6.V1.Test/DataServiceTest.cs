using System.Linq.Expressions;
using Tyuiu.KonevkaAS.Sprint5.Task6.V1.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task6.V1.Test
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
            DataService ds = new DataService();
            string path = @"C:\DataSprint5\InPutDataFileTask6V1.txt";

            var res = ds.LoadFromDataFile(path);
            int wait = 0;
            Assert.AreEqual(wait, res);
        }
        [Test]
        public void Test2()
        {
            DataService ds = new DataService();
            string path = @"C:\DataSprint5\InPutDataFileTask6V1.txt";
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }

    }
}