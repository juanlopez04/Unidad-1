using System;

namespace Judrian_U1.EjemploTenis
{
    class Teni : IEquatable<Teni>, IComparable<Teni>
    {
        private int id;
        private string marca;
        private double talla;

        #region Constructores
        public Teni() { }

        public Teni(int id)
        {
            this.id = id;
        }

        public Teni(string marca)
        {
            this.marca = marca;
        }

        public Teni(int id, string marca, double talla)
        {
            this.id = id;
            this.marca = marca;
            this.talla = talla;
        }
        #endregion

        #region Propiedades
        public int Id
        {
            get => id;
            set => id = value;
        }

        public string Marca
        {
            get => marca;
            set => marca = value;
        }

        public double Talla
        {
            get => talla;
            set => talla = value;
        }
        #endregion

        public override string ToString()
        {
            string temporal = "(" + id + ")" + marca + " Talla: " + talla;
            return temporal;
        }

        public bool Equals(Teni other)
        {
            if (other is null) return false;
            if (marca == other.marca) return true;
            else return false;
        }
        public int CompareTo(Teni other)
        {
            if (other == null) return 1;
            return this.Talla.CompareTo(other.Talla); 
        }

    }
}
