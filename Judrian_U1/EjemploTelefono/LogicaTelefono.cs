using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.EjemploTelefono
{
    class LogicaTelefono
    {
        /*Tarea telefonos 
        Generar atributos constructores
        tostring compare equals compareto*/
        public LogicaTelefono()
        {
            // Creación de objetos Telefono con diferentes características
            Telefono telefono1 = new Telefono("Apple", "iPhone 13 Pro Max", 123456789, 10099.99, 6, 256, "iOS", 2021);
            Telefono telefono2 = new Telefono("Samsung", "Galaxy S21 Ultra", 987654321, 11099.99, 12, 512, "Android", 2021);
            Telefono telefono3 = new Telefono("Google", "Pixel 6 Pro", 456789123, 8990.99, 12, 256, "Android", 2021);
            Telefono telefono4 = new Telefono("OnePlus", "9 Pro", 789123456, 9690.99, 12, 256, "Android", 2021);
            Telefono telefono5 = new Telefono("Apple", "iPhone 14 Pro", 112233445, 9990.99, 6, 128, "iOS", 2022);
            Telefono telefono6 = new Telefono("Apple", "iPhone 15 Pro Max", 223344556, 11990.99, 8, 256, "iOS", 2023);
            Telefono telefono7 = new Telefono("Xiaomi", "Mi 11 Ultra", 334455667, 10990.99, 12, 256, "Android", 2021);
            Telefono telefono8 = new Telefono("Huawei", "P50 Pro", 445566778, 9990.99, 8, 256, "HarmonyOS", 2021);
            Telefono telefono9 = new Telefono("Sony", "Xperia 1 III", 556677889, 12990.99, 12, 256, "Android", 2021);
            Telefono telefono10 = new Telefono("Motorola", "Edge 30 Pro", 667788990, 7990.99, 12, 256, "Android", 2022);

            // Creación de una lista para almacenar los objetos Telefono
            List<Telefono> telefonitos = new List<Telefono>();
            telefonitos.Add(telefono1);
            telefonitos.Add(telefono2);
            telefonitos.Add(telefono3);
            telefonitos.Add(telefono4);
            telefonitos.Add(telefono5);
            telefonitos.Add(telefono6);
            telefonitos.Add(telefono7);
            telefonitos.Add(telefono8);
            telefonitos.Add(telefono9);
            telefonitos.Add(telefono10);

            // Mostrar todos los teléfonos registrados
            Console.WriteLine("Teléfonos registrados:");
            foreach (Telefono telefono in telefonitos)
            {
                Console.WriteLine(telefono);
            }

            // Filtrar y mostrar teléfonos de una marca específica (Apple en este caso)
            Telefono referencia = new Telefono("Apple");
            Console.WriteLine("\nTeléfonos ordenados por marca:");
            foreach (Telefono telefono in telefonitos)
            {
                if (telefono.Equals(referencia))
                {
                    Console.WriteLine(telefono);
                }
            }

            // Ordenar y mostrar teléfonos por precio (usando el método CompareTo)
            telefonitos.Sort();
            Console.WriteLine("\nTeléfonos ordenados por precio:");
            foreach (Telefono telefono in telefonitos)
            {
                Console.WriteLine(telefono);
            }

            // Ordenar y mostrar teléfonos por IMEI (usando un compare personalizado)
            TelefonoOrdenamientoPorImei ordImei = new TelefonoOrdenamientoPorImei();
            Console.WriteLine("\nTeléfonos ordenados por IMEI:");
            telefonitos.Sort(ordImei);
            foreach (Telefono telefono in telefonitos)
            {
                Console.WriteLine(telefono);
            }
        }
    }
}
