using cv_tailor.Models;

Profile? profile = null;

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
            ProfileManagement(ref profile);
            break;
        case 2:
            JobOfferManagement();
            break;
        default:
            Console.WriteLine("\n");
            Console.WriteLine("Unknown option.\n");
            break;
    }
}



static void ProfileManagement(ref Profile? profile)
{
    bool backToMenu = false;
    while (!backToMenu)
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
                backToMenu = true;
                break;
            case 1:
                BasicDataManagement(ref profile);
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

static void BasicDataManagement(ref Profile? profile)
{
    bool backToMenu = false;
    while (!backToMenu)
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
                backToMenu = true;
                break;
            case 1:
                if (profile == null)
                {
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
                else
                {
                    Console.WriteLine("\n");
                    Console.WriteLine("Profile already exists.");
                }
                break;
            case 2:
                if (profile != null)
                {
                    Console.WriteLine("\n");
                    Console.WriteLine($"Name: {profile.FirstName}");
                    Console.WriteLine($"LastName: {profile.LastName}");
                    Console.WriteLine($"Address: {profile.Address}");
                    Console.WriteLine($"Email: {profile.Email}");
                    Console.WriteLine($"PhoneNumber: {profile.PhoneNumber}");
                }
                else
                {
                    Console.WriteLine("\n");
                    Console.WriteLine("Profile does not exist.");
                }
                break;
            case 3:
                if (profile != null)
                {
                    UpdateBasicData(profile);
                }
                else
                {
                    Console.WriteLine("Profile does not exist.");
                }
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


static void UpdateBasicData(Profile profile)
{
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
static void JobOfferManagement()
{
    bool backToMenu = false;
    while (!backToMenu)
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
                backToMenu = true;
                break;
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
