using Tyuiu.KonevkaAS.Sprint5.Task7.V9.Lib;
namespace Tyuiu.KonevkaAS.Sprint5.Task7.V9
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
            Console.WriteLine("*Задание #7                                                               *");
            Console.WriteLine("*Вариант #9                                                               *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask7V9.txt (файл взять          *");
            Console.WriteLine("из архива согласно вашему варианту. Создать папку в ручную С:DataSprint5  *");
            Console.WriteLine(" и скопировать в неё файл) в котором есть набор символьных данных.        *");
            Console.WriteLine("Удалить все заглавные латинские буквы из файла.Полученный                 *");
            Console.WriteLine("результат сохранить в файл OutPutDataFileTask7V9.txt                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");
            string path = @"C:\DataSprint5\InPutDataFileTask7V9.txt";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            string res = ds.LoadDataAndSave(path);
            Console.WriteLine(res);
        }
    }
}
