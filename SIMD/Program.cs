using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics; //sin esto no funciona Vector (Por si algun dia entro de nuevo)

namespace SIMD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MODELO SIMD (Single Instruction, Multiple Data)");
            Console.WriteLine("Una instrucción aplicada a múltiples datos simultáneamente\n");


            double[] data = new double[10_000_000];

            Random rnd = new Random();

            for (int i = 0; i < data.Length; i++) {
                data[i] = rnd.NextDouble() * 100;
            }

            double[] result = new double[data.Length];

            Stopwatch sw = Stopwatch.StartNew();

            //definimos el vector y su tamaño
            int vectorSize = Vector<double>.Count;
            Vector<double> multiplicador = new Vector<double>(2.5);
            Vector<double> Adition = new Vector<double>(1.0);


            // Procesamiento

            for (int i = 0; i <= data.Length - vectorSize; i += vectorSize) {

                Vector<double> vDatos = new Vector<double>(data, i);
                Vector<double> vResultado = vDatos * multiplicador + Adition;
                vResultado.CopyTo(result, i);

            }

            sw.Stop();

            Console.WriteLine($"Tiempo de ejecución (SIMD): {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"Tamaño de vector SIMD: {vectorSize}");
            Console.WriteLine("\nEjemplos de salida:");
            for (int j = 0; j < 5; j++) {
                Console.WriteLine($"Dato: {data[j]:F2} -> Resultado: {result[j]:F2}");
            }
        }
    }
}
