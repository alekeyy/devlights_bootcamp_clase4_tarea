using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    internal class Ejercicio2
    {
        List<int> Edades = new List<int>();

        public void run()
        {
            Console.WriteLine("Bienvenido al Ejercicio 2");
            CalcularEdades();
        }
        public void CalcularEdades()
        {

            for (int i = 0; i < 20; i++)
            {
                Console.WriteLine("Ingrese la edad " + (i + 1) + ": ");
                int nota = int.Parse(Console.ReadLine());
                Edades.Add(nota);
            }

            int acum = 0;
            foreach (int edad in Edades)
            {
                if(edad >= 18)
                {
                    acum++;
                }
            }

            Console.WriteLine("Un total de " + acum + " es mayor de edad, y, un total de " + (20 - acum) + " son menores de edad.");
        }

            /*

            2. Dada las edades de 20 personas guardadas en una lista, imprimir por pantalla
            cuántos son mayores de edad y cuántos no.
            */
        }
}
