using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Ejercicios
{
    internal class Ejercicio1
    {
        List<int> Notas = new List<int>();
        double promedio;

        public void run()
        {
            Console.WriteLine("Bienvenido al Ejercicio 1");
            CalcularPromedio();
        }
        public void CalcularPromedio() {

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Ingrese la nota " + (i + 1) + ": ");
                int nota = int.Parse(Console.ReadLine());
                Notas.Add(nota);
            }
            double acum = 0;
            foreach (int nota in Notas) {
                Console.WriteLine("Nota: " + nota);
                acum += nota;
            }

            double promedio = acum / 10;
            Console.WriteLine("El promedio de las notas es: " + promedio);
        }
        /*
        
        Dado que se tiene almacenado en una lista, los resultados de los últimos 10
        exámenes de un alumno, calcular su promedio y mostrar por pantalla las 10 notas de
        los exámenes y el promedio resultante.
        */
    }
}
