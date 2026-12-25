using cv_tailor.Models;

namespace cv_tailor.UI
{
    public class BasicDataMenu
    {
        public void Run(ref Profile? profile)
        {
            while (true)
            {
                Console.WriteLine("\n");
                Console.WriteLine("================================ \n");
                Console.WriteLine("Basic Data Management\n");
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
                    Console.WriteLine("Invalid input. Try again. \n");
                    continue;
                }
                switch (menu)
                {
                    case 0:
                        return;
                    case 1:
                        Add(ref profile);
                        break;
                    case 2:
                        View(profile);
                        break;
                    case 3:
                        Update(profile);
                        break;
                    case 4:
                        Console.WriteLine("Delete");
                        break;
                    default:
                        Console.WriteLine("\n");
                        Console.WriteLine("Unknown option.\n");
                        break;
                }
            }
        }


        private void Add(ref Profile? profile)
        {
            if (profile != null)
            {
                Console.WriteLine("Profile already exists.");
                return;
            }
            profile = new Profile();
            Console.Write("Your Name: ");
            profile.FirstName = Console.ReadLine() ?? "";
            Console.Write("Your LastName: ");
            profile.LastName = Console.ReadLine() ?? "";
            Console.Write("Your Address: ");
            profile.Address = Console.ReadLine() ?? "";
            Console.Write("Your Email: ");
            profile.Email = Console.ReadLine() ?? "";
            Console.Write("Your PhoneNumber: ");
            profile.PhoneNumber = Console.ReadLine() ?? "";


        }
        private void View(Profile? profile)
        {
            if (profile == null)
            {
                Console.WriteLine("Profile does not exist.");
                return;
            }

            Console.WriteLine("\n");
            Console.WriteLine($"Name: {profile.FirstName}");
            Console.WriteLine($"LastName: {profile.LastName}");
            Console.WriteLine($"Address: {profile.Address}");
            Console.WriteLine($"Email: {profile.Email}");
            Console.WriteLine($"PhoneNumber: {profile.PhoneNumber}");
        }

        private void Update(Profile? profile)
        {
            if (profile == null)
            {
                Console.WriteLine("Profile does not exist.");
                return;
            }

            bool backToMenu = false;
            while (!backToMenu)
            {
                Console.WriteLine("\n");
                Console.WriteLine("================================ \n");
                Console.WriteLine("Update Basic Data\n");
                Console.WriteLine("================================");
                Console.WriteLine("0. Back");
                Console.WriteLine("1. Name");
                Console.WriteLine("2. LastName");
                Console.WriteLine("3. Address");
                Console.WriteLine("4. Email");
                Console.WriteLine("5. Phone Number");

                if (!int.TryParse(Console.ReadLine(), out int menu))
                {
                    Console.WriteLine("\n");
                    Console.WriteLine("Invalid input. Try again. \n");
                    continue;
                }

                switch (menu)
                {
                    case 0:
                        backToMenu = true;
                        break;
                    case 1:
                        Console.WriteLine("Your update name: ");
                        profile.FirstName = Console.ReadLine() ?? "";

                        break;
                    case 2:
                        Console.WriteLine("Your update lastname: ");
                        profile.LastName = Console.ReadLine() ?? "";
                        break;
                    case 3:
                        Console.WriteLine("Your update address: ");
                        profile.Address = Console.ReadLine() ?? "";

                        break;
                    case 4:
                        Console.WriteLine("Your update email: ");
                        profile.Email = Console.ReadLine() ?? "";

                        break;
                    case 5:
                        Console.WriteLine("Your update phone number: ");
                        profile.PhoneNumber = Console.ReadLine() ?? "";
                        break;
                    default:
                        Console.WriteLine("Unknown option. \n");
                        break;
                }

            }
        }

    }
}
