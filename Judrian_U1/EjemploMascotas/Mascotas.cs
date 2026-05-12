using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.EjemploMascotas
{
    public class Mascotas
    {
        #region Declaracion de variables
        private int id_mascota;
        private string nombre;
        private string raza;
        private string especie;
        private bool tiene_cartilla;
        private string nombre_cuidador;
        private int edad;
        private bool tiene_chip;
        private double peso;
        private double tamanio;
        private string rasgo_distintivo;
        #endregion
        #region Constructores
        public Mascotas(int id_mascota, 
            string nombre, 
            string raza, 
            string especie, 
            bool tiene_cartilla, 
            string nombre_cuidador, 
            int edad, 
            bool tiene_chip, 
            double peso, 
            double tamanio, 
            string rasgo_distintivo)
        {
            this.id_mascota = id_mascota;
            this.nombre = nombre;
            this.raza = raza;
            this.especie = especie;
            this.tiene_cartilla = tiene_cartilla;
            this.nombre_cuidador = nombre_cuidador;
            this.edad = edad;
            this.tiene_chip = tiene_chip;
            this.peso = peso;
            this.tamanio = tamanio;
            this.rasgo_distintivo = rasgo_distintivo;
        }
        #endregion

        public override string ToString()
        {
            string temporal = "(" + id_mascota + ")" + nombre + " Cuidador: " + nombre_cuidador;
            return temporal;
        }

        //propiedades inicia con mayuscula pero dentro se debe de usar la variable como es originalmente
        #region Propiedades
        public double Peso
        {
            get => peso;
            set => peso = value;
        }
        public int Edad
        {
            get => edad;
            set => edad = value;
        }
        public double Tamanio
        {
            get => tamanio;
            set => tamanio = value;
        }

        public string Raza
        {
            get => raza;
            set => raza = value;
        }

        public string Especie
        {
            get => especie;
            set => especie = value;
        }

        public bool Tiene_cartilla
        {
            get => tiene_cartilla;
            set => tiene_cartilla = value;
        }

        public string Nombre_cuidador
        {
            get => nombre_cuidador;
            set => nombre_cuidador = value;
        }

        public bool Tiene_chip
        {
            get => tiene_chip;
            set => tiene_chip = value;
        }

        public string Rasgo_distintivo
        {
            get => rasgo_distintivo;
            set => rasgo_distintivo = value;
        }
        #endregion

    }
}
