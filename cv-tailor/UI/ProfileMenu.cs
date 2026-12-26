using cv_tailor.Models;

namespace cv_tailor.UI
{
    public class ProfileMenu
    {
        ConsoleHelper consoleHelper = new ConsoleHelper();
        public void Run(ref Profile? profile)
        {

            while (true)
            {
                consoleHelper.Title("Profile Management");
                Console.WriteLine("0. Back");
                Console.WriteLine("1. Basic Data");
                Console.WriteLine("2. Skills");
                Console.WriteLine("3. Work Experience");
                Console.WriteLine("4. Education");
                Console.WriteLine("\n");

                int menu = consoleHelper.ReadInputValue("Choose an option: ");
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
