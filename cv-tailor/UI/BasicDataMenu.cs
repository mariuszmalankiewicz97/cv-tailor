namespace cv_tailor.UI;

using cv_tailor.Models;
using cv_tailor.Services;

public class BasicDataMenu
{
    ConsoleHelper consoleHelper = new ConsoleHelper();
    private readonly ProfileService _profileService;
    public BasicDataMenu(ProfileService profileService)
    {
        _profileService = profileService;
    }
    public void Run()
    {
        while (true)
        {
            consoleHelper.Title("Basic Data Management");
            Console.WriteLine("\n");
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
                    Add();
                    break;
                case 2:
                    View();
                    break;
                case 3:
                    Update();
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


    private void Add()
    {
        if (_profileService.GetProfile() != null)
        {
            Console.WriteLine("The profile already exists.");
            return;
        }
        Console.Write("Your Name: ");
        string firstName = Console.ReadLine() ?? "";
        Console.Write("Your LastName: ");
        string lastName = Console.ReadLine() ?? "";
        Console.Write("Your Address: ");
        string address = Console.ReadLine() ?? "";
        Console.Write("Your Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Your PhoneNumber: ");
        string phoneNumber = Console.ReadLine() ?? "";

        bool result = _profileService.AddProfile(firstName, lastName, address, email, phoneNumber);

        if (!result)
        {
            Console.WriteLine("The profile was not created.");
        }
        else
        {
            Console.WriteLine("The profile has been created.");
        }
    }
    private void View()
    {
        Profile? profile = _profileService.GetProfile();
        if (profile == null)
        {
            Console.WriteLine("The profile does not exist");
            return;
        }
        Console.WriteLine($"First name: {profile.FirstName}");
        Console.WriteLine($"Last name: {profile.LastName}");
        Console.WriteLine($"Address: {profile.Address}");
        Console.WriteLine($"Email: {profile.Email}");
        Console.WriteLine($"Phone number: {profile.PhoneNumber}");
    }

    private void Update()
    {
        Profile? profile = _profileService.GetProfile();
        if (profile == null)
        {
            Console.WriteLine("The profile does not exist");
            return;
        }

        bool backToMenu = false;
        while (!backToMenu)
        {
            consoleHelper.Title("Update Basic Data");
            Console.WriteLine("0. Back");
            Console.WriteLine("1. Name");
            Console.WriteLine("2. LastName");
            Console.WriteLine("3. Address");
            Console.WriteLine("4. Email");
            Console.WriteLine("5. Phone Number");

            int menu = consoleHelper.ReadInputValue("Choose an option: ");

            switch (menu)
            {
                case 0:
                    backToMenu = true;
                    break;
                case 1:
                    {
                        Console.Write("Your update name: ");
                        string firstName = Console.ReadLine() ?? "";
                        bool result = _profileService.UpdateFirstName(firstName);
                        if (!result)
                        {
                            Console.WriteLine("The name has not been changed.");
                            return;
                        }
                        Console.WriteLine("The name has been changed.");
                        break;
                    }
                case 2:
                    {
                        Console.Write("Your update lastname: ");
                        string lastName = Console.ReadLine() ?? "";
                        bool result = _profileService.UpdateLastName(lastName);
                        if (!result)
                        {
                            Console.WriteLine("The last name has not been changed.");
                            return;
                        }
                        Console.WriteLine("The last name has been changed.");
                        break;
                    }
                case 3:
                    {
                        Console.Write("Your update address: ");
                        string address = Console.ReadLine() ?? "";
                        bool result = _profileService.UpdateAddress(address);
                        if (!result)
                        {
                            Console.WriteLine("The address has not been changed.");
                            return;
                        }
                        Console.WriteLine("The address has been changed.");
                        break;
                    }
                case 4:
                    {
                        Console.Write("Your update email: ");
                        string email = Console.ReadLine() ?? "";
                        bool result = _profileService.UpdateEmail(email);
                        if (!result)
                        {
                            Console.WriteLine("The email has not been changed.");
                            return;
                        }
                        Console.WriteLine("The email has been changed.");
                        break;
                    }
                case 5:
                    {
                        Console.Write("Your update phone number: ");
                        string phoneNumber = Console.ReadLine() ?? "";
                        bool result = _profileService.UpdatePhoneNumber(phoneNumber);
                        if (!result)
                        {
                            Console.WriteLine("The phone number has not been changed.");
                            return;
                        }
                        Console.WriteLine("The phone number has been changed.");
                        break;
                    }
                default:
                    Console.WriteLine("Unknown option. \n");
                    break;
            }

        }
    }

}

