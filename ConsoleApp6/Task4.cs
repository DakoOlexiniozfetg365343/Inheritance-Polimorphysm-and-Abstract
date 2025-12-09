public static class Task4
{
    public static void Run()
    {
        
    }

    public abstract class Worker
    {
        public abstract void Print();
    }

    public class President : Worker
    {
        public override void Print()
        {
            Console.WriteLine("President print");
        }
    }

    public class Security : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Security print");
        }
    }

    public class Manager : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Manager print");
        }
    }

    public class Engineer : Worker
    {
        public override void Print()
        {
            Console.WriteLine("Engine print");
        }
    }
    
}