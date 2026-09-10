using System;
using System.Linq;

namespace ModuloEstadisticaPOO
{
    public class EstadisticaService
    {
        public double MediaAritmetica(double[] muestra)
        {
            if (muestra == null || muestra.Length == 0) return 0;
            return muestra.Average();
        }

        public double VarianzaPoblacional(double[] muestra)
        {
            if (muestra == null || muestra.Length == 0) return 0;
            double prom = MediaAritmetica(muestra);
            double sumaCuadrados = 0;
            foreach (double x in muestra)
            {
                double diff = x - prom;
                sumaCuadrados += diff * diff;
            }
            return sumaCuadrados / muestra.Length;
        }

        public double DesviacionEstandar(double[] muestra)
        {
            return Math.Sqrt(VarianzaPoblacional(muestra));
        }

        public double MediaArmonica(double[] muestra)
        {
            if (muestra == null || muestra.Length == 0 || muestra.Any(x => x == 0)) return 0;
            return muestra.Length / muestra.Sum(x => 1.0 / x);
        }
    }
}
