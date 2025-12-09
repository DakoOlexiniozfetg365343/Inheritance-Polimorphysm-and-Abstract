public static class Task6
{
    public static void Run()
    {
        List<Product> products = new List<Product>()
        {
            new Electronics("Laptop", 1000),
            new Furniture("Chair", 200),
            new Electronics("Smartphone", 800),
            new Furniture("Table", 500)
        };

        foreach(var product in products)
        {
            product.CalculateDiscount();
            Console.WriteLine();
        }
    }

    public abstract class Product
    {
        public abstract void CalculateDiscount();
    }

    public class Electronics : Product
    {
        private double _price;
        
        public string Name{get; set;}

        public double Price
        {
            get => _price;
            set
            {
                if(value < 0) throw  new ArgumentException("Price cannot be negative");
                _price = value;
            }
        }

        public Electronics(string name,double price)
        {
            Name = name;
            if(price < 0 ) throw  new ArgumentException("Price cannot be negative");
            else _price = price;
        }
        
        public override void CalculateDiscount()
        {
            double discount = Price * 0.1;
            Console.WriteLine("Discount for electronics is 10%");
            Console.WriteLine("Your new price is: " + (Price - discount));
            Price -= discount;

        }
    }
    public class Furniture : Product
    {
        private double _price;
        public string Name{get; set;}
        public double Price
        {
            get => _price;
            set
            {
                if(value < 0) throw  new ArgumentException("Price cannot be negative");
                _price = value;
            }
        }

        public Furniture(string name,double price)
        {
            Name = name;
            Price = price;
        }
        
        public override void CalculateDiscount()
        {
            double discount = Price * 0.2;
            Console.WriteLine("Discount for furniture is 20%");
            Console.WriteLine("Your new price is: " + (Price - discount));
            Price -= discount;

        }
    }
}