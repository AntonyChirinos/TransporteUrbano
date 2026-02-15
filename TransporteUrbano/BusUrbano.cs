using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteUrbano
{
    public class BusUrbano : Vehiculo
    {
        public double TarifaPorKm { get; set; }

        public BusUrbano(string placa, int cap, double vel, double tarifa) : base(placa, cap, vel)
        {
            TarifaPorKm = tarifa;
        }

        public override double CalcularCostoViaje() => KilometrosRecorridos * TarifaPorKm;

        public override void MostrarInformacion() =>
            Console.WriteLine($"[Bus] Placa: {Placa} | Total: ${CalcularCostoViaje():F2}");
    }
}
