using Tyuiu.KonevkaAS.Sprint5.Task5.V9.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task5.V9.Test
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
            double res = ds.LoadFromDataFile(@"C:\DataSprint5\InPutDataFileTask5V9.txt");
            Assert.AreEqual(res, 19);
        }
    }
}