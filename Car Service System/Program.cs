using Car_Service_System;
using System;

class Program
{
    static void Main(string[] args)
    {
        CarService carService = new CarService();

        CheckOil oilService = new CheckOil ();
        CheckBrakes brakeService = new CheckBrakes();
        CheckEngine engineService = new CheckEngine();
        CheckLights lightService = new CheckLights();

        Console.WriteLine("Avtomobil xidmet proqramına xoş gelmisiniz");

        Console.Write("Yağ seviyyesi yoxlansınmı? (y/n): ");
        if (Console.ReadLine().Trim().ToLower() == "y")
            carService.ServiceChain += oilService.CheckOil1;

        Console.Write("Eylec sistemi yoxlansınmı? (y/n): ");
        if (Console.ReadLine().Trim().ToLower() == "y")
            carService.ServiceChain += brakeService.CheckBrakes1;

        Console.Write("Müherrik yoxlansınmı? (y/n): ");
        if (Console.ReadLine().Trim().ToLower() == "y")
            carService.ServiceChain += engineService.CheckEngine1;

        Console.Write("İşıq sistemi yoxlansınmı? (y/n): ");
        if (Console.ReadLine().Trim().ToLower() == "y")
            carService.ServiceChain += lightService.CheckLights1;

        carService.PerformService();

        Console.WriteLine("Xidmet prosesi tamamlandı.");
    }
}
