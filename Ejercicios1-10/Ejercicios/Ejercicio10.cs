using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    internal class Ejercicio10
    {
        /*
         
10. Simulador de atención en ventanilla: Usar una cola (Queue) para simular la atención
de clientes en una ventanilla bancaria.
a. Encolar nombres de clientes.
b. Atender (desencolar) uno por uno hasta que no queden.
c. Mostrar en pantalla quién está siendo atendido y cuántos quedan en la fila.
d. Hint: usar Enqueue(), Dequeue() y Count.
         */
        Queue<string> fila = new Queue<string>();

        public void run()
        {
            Console.WriteLine("Bienvenido al Ejercicio 10");
            programa();
        }

        public void programa()
        {
            bool program = true;
            while (program)
            {
                int opc = menu();
                if(opc == 0)
                {
                    return;
                }
                evaluarOpcion(opc);
            }
        }
        public int menu()
        {
            Console.WriteLine("MENU VENTANILLA");
            Console.WriteLine("---------------------");
            Console.WriteLine("1- Agregar CLIENTE");
            Console.WriteLine("2- Atender CLIENTE");
            Console.WriteLine("3- Atendiendo CLIENTE");
            Console.WriteLine("0- Cerrar Programa");
            Console.WriteLine("---------------------");
            Console.WriteLine("Opcion: ");
            return int.Parse(Console.ReadLine());
        }

        public void evaluarOpcion(int opc)
        {
            switch (opc)
                {
                    case 1:
                        agregarCliente();
                        break;
                    case 2:
                        atenderCliente();
                        break;
                    case 3:
                        clienteActual();
                        break;
                    case 0: return;
                    default:
                        break;
                }
        }

        public void agregarCliente()
        {
            Console.WriteLine("---------------------");
            Console.WriteLine("Ingrese el nombre del cliente");
            string nombre = Console.ReadLine();
            fila.Enqueue(nombre);
            Console.WriteLine(nombre + " HA INGRESADO A LA FILA.");
            Console.WriteLine("---------------------");
        }
        public void atenderCliente()
        {
            Console.WriteLine("---------------------");
            Console.WriteLine("ADELANTE CLIENTE");
            string nombre = fila.Peek(); 
            if (nombre == null)
            {
                Console.WriteLine("NO HAY NADIE PARA ATENDER");
                Console.WriteLine("---------------------");
                return;
            }
            Console.WriteLine("HA SIDO ATENDIDO " + nombre);
            Console.WriteLine("---------------------");
            fila.Dequeue();
        }

        public void clienteActual()
        {
            string nombre = fila.Peek();
            if(nombre == null)
            {
                Console.WriteLine("---------------------");
                Console.WriteLine("NO HAY NADIE EN LA FILA");
                Console.WriteLine("---------------------");
                return;
            }
            Console.WriteLine("---------------------");
            Console.WriteLine("EL CLIENTE ACTUAL ES " + nombre);
            int cant = fila.Count();
            Console.WriteLine("QUEDAN " + cant + " CLIENTES.");
            Console.WriteLine("---------------------");
        }
    }
}
