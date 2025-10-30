using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace MIMD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Modelo MIMD (Multiple Instruction, Multiple Data)");
            Console.WriteLine("Múltiples tareas con distintas instrucciones y distintos datos\n");


            double[] data = new double[10_000_000];

            Random rnd = new Random();

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = rnd.NextDouble() * 100;
            }

            double[] result = new double[data.Length];

            Stopwatch sw = Stopwatch.StartNew();


            //vamos a crear varias tareas 

            int TaskNum = 3;
            int chunk = data.Length / TaskNum;

            Task[] tasks = new Task[TaskNum];


            //tarea 1: Elevar al cuadrado

            tasks[0] = Task.Run(() => {

                for (int i = 0; i < chunk; i++) {
                                  
                result[i] = data[i] * data[i]; 

                }
            });


            //Tarea 2: Multiplicar x10

            tasks[1] = Task.Run(() => {

                for (int i = chunk; i < 2 * chunk; i++)
                {

                    result[i] = data[i] *10;

                }
            });

            //Tarea 3: Sumar

            tasks[2] = Task.Run(() => {

                for (int i = 2 * chunk; i < data.Length; i++)
                {

                    result[i] = data[i] + 5;

                }
            });


            Task.WaitAll(tasks);

            sw.Stop();


            Console.WriteLine($"Tiempo de ejecución: {sw.ElapsedMilliseconds} ms\n");

            Console.WriteLine("Ejemplos de salida:");
            for (int i = 0; i < 6; i++) {

                Console.WriteLine($"Data: {data[i]:F2} -> result: {result[i]:F2}");
            
            }
        }
    }
}
