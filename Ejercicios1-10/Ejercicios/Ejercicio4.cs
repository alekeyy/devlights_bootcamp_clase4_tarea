using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    public class Ejercicio4
    {

        public void run()
        {
            Console.WriteLine("Bienvenido al Ejercicio 4");
            ejercicio();
        }

        public void ejercicio()
        {
            List<string> ProductosLista = new List<string>();
            List<string> CompraProductosNoLista = new List<string>();
            List<string> CompraProductosLista = new List<string>();

            Console.WriteLine("Ingrese su producto a comprar:");
            string producto = Console.ReadLine();

            while (producto != "fin")
            {
                if(!ProductosLista.Contains(producto)){
                    CompraProductosNoLista.Add(producto);
                    Console.WriteLine("Se agrego el producto " + producto + " a la lista.");
                } else
                {
                    ProductosLista.Remove(producto);
                    CompraProductosLista.Add(producto);
                    Console.WriteLine("Se removio el producto " + producto + " de la lista.");
                }

                Console.WriteLine("Ingrese su producto a comprar:");
                producto = Console.ReadLine();
            }

            Console.WriteLine("Compro los elementos de la lista: ");
            foreach (string prod in CompraProductosLista)
            {
                Console.WriteLine("Producto: " + prod);
            }

            Console.WriteLine("Compro los elementos que no estaban en la lista: ");
            foreach(string prod in CompraProductosNoLista)
            {
                Console.WriteLine("Producto: " + prod);
            }

            Console.WriteLine("No compro los elementos de la lista: ");
            foreach (string prod in ProductosLista)
            {
                Console.WriteLine("Producto: " + prod);
            }
        }


        /*
        4. Crear una variable para guardar los nombres de elementos para una “lista de
        supermercado”. Solicitar al usuario que ingrese el nombre de un elemento que va a
        comprar en el super y verificar que el elemento esté en la lista. Si no está, agregarlo
        e indicar que no estaba. Si está, quitarlo de la lista, y avisar que sí estaba. 
        Al
        finalizar mostrar por pantalla los elementos que no compró y los que compró, pero
        no estaban en la lista. Si se quiere, mostrar también todos los elementos que el
        usuario compró. Para salir el usuario debe ingresar “fin”.
        */
    }
}
