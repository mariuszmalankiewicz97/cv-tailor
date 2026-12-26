using cv_tailor.Services;
using cv_tailor.UI;

ProfileService profileService = new ProfileService();
MainMenu mainMenu = new MainMenu(profileService);
mainMenu.Run();