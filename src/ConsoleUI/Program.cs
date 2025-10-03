namespace ConsoleUI;
using System;
using VideoRentalLibrary;
class Program
{
    static void Main(string[] args)
    {
        DVD piratesOfTheCaribbean = new DVD("Pirates of the Caribbean", "Action/Adventure");
        
        Console.WriteLine("Fee for returned the same day, since I didn't like it: " + 
            piratesOfTheCaribbean.Rent().ReturnAndCalculateFee(new DateOnly()));

        Console.WriteLine("Fee for returned late because I lost it: " +
            piratesOfTheCaribbean.Rent().ReturnAndCalculateFee(new DateOnly().AddDays(18)));

        VHSTape christmasCracker = new VHSTape("Christmas Cracker; Smiling Caravan", "Childrens/Animation");

        Console.ReadLine();
    }
}
