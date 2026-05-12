using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;


namespace Judrian_U1.EjemploAlumnos
{
    class ProgramAlumno
    {
        public ProgramAlumno()
        {
            Alumno alumno = new Alumno(123, "Sergio", 8.5);
            Console.WriteLine(alumno);
        }
    }
}
