using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APS_Eq_4_U1.OpBasicas
{
    class ProgramOpAritmetica
    {
        public ProgramOpAritmetica()
        {
            ExpresionAritmetica expr;

            // instancia el objeto o reserva la memoria y asigna valores iniciales
            expr = new ExpresionAritmetica(3, 4);

            double resultado = expr.Suma();

            Console.WriteLine("El resultado de la suma es: " + resultado);

            resultado = expr.Resta();

            Console.WriteLine("El resultado de la resta es: " + resultado);

            resultado = expr.Multiplicacion();

            Console.WriteLine("El resultado de la multiplicacion es: " + resultado);

            resultado = expr.Division();

            Console.WriteLine("El resultado de la division es: " + resultado);
        }    
    }
}
