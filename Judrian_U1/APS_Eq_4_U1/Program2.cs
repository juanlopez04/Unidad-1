using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APS_Eq_4_U1
{

    class Program2
    {
        /*
        public static void Main(string[] args)
        {
            //arreglo dinamico usando la estructura que nos proporciona c#
            List<Perro> perros;
            perros = new List<Perro>();

            string op;
            string auxiliar1, auxiliar2;
            do
            {
                Console.WriteLine("Deseas agregar un nuevo perro al sistema de adopcion(s/n)?");
                op = Console.ReadLine();
                if (op.Equals("s"))
                {
                    Console.WriteLine("Dame el nombre del perro:");
                    auxiliar1 = Console.ReadLine();
                    Console.WriteLine("Dame el id del Perro:");
                    auxiliar2 = Console.ReadLine();
                    Perro dog = new Perro(auxiliar2, auxiliar1);
                    //Comprobar si la matricula ya existe si si lo hace entonces no se agregara
                    bool bandera = false;
                    for (int i = 0; i < perros.Count; i++)
                    {
                        if (perros[i].Id.Equals(auxiliar2))
                        {
                            bandera = true;
                            break;
                        }
                    }
                    if (bandera)
                    {
                        Console.WriteLine("El id ya existe estas seguro que no estas duplicando la entrada?");
                    }
                    else
                    {
                        perros.Add(dog);
                    }
                }
            }
            while (!op.Equals("n"));
            Console.WriteLine("Gracias por usar el programa!!");
        }
        */
    }
}
