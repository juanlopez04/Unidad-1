using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Judrian_U1.EjemploMascotas;

namespace Judrian_U1.EjemploPersona
{
    public class GestionPersonas
    {
        public GestionPersonas()
        {//Logica

            Persona pp1 = new Persona();

            pp1.Ssn = 123456;
            pp1.Nombre = "Jose";
            pp1.Edad = 16;
            pp1.Tiene_mascota = true;

            Mascotas mascotita = new Mascotas(1, "princesa", "shitzu", "Perro", true, "Sergio", 5, true, 5, 0.5, "Mancha blanca en el pecho");

            pp1.Mascotas = mascotita;
        }
    }
}
