while (true)
{
    Console.WriteLine("================================ \n");
    Console.WriteLine("CV TAILOR \n");
    Console.WriteLine("================================");
    Console.WriteLine("1. Candidate management");
    Console.WriteLine("2. Job offer management");
    Console.WriteLine("0. Exit");
    Console.WriteLine("Choose an option: ");

    if (!int.TryParse(Console.ReadLine(), out int menu))
    {
        Console.WriteLine("Invalid input. Try again. \n");
        continue;
    }

    switch (menu)
    {
        case 0:
            return;
        case 1:
            bool backToMenu = false;
            while (!backToMenu)
            {
                Console.WriteLine("================================ \n");
                Console.WriteLine("Candidate management \n");
                Console.WriteLine("================================");
                Console.WriteLine("0. Back");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. View");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("Choose an option: ");
                if (!int.TryParse(Console.ReadLine(), out menu))
                {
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
            break;
        case 2:
            Console.WriteLine("menu 2");
            break;
        default:
            Console.WriteLine("Unknown option.\n");
            break;
    }
}