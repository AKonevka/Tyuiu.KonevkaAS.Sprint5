using Tyuiu.KonevkaAS.Sprint5.Task5.V9.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task5.V9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #5 | Выполнил: Коневка А. С. | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Создание итогового решения по спринту                             *");
            Console.WriteLine("*Задание #5                                                               *");
            Console.WriteLine("*Вариант #9                                                               *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:DataSprint5 InPutDataFileTask5V9.txt (файл взять из          *");
            Console.WriteLine("архива согласно вашему варианту.Создать папку в ручную С:DataSprint5      *");
            Console.WriteLine("и скопировать в неё файл) в котором набор значений.Найти максимальное     *");
            Console.WriteLine("целое число в файле. Полученный результат вывести на консоль.             *");
            Console.WriteLine("У вещественных значений округлить до трёх знаков после запятой.           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");
            string path = @"C:\DataSprint5\InPutDataFileTask5V9.txt";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            double res = ds.LoadFromDataFile(path);
            Console.WriteLine(res);
        }
    }
}
