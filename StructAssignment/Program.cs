namespace StructAssignment
{
    class Program
    {
        public static void Main(string[] args) {
            //creating an object of type Number
            Number number = new Number();
            //Assigning a value to the property Amount
            number.Amount = 20.5m;
            Console.WriteLine($"The Amount is {number.Amount}");
        
        }

        public  struct Number
        {
            //property Amount  of type decimal
            public decimal Amount {  get; set; }

        }
    }
}
