using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.NumComplejos
{
    class NumeroComplejo
    {
        private double parte_real;
        private double parte_imaginaria;

        public NumeroComplejo (double parte_real, double parte_imaginaria)
        {
            this.parte_real = parte_real;
            this.parte_imaginaria = parte_imaginaria;
        }

        public NumeroComplejo ()
        {

        }

        public double ParteReal
        {
            get { return parte_real; }
            set { parte_real = value; }
        }

        public double ParteImaginaria
        {
            get { return parte_imaginaria; }
            set { parte_imaginaria = value; }
        }

        public NumeroComplejo Suma(NumeroComplejo otro)
        {
            double rReal = this.ParteReal + otro.ParteReal;
            double rImaginaria = this.ParteImaginaria + otro.ParteImaginaria;

            NumeroComplejo temporal = new NumeroComplejo(rReal, rImaginaria);

            return temporal;
        }

        public override string ToString()
        {
            if (parte_imaginaria >= 0)
                return ParteReal + " + " + ParteImaginaria + "i";
            else
                ParteImaginaria = ParteImaginaria * -1; // Convierte en positivo
            return ParteReal + " - " + ParteImaginaria + "i";   
        }
        //Resta 
        public NumeroComplejo Resta(NumeroComplejo otro)
        {
            double rReal = this.ParteReal - otro.ParteReal;
            double rImaginaria = this.ParteImaginaria - otro.ParteImaginaria;
            NumeroComplejo temporal = new NumeroComplejo(rReal, rImaginaria);
            return temporal;
        }

        

        
    }
}
