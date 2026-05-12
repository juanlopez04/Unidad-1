using System;

namespace Judrian_U1.EjemploAlumnos
{
    public class Alumno: IEquatable<Alumno>
    {
        private int matricula;
        private string nombre;
        private double promedio;

        #region Constructores
        

        public Alumno(int matricula)
        {
            this.matricula = matricula;
        }

        public Alumno(int matricula, string nombre, double promedio)
        {
            this.matricula = matricula;
            this.nombre = nombre;
            this.promedio = promedio;
        }
        #endregion

        public int Matricula
        {
            get => matricula;
            set => matricula = value;
        }

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }

        public double Promedio
        {
            get => promedio;
            set => promedio = value;
        }

        public override string ToString()
        {
            string cad = "(" + matricula + ")" + nombre + "Promedio:" + promedio;
            return cad;
        }

        public bool Equals(Alumno other)
        {
            if (other == null) return false;
            return this.matricula == other.matricula;
        }

    }
}
