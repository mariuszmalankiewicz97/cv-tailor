namespace cv_tailor.Services;

using cv_tailor.Models;

public class ProfileService
{
    private Profile? _profile;

    public Profile? GetProfile()
    {
        return _profile;
    }
    public bool AddProfile(string firstName, string lastName, string address, string email, string phoneNumber)
    {
        if (_profile != null)
        {
            return false;
        }

        Profile profile = new Profile();

        profile.FirstName = firstName;
        profile.LastName = lastName;
        profile.Address = address;
        profile.Email = email;
        profile.PhoneNumber = phoneNumber;

        _profile = profile;

        return true;
    }
    public bool UpdateFirstName(string firstName)
    {
        if (_profile == null)
        {
            return false;
        }

        _profile.FirstName = firstName;

        return true;
    }
    public bool UpdateLastName(string lastName)
    {
        if (_profile == null)
        {
            return false;
        }

        _profile.LastName = lastName;

        return true;
    }
    public bool UpdateAddress(string address)
    {
        if (_profile == null)
        {
            return false;
        }

        _profile.Address = address;

        return true;
    }
    public bool UpdateEmail(string email)
    {
        if (_profile == null)
        {
            return false;
        }

        _profile.Email = email;

        return true;
    }
    public bool UpdatePhoneNumber(string phoneNumber)
    {
        if (_profile == null)
        {
            return false;
        }

        _profile.PhoneNumber = phoneNumber;

        return true;
    }
}