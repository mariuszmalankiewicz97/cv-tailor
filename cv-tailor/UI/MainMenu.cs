namespace cv_tailor.UI;

using cv_tailor.Services;

public class MainMenu
{
    ConsoleHelper consoleHelper = new ConsoleHelper();
    private readonly ProfileService _profileService;
    public MainMenu(ProfileService profileService)
    {
        _profileService = profileService;
    }

    public void Run()
    {
        while (true)
        {
            consoleHelper.Title("Cv Tailor");
            Console.WriteLine("1. Profile management");
            Console.WriteLine("2. Job offer management");
            Console.WriteLine("0. Exit");
            Console.WriteLine("\n");

            int menu = consoleHelper.ReadInputValue("Choose an option: ");

            switch (menu)
            {
                case 0:
                    return;
                case 1:
                    ProfileMenu profileMenu = new ProfileMenu(_profileService);
                    profileMenu.Run();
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