namespace _User_One_.exception
{
    class EmailException
    {
        public class eException : Exception
        {
            public eException()
              : base("\n\t\t An error occurred while sending the email ! \n\n")
            {
            }
        }

    }
}
