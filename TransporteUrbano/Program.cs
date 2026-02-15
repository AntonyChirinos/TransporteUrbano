//Antony Chirinos
//======================Transporte Urbano=========================
using System;
using System.Collections.Generic;
using TransporteUrbano;

class Program
{
    static void Main(string[] args)
    {
        // DATOS DEL ALUMNO
        string nombreAlumno = "Antony Chirinos";
        string numeroCuenta = "20231002874";

        Console.WriteLine("========================================");
        Console.WriteLine($"Alumno: {nombreAlumno}");
        Console.WriteLine($"Cuenta: {numeroCuenta}");
        Console.WriteLine("========================================\n");

        // 1. Instanciar vehículos
        var bus = new BusUrbano("BUS-808", 40, 80, 2.50);
        var taxi = new Taxi("TX-2026", 4, 100, 5.00, 1.50);
        var bici = new BicicletaElectrica("BICI-404", 1, 25, 0.50);

        List<Vehiculo> flota = new List<Vehiculo> { bus, taxi, bici };

        // 2. Simular Viaje 1: 10 Kilómetros
        Console.WriteLine("--- Simulando Viaje 1 (10 km) ---");
        foreach (var v in flota) v.RecorrerKilometros(10);

        // 3. Simular Viaje 2: 30 Kilómetros
        Console.WriteLine("--- Simulando Viaje 2 (30 km) ---");
        foreach (var v in flota) v.RecorrerKilometros(30);

        // 4. Mostrar Resultados Finales (Total 40km)
        Console.WriteLine("\nCOSTOS TOTALES ACUMULADOS:");
        foreach (var v in flota)
        {
            v.MostrarInformacion();
        }
    }
}
