using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Judrian_U1.EjemploMascotas;

namespace Judrian_U1.EjemploPersona
{
    public class Persona
    {
        private int ssn; //social security number
        private string nombre;
        private int edad;
        private bool tiene_mascota;
        private Mascotas mascota;
        #region Constructors
        public Persona()
        {

        }

        public Persona (int ssn, string nombre , int edad, bool tiene_mascota)
        {
            this.ssn = ssn;
            this.nombre = nombre;
            this.edad = edad;
            this.tiene_mascota = tiene_mascota;
        }

        public Persona (int ssn)
        {
            this.ssn = ssn;
        }

        public Persona(int ssn, string nombre, int edad, bool tiene_mascota, Mascotas mascota) : this(ssn, nombre, edad, tiene_mascota)
        {
            this.mascota = mascota;
        }
        #endregion

        #region Propiedades

        public int Ssn
        {
            get => ssn;
            set => ssn = value;
        }

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }

        public int Edad
        {
            get => edad;
            set => edad = value;
        }

        public bool Tiene_mascota
        {
            get => tiene_mascota;
            set => tiene_mascota = value;
        }

        public Mascotas Mascotas
        {
            get => mascota;
            set => mascota = value;

        }
        #endregion

        #region Tostring
        public override string ToString()
        {
            string cad = "(" + ssn + ")-" + nombre + ". Tiene MAscota?" + tiene_mascota;
            return cad;
        }
        #endregion
    }
}
