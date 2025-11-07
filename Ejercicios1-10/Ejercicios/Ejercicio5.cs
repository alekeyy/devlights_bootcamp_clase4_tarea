
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    internal class Ejercicio5
    {
        double[,] clima = new double[5, 7];
        public void run()
        {
            clima = setClima();
            puntoA(clima);
            puntoB(clima);
            puntoC(clima);
        }

        // mas bien, el día
        public int encontrarIndex(double num)
        {
            for(int i = 0; i < 5; i++)
            {
                for(int j = 0; j < 7; j++)
                {
                    if (clima[i, j] == num)
                    {
                        return (j + 1);
                    }
                }
            }
            return -1;
        }

        public string evaluarDia(double num)
        {
            switch (num)
            {
                case 1: return "Lunes";
                case 2: return "Martes";
                case 3: return "Miercoles";
                case 4: return "Jueves";
                case 5: return "Viernes";
                case 6: return "Sabado";
                case 7: return "Domingo";
                case -1: return "Algo paso mal acá";
            }
            return "Algo paso mal acá";
        }

        public void puntoA(double[,] matriz)
        {
            double max = clima.Cast<double>().Max();
            double min = clima.Cast<double>().Min();

            string diaMax = evaluarDia(encontrarIndex(max));
            string diaMin= evaluarDia(encontrarIndex(min));

            Console.WriteLine($"El día de mayor temperatura fue el {diaMax} con {max} grados de temperatura");
            Console.WriteLine($"El día de menor temperatura fue el {diaMin} con {min} grados de temperatura");
        }

        public void puntoB(double[,] matriz)
        {
            double[] acum = {0, 0, 0, 0, 0};
            for(int i = 0; i < 5; i++)
            {
                for(int j = 0; j < 7; j++)
                {
                    acum[i] += matriz[i, j];
                }
            }

            int semana = 1;
            foreach(double acumulado in acum)
            {
                double promedio = acumulado / 7;
                promedio = Math.Round(promedio, 2);
                Console.WriteLine("El promedio de semana " + semana + "fue de: " + promedio);
                semana++;
            }
        }


        /*
        c.Temperatura más alta del mes y su día.
        */
        public void puntoC(double[,] matriz)
        {
            double max = clima.Cast<double>().Max();
            string diaMax = evaluarDia(encontrarIndex(max));
            Console.WriteLine($"El dia de mayor temperatura fue el {diaMax} con {max} grados.");
        }

        public double[,] setClima()
        {
            double[,] matriz = new double[5, 7];
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    double num = Random.Shared.Next(7, 38);
                    matriz[i, j] = Math.Round(num, 2);
                }
            }
            return matriz;
        }
        /*
        
        /*
        double[,] clima = new double[5, 7]();

        Se tiene una matriz de 5x7, donde 5 representa la semana de un mes y 7 los días de
        la semana. La estructura es para registrar la temperatura diaria de una cabina de
        pago, estos oscilan entre los 7 y 38 grados. Deberá llenar la matriz de forma
        aleatoria para el mes de mayo donde el primer día inicia en lunes y el último (31) se
        ubica en el miércoles (la matriz puede ser inicializada con valores aleatorios desde el
        principio del programa, no es necesario pedir los valores al usuario para cada
        posición). Se nos pide hacer lo siguiente:
        */
    }
}
