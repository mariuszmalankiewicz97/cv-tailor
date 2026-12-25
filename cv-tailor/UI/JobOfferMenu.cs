namespace cv_tailor.UI
{
    public class JobOfferMenu
    {
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n");
                Console.WriteLine("================================ \n");
                Console.WriteLine("Job offer management");
                Console.WriteLine("================================");
                Console.WriteLine("\n");
                Console.WriteLine("0. Back");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. View");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("\n");
                Console.Write("Choose an option: ");
                if (!int.TryParse(Console.ReadLine(), out int menu))
                {
                    Console.WriteLine("\n");
                    Console.WriteLine("Invalid input. Try again \n");
                    continue;
                }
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
}
