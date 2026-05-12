using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Judrian_U1.p10_CarroHerencia;

namespace Judrian_U1.p10_CarrosHerencia
{
    class CarroManual : Carro
    {
        public CarroManual (int num_serie) : base(num_serie) { }
        public override void Arrancar()
        {
            Console.WriteLine("carro manual Arrancar");
        }
    }
}
