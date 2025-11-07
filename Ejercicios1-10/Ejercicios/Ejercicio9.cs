using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
    public class Alumno
    {
        public static int id = 0;
        private int _id;
        public string Name { get; set; }
        public int Grade { get; set; }

        public Alumno()
        {
            _id = id++;
            Name = "NPC";
            Grade = 6;
        }
        public Alumno(string name, int grade)
        {
            _id = id++;
            Name = name;
            Grade = grade;
        }
    }
    internal class Ejercicio9
    {
        /*
        9. Diccionario de calificaciones: Crear un diccionario donde la clave sea el nombre del
        alumno y el valor sea su nota. El programa debe permitir:
        a. Agregar alumnos y sus notas.
        b. Mostrar el promedio general del curso.
        c. Indicar el alumno con mejor nota y el de peor nota.
        d. Hint: usar Dictionary<string, double> y recorrer con foreach
        */

        Dictionary<string, double> registro = new Dictionary<string, double>();


        public void run()
        {
            Console.WriteLine("Bienvenido al Ejercicio 9");
            programa();
        }
        public void programa()
        {
            bool bucle = true;
            while (bucle)
            {
                int opcion = menu();
                if(opcion == 0)
                {
                    bucle = false;
                    return;
                }
                evaluarOpcion(opcion);
            }

        }

        public void evaluarOpcion(int opc)
        {
            if (registro.Count < 1)
            {
                switch (opc)
                {
                    case 1:
                        agregarAlumno();
                        break;
                }
            } else
            {
                switch (opc)
                {
                    case 1:
                        agregarAlumno();
                        break;
                    case 2:
                        promedio();
                        break;
                    case 3:
                        mejorYPeorNota();
                        break;
                    case 0: return;
                    default:
                        break;
                }
            }
        }

        public int menu()
        {
            Console.WriteLine("MENU ALUMNOS");
            Console.WriteLine("---------------------");
            Console.WriteLine("1- Agregar Alumnos");
            if (registro.Count > 1)
            {
                Console.WriteLine("2- Mostrar Promedio Alumnos");
                Console.WriteLine("3- Indicar Mejor y Peor Nota");
            }
            Console.WriteLine("0- Cerrar Programa");
            Console.WriteLine("---------------------");
            Console.WriteLine("Opcion: ");
            return int.Parse(Console.ReadLine());
        }
        public void mejorYPeorNota()
        {
            double mejorNota = registro.Values.Max();
            string mejorAlumno = registro.FirstOrDefault(par => par.Value == mejorNota).Key;
            double peorNota = registro.Values.Min();
            string peorAlumno = registro.FirstOrDefault(par => par.Value == peorNota).Key;

            Console.WriteLine($"El Alumno con mejor nota es {mejorAlumno} con un {mejorNota} de nota");
            Console.WriteLine($"El Alumno con peor nota es {peorAlumno} con un {peorNota} de nota");
        }
        public void promedio()
        {
            int contador = 0;
            double nota = 0;
            foreach (var valor in registro.Values)
            {
                contador++;
                nota += valor;
            }

            double promedio = (nota / contador);
            Console.WriteLine($"El promedio es de {promedio}.");
        }
        public void agregarAlumno()
        {
            Console.WriteLine("Quiere agregar un alumno? 1 para si | 2 para no");
            int choice = int.Parse(Console.ReadLine());
            if(choice == 1)
            {
                Console.WriteLine("Ingrese su nombre: ");
                string nombre = Console.ReadLine();
                Console.WriteLine("Ingrese su nota: ");
                int nota = int.Parse(Console.ReadLine());
                registro.Add(nombre, nota);
            } else
            {
                return;
            }
        }
    }
}
