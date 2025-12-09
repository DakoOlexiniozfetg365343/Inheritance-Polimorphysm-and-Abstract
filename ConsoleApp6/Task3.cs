using System.Globalization;

public static class Task3
{
    public static void Run()
    {
        
    }

    public class MusicalInstrument(string name,string desc)
    {
        public string InstrumentName { get; set; }
        public string InstrumentDescription { get; set; }

        public virtual void Sound()
        {
            Console.WriteLine("Instrument sound " + "Sound...");
        }

        public virtual void History()
        {
            Console.WriteLine("Instrument history " + "history...");
        }

        public void Show()
        {
            Console.WriteLine("Instrument name: " + InstrumentName);
        }

        public void Desc()
        {
            Console.WriteLine("Instrument description:\n " + InstrumentDescription);
        }
    }

    public class Violin : MusicalInstrument
    {
        public Violin(string name,string desc) : base(name,desc){}

        public override void Sound()
        {
            Console.WriteLine("vreeee—viiiing—vreee");
        }

        public override void History()
        {
            Console.WriteLine("The violin appeared in the early 16th century in Northern Italy." +
                              "\nIt quickly became one of the most expressive musical instruments because\n" +
                              " it can imitate both soft singing and very emotional, sharp sounds.");
        }
    }
    public class Trombone : MusicalInstrument
    {
        public Trombone(string name,string desc) : base(name,desc){}

        public override void Sound()
        {
            Console.WriteLine("bwAAAH–bruuuuh");
        }

        public override void History()
        {
            Console.WriteLine("The trombone was developed in the 15th century and was " +
                              "originally called the “sackbut.”\nIt became popular in churches," +
                              " military music, and later in jazz.");
        }
    }
    public class Ukulele : MusicalInstrument
    {
        public Ukulele(string name,string desc) : base(name,desc){}

        public override void Sound()
        {
            Console.WriteLine("pling–pling–ting–ting");
        }

        public override void History()
        {
            Console.WriteLine("The ukulele was created in Hawaii in the late 19th century," +
                              " inspired by small Portuguese guitars brought by sailors..");
        }
    }
    public class Cello : MusicalInstrument
    {
        public Cello(string name,string desc) : base(name,desc){}

        public override void Sound()
        {
            Console.WriteLine("wooooh—vummmmm");
        }

        public override void History()
        {
            Console.WriteLine("The cello was developed in the 1500s in Italy as part of the violin family." +
                              "\nIts deep, warm sound is often compared to the human voice.");
        }
    }
    
}