using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Judrian_U1.p10_CarroHerencia;
namespace Judrian_U1.p10_CarrosHerencia
{
    class LogicaCarro
    {
        public LogicaCarro() { Carro carro1 = new CarroAutomatico(10); Carro carro2 = new CarroManual(10); Carro carro3 = new CarroAutomatico(9); carro1.Arrancar(); carro2.Arrancar(); carro3.Arrancar(); }
    }
}
