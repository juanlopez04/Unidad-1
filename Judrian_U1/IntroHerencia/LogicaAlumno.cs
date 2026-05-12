using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.IntroHerencia
{
    class LogicaAlumno
    {

        public LogicaAlumno()
        {

            Persona pLuis;
            pLuis = new Alumno("Luis");

            pLuis.Saludar();
        }
    }
}
