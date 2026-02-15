using System;
using System.Collections.Generic;
using System.Text;

namespace TransporteUrbano
{
    public abstract class Vehiculo
    {
        // Atributos privados
        private string placa;
        private int capacidadPasajeros;
        private double velocidadMaxima;
        private double kilometrosRecorridos;

        // Constructor
        protected Vehiculo(string placa, int capacidad, double velocidad)
        {
            this.placa = placa;
            this.capacidadPasajeros = capacidad;
            this.velocidadMaxima = velocidad;
            this.kilometrosRecorridos = 0; // Inicia en cero
        }

        // Getter para los kilómetros (necesario para el cálculo)
        public double KilometrosRecorridos => kilometrosRecorridos;
        public string Placa => placa;

        // Método propio Vehiculo: Recorrer kilómetros
        public void RecorrerKilometros(double kms)
        {
            if (kms > 0) kilometrosRecorridos += kms;
        }

        // Métodos abstractos
        public abstract double CalcularCostoViaje();
        public abstract void MostrarInformacion();
    }
}
