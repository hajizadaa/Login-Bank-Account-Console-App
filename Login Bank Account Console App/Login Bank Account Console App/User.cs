namespace Login_Bank_Account_Console_App;

public class User
{
    private Random _random = new Random(15);
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public double Balance { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public bool IsAdmin { get; set; }
    public bool IsBlocked { get; set; }
    public bool IsLogged { get; set; }

    public User(string name, string surname, double balance, string email, string password, bool isAdmin, bool isBlocked, bool isLogged)
    {
        bool isTrue = false;
        while (!isTrue)
        {
            if (name.Length < 3)
            {
                Console.WriteLine("Ad minimum üç simvoldan ibarət olmalıdır");
                Console.Write("Ad: ");
                name = Console.ReadLine();
                Console.Clear();
                continue;
            }
        
            if (surname.Length < 3)
            {
                Console.WriteLine("Soyad minimum üç simvoldan ibarət olmalıdır");
                Console.Write("Soyad: ");
                surname = Console.ReadLine();
                Console.Clear();
                continue;
            }
            
            if (!email.Contains('@'))
            {
                Console.WriteLine("Emailde '@' simvolu olmalıdır");
                Console.Write("Email: ");
                email = Console.ReadLine();
                Console.Clear();
                continue;
            }

            if (!password.IsTruePassword())
            {
                Console.WriteLine("Password qanunlara uyğun deyil");
                Console.Write("Password: ");
                password = Console.ReadLine();
                Console.Clear();
                continue;
            }
            isTrue = true;
        }

        Id = _random.Next(1_000, 100_000);
        Name = name;
        Email = email;
        Password = password;
        Balance = balance;
        IsAdmin = isAdmin;
        IsBlocked = isBlocked;
        IsLogged = isLogged;
        Console.WriteLine("User Created Successfuly!");
        Console.ReadKey();
        Console.Clear();
    }
}