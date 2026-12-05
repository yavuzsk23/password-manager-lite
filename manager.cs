using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.Write("website..");
        string website = Console.ReadLine();

        Console.Write("password..");
        string password = Console.ReadLine();

        File.AppendAllText("passwords.txt",
            website + " - " + password + Environment.NewLine);

        Console.WriteLine("password okey.. ");
    }
}
