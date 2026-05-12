using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.p10_CarroHerencia
{
    class Carro
    {
        private int num_serie;

        public int NumSerie{get => num_serie;set{if (value > 0){num_serie = value;}else{}}}

        public Carro(int num_serie){NumSerie = num_serie;}
        public virtual void Arrancar() { Console.WriteLine("encender carro"); }
    }
}
