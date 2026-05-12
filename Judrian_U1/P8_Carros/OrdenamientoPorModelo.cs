using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.P8_Carros
{
    class OrdenamientoPorModelo : IComparer<Carro>
    {
        public int Compare(Carro x, Carro y)
        {
            int v = x.Modelo - y.Modelo;
            return v;
        }
    }
}
