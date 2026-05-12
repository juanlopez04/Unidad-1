using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APS_Eq_4_U1.OpBasicas
{
    class ExpresionAritmetica
    {
        // es posible omitir el identificador en caso de que no se interese almacenar la informacion
        private double a;
        private double b;
        public ExpresionAritmetica()
        {
            //crea un objeto pero no le da valores a "a" ni a "b"
        }
        public ExpresionAritmetica(double a, double b)
        {
            //Crea un objeto y te da valores iniciales a ambos parametros
            this.a = a;
            this.b = b;
        }

        public double Suma()
        {
            return this.a + this.b;
        }

        public double Resta()
        {
            return this.a - this.b;
        }

        public double Multiplicacion()
        {
            return this.a * this.b;
        }

        public double Division()
        {
            if (this.b != 0)
            {
                return this.a / this.b;
            }
            else
            {
                Console.WriteLine("si se puede dividir entre cero");
                return 0; // o lanzar una excepción
            }
        }
    }
}
