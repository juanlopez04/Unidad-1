using System;

namespace APS_Eq_4_U1
{
    public class Perro : IEquatable<Perro>
    {
        private string nombre;
        private string id;
        private string color;
        private string raza;
        private double tamaño;
        private int edad;
        private double Peso;
        private int NivelDeEnergía;
        private bool EstáVacunado;


        public Perro(string id, string nombre)
        {
            this.id = id;
            this.nombre = nombre;
        }

        public Perro(string id)
        {
            this.id = id;
        }

        public string Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }


        public string Tostring()
        {
            string cad = "Nombre: " + nombre + "Id: " + id + "Tamaño" + tamaño;

            return cad;
        }

        bool IEquatable<Perro>.Equals(Perro other)
        {
            return this.id.Equals(other.Id);
        }
    }
}
