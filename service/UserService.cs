using _User_One_.context;
using _User_One_.email;
using _User_One_.entity;
using _User_One_.hash;
namespace _User_One_.service
{
    public class UserService
    {
        private Email EmailService;
        private ConsoleDb db;
        public UserService(ConsoleDb database)
        {
            db = database;
            EmailService = new Email();
        }
        public string RandomCode()
        {
            var Code_Random = new Random();
            return Code_Random.Next(100000, 1000000).ToString();
        }
        public User? SignIn(string username, string password)
        {
            var UsernameHash = Hashcode.ToSha256(username.Trim());
            var PasswordHash = Hashcode.ToSha256(password);

            var user = db.Users.FirstOrDefault(x => x.Username == UsernameHash && x.Password == PasswordHash);

            if (user != null)
            {
                return user;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\t\t Error ! Incorrect username or password ! \n");
                Console.ResetColor();
                Thread.Sleep(2000);
                return null;
            }
        }
        public bool SignUp(string surname, string name, string username, string email, string password)
        {
            string RandomCode_ = RandomCode();
            string UsernameHash = Hashcode.ToSha256(username.Trim());
            var PasswordHash = Hashcode.ToSha256(password);

            bool SentEmail = EmailService.Send
            (
                senderemail: "onurrmoskowaa2008@gmail.com",
                apppassword: "hyeeczeqwwjyegek",
                receiveremail: email,
                subject: "Your Confirmation Code",
                body: $"Your confirmation code is : {RandomCode_}"
            );

            if (!SentEmail)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\t\t Email could not be sent !  Incorrect email or app code ! \n");
                Console.ResetColor();
                Thread.Sleep(2000);
                return false;
            }

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("\n\t\t Confirmation code has been sent to your email ! \n");
            Console.ResetColor();
            Thread.Sleep(2000);

            int Attempts = 3;

            while (Attempts > 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("\n\t Enter the confirmation code : ");
                Console.ResetColor();
                string UPConfirmationCode = Console.ReadLine();

                if (UPConfirmationCode == RandomCode_)
                {
                    var NewUser = new User { Name = name, Surname = surname, Username = UsernameHash, Email = email, Password = PasswordHash, Create = DateTime.Now, Update = DateTime.Now, Delete = DateTime.MinValue, IsDeleted = false };
                    db.Users.Add(NewUser);
                    db.SaveChanges();
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.WriteLine($"\n\t\t Sign Up successful ! Welcome, {username} ! \n");
                    Console.ResetColor();
                    Thread.Sleep(2000);
                    return true;
                }
                else
                {
                    Attempts--;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n\t\t Incorrect code ! Try again ! \n");
                    Console.ResetColor();
                    Thread.Sleep(2000);
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\t\t Registration failed ! You entered incorrect code too many times ! \n");
            Console.ResetColor();
            Thread.Sleep(2000);
            return false;

        }
    }
}