namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "16, -10, -6, -3, 15, 7, 8, -5, -4, 16, -19";
            string[] strings = text.Split(',');
            List<string> oddNumbers = new List<string>();
            foreach (string str in strings)
            {
                if (int.TryParse(str.Trim(), out int number) && number % 2 == 0)
                {
                    oddNumbers.Add(str);
                }
            }
            Console.WriteLine(String.Join("\n", oddNumbers));

        }
    }
}
