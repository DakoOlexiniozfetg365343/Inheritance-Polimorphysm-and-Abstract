public static class Task2
{
    public static void Run()
    {
        Kettle myKettle = new Kettle("SinHyiChai3000", "can boil people");
        myKettle.Sound();
        myKettle.Show();
        myKettle.Desc();
        Car myCar = new Car("BristlBack", "Can detect a guy and move in his direction to kill him");
    }

    public class Device(string deviceName, string deviceDescription)
    {
        public string DeviceName { get; set; }
        public string DeviceDescription { get; set; }
        
        public string DeviceSound { get; set; }

        public  void Show()
        {
            Console.WriteLine("Device Name: " + DeviceName);
        }

        public  void Desc()
        {
            Console.WriteLine("Device Description:\n " + DeviceDescription);
        }
        
        public virtual void Sound()
        {
            Console.WriteLine("Device Sound:\n " + DeviceSound);
        }
    }

    public class Kettle : Device
    {
        public Kettle(string kettleName, string kettleDescription)
            : base(kettleName, kettleDescription) 
        { }

        public override void Sound()
        {
            Console.WriteLine("fwheeeeee");
        }
    }
    
    public class Microwave : Device
    {
        public Microwave(string microwaveName, string microwaveDescription)
            : base(microwaveName,microwaveDescription)
        { }
        public override void Sound()
        {
            Console.WriteLine("beep beep beep");
        }
    }
    public class Car : Device
    {
        public Car(string carName, string carDescription)
            : base(carName,carDescription)
        { }
        public override void Sound()
        {
            Console.WriteLine("honk honk");
        }
       
    }
    public class Steamer : Device
    {
        public Steamer(string steamerName, string steamerDescription)
            : base(steamerName,steamerDescription)
        { }
        public override void Sound()
        {
            Console.WriteLine("tooooot");
        }
        
    }
    
    
}