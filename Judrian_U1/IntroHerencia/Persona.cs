using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Judrian_U1.EjemploMascotas;
using Judrian_U1.P8_Carros;

namespace Judrian_U1.IntroHerencia
{
    class Persona
    {
        private string nombre;

        public Persona()
        {
        }
        public Persona(string nombre)
        {
            this.nombre = nombre;
        }

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }
        public override string ToString()
        {
            return "Persona: " + nombre;
        }

        public virtual void Saludar()
        {
        }
    }
}
