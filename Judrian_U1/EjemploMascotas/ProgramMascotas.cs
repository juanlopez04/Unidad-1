using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Judrian_U1.EjemploMascotas
{
    class ProgramMascotas
    {
        public ProgramMascotas() 
        {
            ArrayList mascotas = new ArrayList();

            mascotas.Add(new Mascotas(1, "princesa", "shitzu", "Perro", true, "Sergio", 5 , true, 5, 0.5, "Mancha blanca en el pecho"));

            mascotas.Add(new Mascotas(2, "Darinka", "Husky", "Perro", true, "Juan", 3 , false, 6, 0.5, "Mucho pelomy muy energetica con ojos azules"));

            mascotas.Add(new Mascotas(3, "Mila", "Negro", "Gato", true, "Banda", 5, false, 10, 0.2, "Tiene tres patas"));

            mascotas.Add(new Mascotas(4, "Walter", "Labrador", "Perro", true, "Luis", 3 , false, 20.5, 0.5, "Bien musculoso"));

            mascotas.Add(new Mascotas(5, "Lukas", "shitzu", "Perro", true, "Sergio", 5 , true,9 , 0.3, "Mancha blanca en el pecho"));

            mascotas.Add(new Mascotas(6, "Max", "Labrador", "Perro", true, "Carlos", 4 , true, 28.3, 0.7, "Color chocolate y muy juguetón"));

            mascotas.Add(new Mascotas(7, "Luna", "Siames", "Gato", false, "María", 2 , false, 4.8, 0.3, "Ojos azules y muy cariñosa"));

            mascotas.Add(new Mascotas(8, "Rocky", "Bulldog", "Perro", true, "Andrés", 10 , true, 24.1, 0.6, "Hocico chato y tranquilo"));

            mascotas.Add(new Mascotas(9, "Milo", "Beagle", "Perro", true, "Fernanda", 6 , false, 18.9, 0.5, "Le gusta olfatear todo y es muy activo"));

            mascotas.Add(new Mascotas(10, "Nala", "Persa", "Gato", false, "Javier", 5 , true, 5.6, 0.4, "Pelaje largo y muy elegante"));


            Console.WriteLine("Mascotas registradas");
        

            foreach (Mascotas mascota in mascotas)
            {
                Console.WriteLine(mascota);
            }

            
            double pesoLimite = 5;
            Console.WriteLine("\nMascotas con menos de " + pesoLimite + " Kilos\n");

            foreach (Mascotas mascota in mascotas)
            {
                if (mascota.Peso<=pesoLimite)
                {
                    Console.WriteLine(mascota);
                }
            }

            int edadReferencia = 3;
            Console.WriteLine("\nMascotas con menos de " + edadReferencia + " años\n");

            foreach (Mascotas mascota in mascotas)
            {
                if (mascota.Edad <= edadReferencia)
                {
                    Console.WriteLine(mascota);
                }
            }

            double tamanioReferencia =0.5;
            Console.WriteLine("\nMascotas con menos de " + tamanioReferencia + " metros\n");

            foreach (Mascotas mascota in mascotas)
            {
                if (mascota.Tamanio <= tamanioReferencia)
                {
                    Console.WriteLine(mascota);
                }
            }
            Console.WriteLine("\nMascotas que son Perros:\n");

            foreach (Mascotas mascota in mascotas)
            {
                if (mascota.Especie == "Perro")
                {
                    Console.WriteLine(mascota);
                }
            }

            Console.WriteLine("\nMascotas que NO tienen chip:\n");

            foreach (Mascotas mascota in mascotas)
            {
                if (mascota.Tiene_chip == false)
                {
                    Console.WriteLine(mascota);
                }
            }

            Console.WriteLine("\nMascotas que NO tienen cartilla:\n");

            foreach (Mascotas mascota in mascotas)
            {
                if (!mascota.Tiene_cartilla)
                {
                    Console.WriteLine(mascota);
                }
            }
            Console.WriteLine("\nMascotas del cuidador Sergio:\n");

            foreach (Mascotas mascota in mascotas)
            {
                if (mascota.Nombre_cuidador == "Sergio")
                {
                    Console.WriteLine(mascota);
                }
            }           
        }
    }
}
