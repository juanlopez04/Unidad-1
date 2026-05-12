using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.NumComplejos
{
    class ProgramOpNumComplejos
    {
        public ProgramOpNumComplejos()
        {
            NumeroComplejo z1 = new NumeroComplejo(2, 3);
            NumeroComplejo z2 = new NumeroComplejo(3, 4);

            NumeroComplejo zr = z1.Suma(z2);

            Console.WriteLine(zr);

            NumeroComplejo zrr = z1.Resta(z2);

            Console.WriteLine(zrr);

        }
    }
}
