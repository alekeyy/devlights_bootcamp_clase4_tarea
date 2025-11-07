using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    /*
    Almacenar en una matriz las tablas del 1 al 9, teniendo en cuenta que en la primera
    fila y la primera columna se debe guardar los números (de 0 a 9), estando el cero en
    la primera posición (fila 0, columna 0). El resto de los lugares debe ser calculado
    usando los números que se dispone, por ejemplo, en la fila 1, calcular 1*1, 1*2, 1*3,
    etc. usando las posiciones del array o arreglo. Al finalizar el cálculo, mostrar la matriz
    por pantalla
    */
    public class Ejercicio7
    {

        public void run()
        {
            Console.WriteLine("Bienvenido al Ejercicio 7");
            recorrerMatriz();
        }

        int[,] matriz = new int[10, 10]; 
        public int[,] devolverMatriz(int[,] m)
        {
            for(int i = 0; i < m.GetLength(0); i++)
            {
                for(int j = 0; j < m.GetLength(1); j++)
                {
                    m[i, j] = (i+1) * (j+1);
                }
            }
            return m;
        }

        public void recorrerMatriz()
        {
            matriz = devolverMatriz(matriz);
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.Write(matriz[i, j] + "-");
                }
                Console.WriteLine("");
            }
        }
    }
}
