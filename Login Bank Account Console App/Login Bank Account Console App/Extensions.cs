namespace Login_Bank_Account_Console_App;

public static class Extensions
{
    public static bool IsTruePassword(this string password)
    {
        if (password.Length < 8)
            return false;
        
        bool isContainsUp = false, isContainsLow = false;
        
        for (int symbol = 0; symbol < password.Length; symbol++)
        {
            if (char.IsLower(password[symbol]))
                isContainsLow = true;
            if (char.IsUpper(password[symbol]))
                isContainsUp = true;
            if (isContainsLow && isContainsUp)
                return true;
        }
        return false;
    }
}