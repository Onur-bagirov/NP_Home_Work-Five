using _User_One_.context;
using _User_One_.service;
using UserOne.main;
using static UserOne.exception.ChoiceException;
public class start
{
    public static void Main(string[] args)
    {
        while (true)
        {
            ConsoleDb Db = new ConsoleDb();
            UserService Us = new UserService(Db);

            try
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\n\t\t Welcome to Server \n\n");
                Console.ResetColor();

                Console.Write("\n\t Sign In         : 1");
                Console.Write("\n\t Sign Up         : 2");
                Console.Write("\n\t Exit            : 3");
                Console.Write("\n\n\n");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("\n\t Enter choice(1/2/3) : ");
                Console.ResetColor();
                string MainChoice = Console.ReadLine();

                switch (MainChoice)
                {
                    case "1":
                        Console.Clear();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("\n\t\t Welcome to Sign In Part \n\n");
                        Console.ResetColor();

                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("\n\t Enter username : ");
                        Console.ResetColor();
                        string In_Username = Console.ReadLine();

                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("\n\t Enter password : ");
                        Console.ResetColor();
                        string In_Password = Console.ReadLine();

                        var user = Us.SignIn(In_Username, In_Password);

                        if (user != null)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.ResetColor();
                            MainPart.Main(In_Username);
                        }
                        break;
                    case "2":
                        Console.Clear();

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("\n\t\t Welcome to Sign Up Part \n\n");
                        Console.ResetColor();

                        string Up_Name;

                        do
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.Write("\n\t Enter name (Min 3 characters) : ");
                            Console.ResetColor();
                            Up_Name = Console.ReadLine();

                            if (Up_Name.Length < 3)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("\n\t\t Error ! Name must have at least 3 characters ! \n");
                                Console.ResetColor();
                            }
                        }
                        while (Up_Name.Length < 3);

                        string Up_Surname;

                        do
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.Write("\n\t Enter surname (Min 5 characters) : ");
                            Console.ResetColor();
                            Up_Surname = Console.ReadLine();

                            if (Up_Surname.Length < 5)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("\n\t\t Error ! Surname must have at least 5 characters ! \n");
                                Console.ResetColor();
                            }

                        }
                        while (Up_Surname.Length < 5);

                        string Up_Username;

                        do
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.Write("\n\t Enter username (Min 5 characters) : ");
                            Console.ResetColor();
                            Up_Username = Console.ReadLine();

                            if (Up_Username.Length < 5)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("\n\t\t Error ! Username must have at least 5 characters ! \n");
                                Console.ResetColor();
                            }
                        }
                        while (Up_Username.Length < 5);

                        string Up_Email;
                        bool CheckEmail;
                        do
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.Write("\n\t Enter email : ");
                            Console.ResetColor();
                            Up_Email = Console.ReadLine()?.Trim();

                            if (string.IsNullOrEmpty(Up_Email) || !Up_Email.Contains("@") || !Up_Email.Contains(".") || Up_Email.Length < 6)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("\n\t\t Error! Incorrect email format ! \n");
                                Console.ResetColor();
                                CheckEmail = false;
                            }
                            else if (Db.Users.Any(u => u.Email == Up_Email && !u.IsDeleted))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("\n\t\t Error! This email is already registered ! \n");
                                Console.ResetColor();
                                CheckEmail = false;
                            }
                            else
                            {
                                CheckEmail = true;
                            }

                        } while (!CheckEmail);


                        string Up_Password;

                        do
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.Write("\n\t Enter password (Min 6 characters) : ");
                            Console.ResetColor();
                            Up_Password = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(Up_Password) || Up_Password.Length < 6)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("\n\t\t Error ! Password must have at least 6 characters ! \n");
                                Console.ResetColor();
                            }
                        }
                        while (string.IsNullOrWhiteSpace(Up_Password) || Up_Password.Length < 6);

                        Us.SignUp(Up_Name, Up_Surname, Up_Username, Up_Email, Up_Password);
                        Thread.Sleep(2000);
                        break;
                    case "4":
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("\n\t\t Exit ! \n");
                        Console.ResetColor();
                        Environment.Exit(0);
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("\n\t\t Error ! Incorrect choice ! \n");
                        Console.ResetColor();
                        Thread.Sleep(2000);
                        break;
                }
            }
            catch (ChoiceExc ex)
            {
                Console.Write(ex.Message);
            }
        }
    }
}