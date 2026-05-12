using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.P8_Carros
{
    class Carro: IEquatable<Carro>, IComparable<Carro>
    {
        private long vin;
        private string marca;
        private int modelo; // año

        public Carro()
        {

        }
        
        public Carro(long vin)
        {
            this.vin = vin;
        }

        public Carro(long vin, string marca, int modelo)
        {
            this.vin = vin;
            this.marca = marca;
            this.modelo = modelo;
        }

        public long Vin
        {
            get => vin;
            set => vin = value;
        }

        public string Marca
        {
            get => marca;
            set => marca = value;
        }

        public int Modelo
        {
            get => modelo;
            set => modelo = value;
        }

        public override string ToString()
        {
            string cad = "(" + vin + ")" + marca + "-" + "Modelo:" + modelo;
            return cad;
        }
        public bool Equals(Carro other)
        {
            if (other is null) return false;
            if(vin == other.vin) return true;
            else return false;
           
        }
        public int CompareTo(Carro other)
        {
            int resultado = (int)(this.Vin - other.Vin);
            //resultado = resultado * -1;
            return resultado;
        }
    }
}
