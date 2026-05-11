using System;

namespace DesignPatternsSamples.SOLID
{
    // SRP Violated - Report class handling multiple tasks
    public static class SRP_Violated
    {
        public static void Run()
        {
            var r = new Report(); 
            r.Write("Hi"); 
            r.Print(); 
            r.Save();
        }
        // Here you can see that Report class hadnling 3 things at a time which violating the Single Responsibility Principle
        public class Report
        {
            public string Text;
            public void Write(string t) 
            { 
                Text = t; 
            }
            public void Print() 
            { 
                Console.WriteLine(Text); 
            }
            public void Save() 
            { 
                Console.WriteLine("Saved"); 
            }
        }
    }
}
