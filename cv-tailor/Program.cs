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
            ProfileManagement();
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



static void ProfileManagement()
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
                BasicDataManagement();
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

static void BasicDataManagement()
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
                Console.WriteLine("\n");
                Console.WriteLine("Unknown option.\n");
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
