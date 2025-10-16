namespace UserOne.exception
{
    public class ChoiceException
    {
        public class ChoiceExc : Exception
        {
            public ChoiceExc()
                 : base("\n\t\t Incorrect choice ! \n\n")
            {
            }
        }
    }
}
