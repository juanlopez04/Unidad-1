using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.P8_Carros
{
    class Logica_Carro
    {
        public Logica_Carro()
        {
            /*
            Carro carro1 = new Carro(25,"Toyota",);
            Carro carro2 = new Carro(30,"",);
            Carro carro3 = new Carro(28);
            */
            Carro carro1 = new Carro(25, "Toyota", 2020);
            Carro carro2 = new Carro(30, "Honda", 2021);
            Carro carro3 = new Carro(28, "Nissan", 2019);
            

            List<Carro> carritos = new List<Carro>();
            carritos.Add(carro1);
            carritos.Add(carro2);
            carritos.Add(carro3);

            //carritos.Sort();

            CarroOrdenamientoPorMarca ordMarca = new CarroOrdenamientoPorMarca();
            carritos.Sort(ordMarca);

            // sort ordena por el identificador y el otro sort ordena por el que nosotros definimos
            foreach (Carro c in carritos)
            {
                Console.WriteLine(c);
            }

            Console.WriteLine("\nOrdenamiento por Modelo\n");
            OrdenamientoPorModelo ordModelo = new OrdenamientoPorModelo();
            carritos.Sort(ordModelo);

            foreach (Carro c in carritos)
            {
                Console.WriteLine(c);
            }
            Console.WriteLine("+-------------------------+");
        }
    }
}
