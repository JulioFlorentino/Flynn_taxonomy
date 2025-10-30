using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISD
{
    internal class SISD
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MODELO SISD");
            Console.WriteLine("Ejecución secuencial: un solo flujo de datos e instrucciones\n");

            double[] data = new double[10_000_000];
            Random rnd = new Random();

            for(int i = 0; i < data.Length; i++)
            {
                data[i] = rnd.NextDouble() * 100.0;

            }

            double[] result = new double[data.Length];

            //iniciar cronometro
            Stopwatch stopwatch = Stopwatch.StartNew();

            //ejecucion de la secuencia

            for (int i = 0; i < data.Length; i++) {
                result[i] = data[i] * 2.5 + 1;            
            }

            stopwatch.Stop();

            Console.WriteLine($"tiempo de ejecucion: {stopwatch.ElapsedMilliseconds} ms ");
            Console.WriteLine("Ejemplos de salida");

            for (int i = 0; i < 5; i++) {

                Console.WriteLine($"Datos: {data[i]}: F2 -> resultado: {result[i]:F2}");
            }
        }
    }
}
