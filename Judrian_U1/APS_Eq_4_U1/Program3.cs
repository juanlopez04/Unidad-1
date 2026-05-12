using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace APS_Eq_4_U1
{
    
    class Program3
    {
       
        private List<Perro> perros = new List<Perro>();
        public Program3()
        {
            //arreglo dinamico usando la estructura que nos proporciona c#
            //menu
            string op;
            do
            {
                // Si presionas s se abre un menu para agregar un perro
                // Si presionas n se cierra el programa
                // Si presionas m se abre un menu para modificar el nombre de un perro
                // Si presionas b se abre un menu para buscar el nombre de un perro por id
                Console.WriteLine("Deseas agregar un nuevo perro al sistema de adopcion(s/n) o deseas modificar el nombre de algun perro?(m) Quieres Buscar el nombre de algun perro por id? (b)");
                op = Console.ReadLine();
                if (op.Equals("s"))
                {
                    
                    AgregarPerro(perros);
                }

                else if (op.Equals("m"))
                {
                    Console.WriteLine("Dame el ID del perro que deseas modificar:");
                    string id = Console.ReadLine();
                    Console.WriteLine("Dame el nuevo nombre del perro:");
                    string nuevoNombre = Console.ReadLine();
                    ModificarNombrePerro(id, nuevoNombre);
                    

                }
                else if (op.Equals("b"))
                {
                    Console.Write("\nDame el ID del perro que deseas buscar: ");
                    string id = Console.ReadLine();
                    VerificarNombre(id);
                }
            }
            while (!op.Equals("n"));
            Console.WriteLine("Gracias por usar el programa!!");
        }
        public void AgregarPerro(List<Perro>perros)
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

            Console.WriteLine($"Perro '{auxiliar1}' con ID '{auxiliar2}' agregado exitosamente!");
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
        // Modificar el nombre del perro con un id específico

        //imprimir el nombre de el perro seleccionado

        public Perro BuscarPerroPorId(string id)
        {
            foreach (var perro in perros)
            {
                if (perro.Id.Equals(id))
                {
                    return perro;
                }
            }
            return null;
        }
        public void ModificarNombrePerro(string id, string nuevoNombre)
        {
            Console.WriteLine("\n--- MODIFICACIÓN DE NOMBRE ---");

            Perro perro = BuscarPerroPorId(id);

            if (perro != null)
            {
                string nombreAnterior = perro.Nombre;
                perro.Nombre = nuevoNombre;

                Console.WriteLine("✓ Nombre modificado exitosamente");
                Console.WriteLine($"  Nombre anterior: {nombreAnterior}");
                Console.WriteLine($"  Nombre nuevo: {perro.Nombre}");

                // Verificar automáticamente el cambio
                Console.WriteLine("\nVerificando el cambio...");
                VerificarNombre(id);
            }
            else
            {
                Console.WriteLine($"❌ No se encontró un perro con ID '{id}'.");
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
                Console.WriteLine("✓ VERIFICACIÓN EXITOSA");
            }
            else
            {
                Console.WriteLine("No se encontró un perro con esa ID");
            }
        }
    }
}