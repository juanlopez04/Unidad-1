using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.P8_Carros
{
    class CarroOrdenamientoPorMarca : IComparer<Carro>
    {
        public int Compare(Carro x, Carro y)
        {
            int v= x.Marca.CompareTo(y.Marca);
            return v;
        }

        //ordenar por modelo

        
    }
}
