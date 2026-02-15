using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteUrbano
{
    public class Taxi : Vehiculo
    {
        public double TarifaBase { get; set; }
        public double TarifaPorKm { get; set; }

        public Taxi(string placa, int cap, double vel, double baseT, double kmT) : base(placa, cap, vel)
        {
            TarifaBase = baseT;
            TarifaPorKm = kmT;
        }

        public override double CalcularCostoViaje() => TarifaBase + (KilometrosRecorridos * TarifaPorKm);

        public override void MostrarInformacion() =>
            Console.WriteLine($"[Taxi] Placa: {Placa} | Total: ${CalcularCostoViaje():F2}");
    }
}
