using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Judrian_U1.EjemploTelefono
{
    class TelefonoOrdenamientoPorImei : IComparer<Telefono>    
    {
        // Este método compara dos objetos de tipo Telefono basándose en su propiedad Imei.
        // Devuelve un valor negativo si el Imei del primer objeto es menor que el del segundo,
        // un valor positivo si es mayor, y 0 si son iguales.<
        public int Compare(Telefono x, Telefono y)
        {
            int v = x.Imei.CompareTo(y.Imei);
            return v;
        }
    }
}
