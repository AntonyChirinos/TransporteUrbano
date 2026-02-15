using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteUrbano
{
    public class BicicletaElectrica : Vehiculo
    {
        public double CostoEnergiaPorKm { get; set; }

        public BicicletaElectrica(string placa, int cap, double vel, double costoE) : base(placa, cap, vel)
        {
            CostoEnergiaPorKm = costoE;
        }

        public override double CalcularCostoViaje() => KilometrosRecorridos * CostoEnergiaPorKm;

        public override void MostrarInformacion() =>
            Console.WriteLine($"[Bici] Placa: {Placa} | Total: ${CalcularCostoViaje():F2}");
    }
}
