namespace cv_tailor.UI;

public class JobOfferMenu
{
    ConsoleHelper consoleHelper = new ConsoleHelper();
    public void Run()
    {
        while (true)
        {
            consoleHelper.Title("Job Offer Management");
            Console.WriteLine("0. Back");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. View");
            Console.WriteLine("3. Update");
            Console.WriteLine("4. Delete");
            Console.WriteLine("\n");

            int menu = consoleHelper.ReadInputValue("Choose an option: ");

            switch (menu)
            {
                case 0:
                    return;
                case 1:
                    Console.WriteLine("Add");
                    break;
                case 2:
                    Console.WriteLine("View");
                    break;
                case 3:
                    Console.WriteLine("Update");
                    break;
                case 4:
                    Console.WriteLine("Delete");
                    break;
                default:
                    Console.WriteLine("Unknown option. \n");
                    break;
            }
        }
    }
}
