using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    internal class Ejercicio6
    {
        public void run()
        {
            string[][] matriz = new string[5][];
            for(int i = 0; i < 5; i++)
            {
                for(int j = (i*5 +1); j < (i * 5 + 5); j++)
                {
                    if ((j) % 2 == 0)
                    {
                        matriz[i][j] = "P";
                    }
                    matriz[i][j] = "I";
                }
            }

            for(int i = 1; i <= 5; i++)
            {
                for(int j = 1; j <= 5; j++)
                {
                    Console.Write(matriz[i][j]);
                }
                Console.WriteLine();
            }
        }
        /*
        
        /*
        Crear una matriz de 5 x 5. Almacenar una ‘I’ en lugares impares y una ‘P’ en lugares
pares. Imprimir la matriz por pantalla
        */
    }
}
