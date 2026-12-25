using cv_tailor.Models;
using cv_tailor.UI;

namespace cv_tailor.UI
{
    public class ProfileMenu
    {
        public void Run(ref Profile? profile)
        {

            while (true)
            {
                Console.WriteLine("\n");
                Console.WriteLine("================================ \n");
                Console.WriteLine("Profile management \n");
                Console.WriteLine("================================");
                Console.WriteLine("\n");
                Console.WriteLine("0. Back");
                Console.WriteLine("1. Basic Data");
                Console.WriteLine("2. Skills");
                Console.WriteLine("3. Work Experience");
                Console.WriteLine("4. Education");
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
                        BasicDataMenu basicDataMenu = new BasicDataMenu();
                        basicDataMenu.Run(ref profile);
                        break;
                    case 2:
                        Console.WriteLine("Skills");
                        break;
                    case 3:
                        Console.WriteLine("Work Experience");
                        break;
                    case 4:
                        Console.WriteLine("Education");
                        break;
                    default:
                        Console.WriteLine("\n");
                        Console.WriteLine("Unknown option. \n");
                        break;
                }
            }
        }
    }
}
