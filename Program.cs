using System;

public class Program
{
    public static void Main(string[] args)
    {
        HashSet<string> visitors = new HashSet<string>();


        visitors.Add("192.168.1.1");
        visitors.Add("192.168.1.2");
        visitors.Add("192.168.1.1");// Duplicate entry, will not be added again
        visitors.Add("192.168.1.3");

        Console.WriteLine("Visitors count: " + visitors.Count);
        foreach(var visitor in visitors)
        {
            Console.WriteLine(visitor);
        }
        Console.ReadKey();
    }
}