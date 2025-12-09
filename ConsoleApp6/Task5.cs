public static class Task5
{
    public static void Run()
    {
        Course myCourse = new Course("C++ Beginner", "6 months");
        OnlineCourse myOnlineCourse = new OnlineCourse(
            "C# Pro", 
            "1 day",
            "It is a very useful platform to study C#."
        );

        Console.WriteLine(myCourse);
        Console.WriteLine(myOnlineCourse);
    }

    public class Course
    {
        public string Name { get; set; }
        public string Duration { get; set; }
        
        public Course(string name, string duration)
        {
            Name = name;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"Course: {Name} | Duration: {Duration}";
        }
    }

    public class OnlineCourse : Course
    {
        public string PlatformInfo { get; set; }

        public OnlineCourse(string name, string duration, string platformInfo)
            : base(name, duration)
        {
            PlatformInfo = platformInfo;
        }

        public override string ToString()
        {
            return $"Online Course: {Name} | Duration: {Duration} | Platform: {PlatformInfo}";
        }
    }
}