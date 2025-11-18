using System.Globalization;

namespace Login_Bank_Account_Console_App;

class Program
{
    static void Main(string[] args)
    {
        Bank bank = new Bank();
        int loginLocation = -1;
        bool isRunning = true;
        while(isRunning)
        {
            Console.Clear();
            Console.WriteLine("Menu:\n" +
                              "1.User registration\n" +
                              "2.User login\n" +
                              "3.Find user\n" +
                              "0.Exit");
            Console.Write("Input: ");
            bool isParsed = int.TryParse(Console.ReadLine(), out int choice);
            if (!isParsed)
                continue;
            switch (choice)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("Registration:");
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Surname: ");
                    string surname = Console.ReadLine();
                    Console.Write("Email: ");
                    string email = Console.ReadLine();
                    Console.Write("Password: ");
                    string password = Console.ReadLine();
                    isAdminReturn:
                    Console.Write("Admindirmi Y/N: ");
                    string isAdminAnswer = Console.ReadLine();
                    bool isAdmin;
                    if (isAdminAnswer.ToUpper() == "Y")
                        isAdmin = true;
                    else if (isAdminAnswer == "N")
                        isAdmin = false;
                    else
                    {
                        Console.WriteLine("Y ya da N daxil edin");
                        Console.ReadKey();
                        Console.Clear();
                        goto isAdminReturn;
                    }
                    User user = new User(name, surname, 0, email, password, isAdmin, false, false);
                    bank.Users.Add(user);
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("Login:");
                    Console.Write("Email: ");
                    string emailInput = Console.ReadLine();
                    Console.Write("Password: ");
                    string passwordInput = Console.ReadLine();
                    if (bank.FindUser(emailInput, passwordInput) != -1)
                    {
                        int tempLocation = bank.FindUser(emailInput, passwordInput);
                        if (bank.Users[tempLocation].IsBlocked == true)
                        {
                            Console.WriteLine("User is blocked");
                            Console.ReadKey();
                            break;
                        }

                        loginLocation = tempLocation;
                        Console.WriteLine("Logged Successfuly!");
                        Console.ReadKey();
                        isRunning = false;
                    }
                    break;
                case 3:
                    Console.Clear();
                    Console.Write("Email: ");
                    emailInput = Console.ReadLine();
                    if (bank.FindUserByEmail(emailInput) == null)
                    {
                        Console.WriteLine("User tapilmadi");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("User tapildi");
                        Console.ReadKey();
                    }
                    break;
                case 0:
                    isRunning = false;
                    Console.WriteLine("Exited Successfuly!");
                    break;
                default:
                    Console.WriteLine("There is no such an option");
                    Console.ReadKey();
                    break;
            }
        }

        if (loginLocation != -1)
        {
            bool doYouWantBack = false;
            bool isLoginRunning = true;
            while (isLoginRunning)
            {
                Console.Clear();
                Console.WriteLine("Menu:\n" +
                                  "1.Check Balance\n" +
                                  "2.Top up balance\n" +
                                  "3.ChangePassword\n" +
                                  "4.Bank user list\n" +
                                  "5.Block User\n" +
                                  "0.Log out");
                Console.Write("Input: ");
                int input = Convert.ToInt32(Console.ReadLine());
                switch (input)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine($"Balance: {bank.Users[loginLocation].Balance}");
                        Console.ReadKey();
                        break;
                    case 2:
                        Console.Clear();
                        Console.Write("Money: ");
                        double money = Convert.ToDouble(Console.ReadLine());
                        if (money < 0)
                            Console.WriteLine("Menfi mebleg daxil edile bilmez");
                        else
                        {
                            bank.Users[loginLocation].Balance += money;
                            Console.WriteLine($"{money} balansa elave edildi");
                            Console.ReadKey();
                        }
                        break;
                    case 3:
                        Console.Clear();
                        Console.Write("Passsword: ");
                        string password = Console.ReadLine();
                        if (password.IsTruePassword())
                        {
                            bank.Users[loginLocation].Password = password;
                            Console.WriteLine("Password deyisdirildi");
                            Console.ReadKey();
                        }
                        else
                        {
                            Console.WriteLine("Password qanunlara uygun deyil");
                            Console.ReadKey();
                        }
                        break;
                    case 4:
                        Console.Clear();
                        if (bank.Users[loginLocation].IsAdmin == false)
                        {
                            Console.WriteLine("Siz admin deyilsiniz");
                            Console.ReadKey();
                            break;
                        }

                        foreach (User user in bank.Users)
                        {
                            Console.WriteLine($"- {bank.Users[loginLocation].Name} {bank.Users[loginLocation].Surname}");
                        }
                        Console.ReadKey();
                        break;
                    case 5:
                        if (bank.Users[loginLocation].IsAdmin == false)
                        {
                            Console.WriteLine("You are not admin");
                            Console.ReadKey();
                            break;
                        }
                        Console.Clear();
                        Console.Write("Email: ");
                        string email = Console.ReadLine();
                        foreach (User user in bank.Users)
                        {
                            if (user.Email.Equals(email))
                            {
                                user.IsBlocked = true;
                                Console.WriteLine("User blocked");
                                Console.ReadKey();
                                break;
                            }
                        }

                        Console.WriteLine("User not found");
                        Console.ReadKey();
                        break;
                    case 0:
                        isLoginRunning = false;
                        break;
                    default:
                        Console.WriteLine("Bele bir secim yoxdur");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}