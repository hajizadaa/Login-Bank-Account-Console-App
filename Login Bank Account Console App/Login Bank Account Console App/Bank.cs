namespace Login_Bank_Account_Console_App;

public class Bank
{
    private Random _random = new Random(5);
    public int Id { get; set; }
    public List<User> Users = new List<User>();

    public Bank()
    {
        Id = _random.Next(1,5000);
    }

    public int FindUser(string email, string password)
    {
        int location = -1;
        for (int i = 0; i < Users.Count; i++)
            if (Users[i].Email.Equals(email) && Users[i].Password.Equals(password))
            {
                Users[i].IsLogged = true;
                location = i;
                break;
            }

        return location;
    }
    
    public User FindUserByEmail(string email)
    {
        for (int i = 0; i < Users.Count; i++)
            if (Users[i].Email.Equals(email))
                return Users[i];
            
        return null;
    }
}