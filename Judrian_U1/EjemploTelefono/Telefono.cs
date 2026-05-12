using System;

namespace Judrian_U1.EjemploTelefono
{
    public class Telefono : IComparable<Telefono>, IEquatable<Telefono>
    {

        private string marca;
        private string modelo;
        private int imei;
        private double preciomxn;
        private int ram;
        private int almacenamiento;
        private string sistemaoperativo;
        private int aniofabricacion;

        public Telefono()
        {

        }
        public Telefono(string marca, string modelo, int imei, double preciomxn, int ram, int almacenamiento, string sistemaoperativo, int aniofabricacion)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.imei = imei;
            this.preciomxn = preciomxn;
            this.ram = ram;
            this.almacenamiento = almacenamiento;
            this.sistemaoperativo = sistemaoperativo;
            this.aniofabricacion = aniofabricacion;
        }
        public Telefono (string marca)
        {
            this.marca = marca;
        }
        public Telefono (int imei)
        {
            this.imei = imei;
        }
        public string Marca
        {
            get => marca;
            set => marca = value;
        }
        public string Modelo
        {
            get => modelo;
            set => modelo = value;
        }
        public int Imei
        {
            get => imei;
            set => imei = value;
        }
        public double Preciomxn
        {
            get => preciomxn;
            set => preciomxn = value;
        }
        public int Ram
        {
            get => ram;
            set => ram = value;
        }
        public int Almacenamiento
        {
            get => almacenamiento;
            set => almacenamiento = value;
        }
        public string Sistemaoperativo
        {
            get => sistemaoperativo;
            set => sistemaoperativo = value;
        }
        public int Aniofabricacion
        {
            get => aniofabricacion;
            set => aniofabricacion = value;
        }
        // Sobrescribe el método ToString para devolver una representación en cadena del objeto Telefono.
        public override string ToString()
        {
            // Construye una cadena con el formato "(imei)marca-modelo $ precioUSD".
            string cad = "(" + imei + ")" + marca + "-" + modelo + " $ " + preciomxn;
            return cad;
        }

        // Implementa la interfaz IComparable<Telefono> para comparar objetos Telefono.+
        public int CompareTo(Telefono other)
        {
            // Compara los objetos Telefono basándose en el precio en mxn.
            int resultado = (int)(this.Preciomxn - other.Preciomxn);
            return resultado;
        }

        // Implementa la interfaz IEquatable<Telefono> para verificar la igualdad entre objetos Telefono.
        public bool Equals(Telefono other)
        {
            // Si el objeto comparado es null, devuelve false.
            if (other is null) return false;

            // Devuelve true si las marcas de ambos objetos son iguales, de lo contrario, devuelve false.
            if (marca == other.marca) return true;
            else return false;
        }
    }
}
