using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    internal class Ejercicio8
    {
        /*
        Crear una matriz de 10 x 10, y “esconder” varias ‘X’ en lugares aleatorios (la
        cantidad que el programador decida, pero no más de la mitad de los lugares
        disponibles en la matriz). El usuario deberá ingresar el lugar donde cree que hay una
        X, ingresando la fila y la columna por separado. Informar si acertó o no por cada
        ingreso. Se debe pedir al usuario ingresar valores por tantas X que se haya
        guardado. El usuario tiene 3 intentos para fallar. Al finalizar (Ya sea porque se

        terminaron los 3 intentos, o el jugador acertó todas las X) imprimir por pantalla la
        matriz con sus correspondientes X, mostrando un * donde no haya nada.

        AGREGAR VALIDACIONES
        */
        string[,] matriz = new string[10, 10];
        private Dictionary<(int row, int col), bool> posX = new Dictionary<(int, int), bool>();

        public void run()
        {
            Console.WriteLine("Bienvenido al Ejercicio 8");
            menu();
        }
        public void menu()
        {
            Console.WriteLine("Cuantas X quiere esconder?");
            int cant = int.Parse(Console.ReadLine());
            esconder(cant);
            Console.WriteLine("Iniciemos.");

            int contFallos = 0;
            int cantAdivinada = 0;
            while(cantAdivinada < cant && contFallos < 3)
            {
                Console.Write("En que numero de fila cree que esta la X?");
                int posF = int.Parse(Console.ReadLine()) - 1;
                Console.Write("En que numero de columna cree que esta la X?");
                int posC = int.Parse(Console.ReadLine()) - 1;
                if (matriz[posF, posC] == "X" && (posX.TryGetValue((posF, posC), out bool result)))
                {
                    Console.WriteLine("Correcto!");
                    posX[(posF, posC)] = false;
                    cantAdivinada++;
                    contFallos = 0;
                } else
                {
                    Console.WriteLine("No se encuentra ninguna X en esa posicion!");
                    contFallos++;
                }
            }

            dibujarMatriz();

        }

        public void esconder(int num)
        {
            for(int i = 0; i < num; i++)
            {
                esconderX();
            }
        }
        public void esconderX()
        {
            int posF = Random.Shared.Next(10);
            int posC = Random.Shared.Next(10);
            while (matriz[posF, posC] == "X")
            {
                posF = Random.Shared.Next(10);
                posC = Random.Shared.Next(10);
            }
            matriz[posF, posC] = "X";
            posX.Add((posF, posC), true);
        }
        public void dibujarMatriz()
        {
            for(int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.Write(matriz[i, j] + " - ");
                }
                Console.WriteLine();
            }
        }
    }
}
