using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.IntroHerencia
{
     class Alumno: Persona
    {
       public Alumno(string nombre)
            : base(nombre)
        {
        }
        
        public override void Saludar()
        {
            Console.WriteLine("Hola, mi nombre es" + this.Nombre);
        }
        
       
    }
}
