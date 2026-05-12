using System;
using System.Collections;
using System.Collections.Generic;

namespace Judrian_U1.EjemploTenis
{
    class LogicaTeni
    {
        public LogicaTeni()
        {
            List<Teni> tenis = new List<Teni>();

            tenis.Add(new Teni(1, "Nike", 42.5));
            tenis.Add(new Teni(2, "Adidas", 40));
            tenis.Add(new Teni(3, "Puma", 41));
            tenis.Add(new Teni(4, "Adidas", 39.5));
            tenis.Add(new Teni(5, "New Balance", 43));
            tenis.Add(new Teni(6, "Adidas", 38));
            tenis.Add(new Teni(7, "Nike", 44));
            tenis.Add(new Teni(8, "Puma", 40.5));
            Console.WriteLine("Tenis registrados");
            foreach (Teni teni in tenis)
            {
                Console.WriteLine(teni);
            }

            double tallaReferencia = 40;
            Console.WriteLine("\nTenis con talla mayor a " + tallaReferencia + "\n");
            foreach (Teni teni in tenis)
            {
                if (teni.Talla >= tallaReferencia)
                {
                    Console.WriteLine(teni);
                }
            }

            Teni referencia = new Teni("Adidas"); 
            Console.WriteLine("\nTenis con la marca 'Adidas':\n");
            foreach (Teni teni in tenis)
            {
                if (teni.Equals(referencia))
                {
                    Console.WriteLine(teni);
                }
            }
            
            tenis.Sort();
            Console.WriteLine("\nTenis ordenados por Talla:");
            foreach (Teni teni in tenis)
            {
                Console.WriteLine(teni);
            }
            
        }
    }
    
}
