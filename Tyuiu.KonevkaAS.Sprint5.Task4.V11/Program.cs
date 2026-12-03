using Tyuiu.KonevkaAS.Sprint5.Task4.V11.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task4.V11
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
            Console.WriteLine("*Задание #4                                                               *");
            Console.WriteLine("*Вариант #11                                                              *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask4V0.txt                      *");
            Console.WriteLine(" (файл взять из архива согласно вашему варианту.                          *");
            Console.WriteLine(" Создать папку в ручную С:DataSprint5 и скопировать в неё файл)           *");
            Console.WriteLine(" в котором есть вещественное значение.                                    *");
            Console.WriteLine(" Прочитать значение из файла и подставить вместо Х в формуле              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");
            string path = @"C:\DataSprint5\InPutDataFileTask4V11.txt";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            double res = ds.LoadFromDataFile(path);
            Console.WriteLine(res);
        }
    }
}
