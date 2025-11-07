using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    internal class Ejercicio3
    {
        List<String> Nombres = new List<String>();

        public void run()
        {
            Console.WriteLine("Bienvenido al Ejercicio 3");
            CalcularLetras();
        }

        public void CalcularLetras()
        {

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Ingrese el nombre " + (i + 1) + ": ");
                String nombre = Console.ReadLine();
                Nombres.Add(nombre);
            }

            Console.WriteLine("El nombre con mayor cantidad de letras es: " + Nombres.Max());
            Console.WriteLine("El nombre con menor cantidad de letras es: " + Nombres.Min());
        }

        /*
        3. Dado una lista de nombres de estudiantes, imprimir el que tenga más letras, y el que
        tenga menos letras de todos.
        */
    }
}
