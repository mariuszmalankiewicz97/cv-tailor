namespace cv_tailor.UI
{
    public class ConsoleHelper
    {
        public void Title(string title)
        {
            Console.WriteLine("================================");
            Console.WriteLine($"{title}");
            Console.WriteLine("================================");
        }

        public int ReadInputValue(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Try again. \n");
            }
        }
    }
}
