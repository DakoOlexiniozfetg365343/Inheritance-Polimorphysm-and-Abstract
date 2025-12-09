public static class Task1
{
    public static void Run()
    {
        
    }

    public class Money
    {
        private  int _wholeNumber;
        private int _centNumber;
        
        public int WholeNumber {
            get => _wholeNumber;
            set
            {
                if (value < 0) throw new ArgumentException("Whole number must be greater than or equal to zero.");
                else _wholeNumber = value;
            }
        }
        public int CentNumber {
            get => _centNumber;
            set
            {
                if (value < 0 || value > 99) throw new ArgumentException("Cent number must be between 0 and 99.");
                else _centNumber = value;
            }
        }

        protected Money()
        {
            _wholeNumber = 0;
            _centNumber = 0;
        }

        public Money(int wholeNumber, int centNumber)
        {
            if(wholeNumber < 0 || centNumber < 0) throw new ArgumentException("Whole number must be greater than or equal to zero.");
            WholeNumber = wholeNumber;
            CentNumber = centNumber;
        }

        public void PrintAmount()
        {
            if(CentNumber >= 10) Console.WriteLine("Your amount is: " + WholeNumber + "." + CentNumber);
            else Console.WriteLine("Your amount is: " + WholeNumber + ".0" + CentNumber);
        }
    }

    public class Product : Money
    {
        public string ProductName{get; set;}

        public Product(string name) : base()
        {
            ProductName = name;
        }

        public Product(string name, int wholeNumber, int centNumber) : base(wholeNumber, centNumber)
        {
            ProductName = name;
        }
        
        public void ReduceCost(int wholeNumber, int centNumber)
        {
            var totalCents = WholeNumber * 100 + CentNumber;
            var reduceCents = wholeNumber * 100 + centNumber;
            if (totalCents < reduceCents)
                throw new ArgumentException("This number cannot be greater than the whole price");
            totalCents -= reduceCents;
            WholeNumber = totalCents / 100;
            CentNumber = totalCents % 100;
        }
        
    }
}