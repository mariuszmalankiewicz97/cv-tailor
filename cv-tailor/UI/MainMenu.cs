namespace cv_tailor.UI;

using cv_tailor.Models;
using cv_tailor.UI;
    public class MainMenu
{
    private Profile? profile;
    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n");
            Console.WriteLine("================================ \n");
            Console.WriteLine("CV TAILOR \n");
            Console.WriteLine("================================");
            Console.WriteLine("\n");
            Console.WriteLine("1. Profile management");
            Console.WriteLine("2. Job offer management");
            Console.WriteLine("0. Exit");
            Console.WriteLine("\n");
            Console.Write("Choose an option: ");

            if (!int.TryParse(Console.ReadLine(), out int menu))
            {
                Console.WriteLine("\n");
                Console.WriteLine("Invalid input. Try again. \n");
                continue;
            }

            switch (menu)
            {
                case 0:
                    return;
                case 1:
                    ProfileMenu profileMenu = new ProfileMenu();
                    profileMenu.Run(ref profile);
                    break;
                case 2:
                    JobOfferMenu jobOfferMenu = new JobOfferMenu();
                    jobOfferMenu.Run();
                    break;
                default:
                    Console.WriteLine("\n");
                    Console.WriteLine("Unknown option.\n");
                    break;
            }
        }
    }
}