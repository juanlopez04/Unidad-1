using System;
using System.Collections.Generic;

namespace APS_Eq_4_U1
{
    class Program4
    {
        private List<Perro> perros = new List<Perro>();
        public Program4()
        {
            //arreglo dinamico usando la estructura que nos proporciona c#
            //menu
            string op;
            do
            {
                ImprimeMenu();
                op = Console.ReadLine();
                string id;
                switch (op)
                {
                    case "1": //Agregar
                        AgregarPerro(perros);
                        break;
                    case "2": //Modificar
                        Console.WriteLine("Dame el ID del perro que deseas modificar:");
                        id = Console.ReadLine();
                        Console.WriteLine("Dame el nuevo nombre del perro:");
                        string nuevoNombre = Console.ReadLine();
                        ModificarNombrePerro(id, nuevoNombre);
                        break;
                    case "3": //Consultar
                        Console.Write("\nDame el ID del perro que deseas buscar: ");
                        id = Console.ReadLine();
                        VerificarNombre(id);

                        break;
                    case "4": //Eliminar
                        break;
                    case "5": //Salir
                        Console.WriteLine("Gracias por usuar nuestro programa");
                        break;
                    default:
                        Console.WriteLine("Opcion invalida");
                        break;
                }


            }
            while (!op.Equals("5"));
            Console.WriteLine("Gracias por usar el programa!!");
        }
        public void AgregarPerro(List<Perro> perros)
        {
            Perro dog;
            string auxiliar1, auxiliar2;
            Console.WriteLine("Dame el nombre del perro:");
            auxiliar1 = Console.ReadLine();
            bool resultado;

            do
            {
                Console.WriteLine("Dame el id del Perro:");
                auxiliar2 = Console.ReadLine();
                resultado = Iddisponible(auxiliar2, perros);

                if (resultado)
                {
                    Console.WriteLine("El id ya existe. Estas seguro que no estas duplicando la entrada?");
                }

            } while (resultado);

            dog = new Perro(auxiliar2, auxiliar1);

            perros.Add(dog);

            Console.WriteLine("Perro '{auxiliar1}' con ID '{auxiliar2}' agregado exitosamente!");
        }
        public bool Iddisponible(string id, List<Perro> perros)
        {
            bool bandera = false;
            for (int i = 0; i < perros.Count; i++)
            {
                if (perros[i].Id.Equals(id))
                {
                    bandera = true;
                    break;
                }
            }
            return bandera;
        }

        public Perro BuscarPerroPorId(string id)
        {
            for (int i = 0; i < perros.Count; i++)
            {
                if (perros[i].Id.Equals(id))
                {
                    return perros[i];
                }
            }
            return null;
        }
        public void ModificarNombrePerro(string id, string nuevoNombre)
        {
            Perro perro = BuscarPerroPorId(id);

            if (perro != null)
            {
                string nombreAnterior = perro.Nombre;
                perro.Nombre = nuevoNombre;

                Console.WriteLine("✓ Nombre modificado exitosamente");
                Console.WriteLine($"  Nombre anterior: {nombreAnterior}");
                Console.WriteLine($"  Nombre nuevo: {perro.Nombre}");


                VerificarNombre(id);
            }
            else
            {
                Console.WriteLine("No se encontró un perro con ID '{id}'.");
            }
        }

        // Imprimir el nombre del perro seleccionado y verificar su información
        public void VerificarNombre(string id)
        {
            Perro perro = BuscarPerroPorId(id);
            if (perro != null)
            {
                Console.WriteLine($"  ID: {perro.Id}");
                Console.WriteLine($"  Nombre actual: {perro.Nombre}");
            }
            else
            {
                Console.WriteLine("No se encontró un perro con esa ID");
            }
        }
        public void ImprimeMenu()
        {

            Console.WriteLine("Selecciona la opcion de la lista deseada:");
            Console.WriteLine("1. Ingresar un perro");
            Console.WriteLine("2. Modificar un perro");
            Console.WriteLine("3. Consultar un perro");
            Console.WriteLine("4. Eliminar un perro");
            Console.WriteLine("5. Salir");

            Console.Write("Opción: ");
        }
    }
}