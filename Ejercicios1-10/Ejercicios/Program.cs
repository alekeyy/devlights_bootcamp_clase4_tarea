// See https://aka.ms/new-console-template for more information
using Ejercicios;

Console.WriteLine("Hello, World!");
Ejercicio1 ejercicio1 = new Ejercicio1();
Ejercicio2 ejercicio2 = new Ejercicio2();
Ejercicio3 ejercicio3 = new Ejercicio3();
Ejercicio4 ejercicio4 = new Ejercicio4();
Ejercicio5 ejercicio5 = new Ejercicio5();
Ejercicio6 ejercicio6 = new Ejercicio6();
Ejercicio7 ejercicio7 = new Ejercicio7();
Ejercicio8 ejercicio8 = new Ejercicio8();
Ejercicio9 ejercicio9 = new Ejercicio9();
Ejercicio10 ejercicio10 = new Ejercicio10();

int opc;
do
{
    Console.WriteLine("MENU EJERCICIOS");
    Console.WriteLine("---------------------");
    Console.WriteLine("Ingrese un número del 1 al 10 para entrar a ese ejercicio: ");
    opc = int.Parse(Console.ReadLine());
    Console.WriteLine("---------------------");

    if(opc > 0 && opc <= 10)
    {
        switch (opc)
        {
            case 1:
                ejercicio1.run();
                break;
            case 2:
                ejercicio2.run();
                break;

            case 3:
                ejercicio3.run();
                break;

            case 4:
                ejercicio4.run();
                break;

            case 5:
                ejercicio5.run();
                break;

            case 6:
                ejercicio6.run();
                break;

            case 7:
                ejercicio7.run();
                break;

            case 8:
                ejercicio8.run();
                break;

            case 9:
                ejercicio9.run();
                break;

            case 10:
                ejercicio10.run();
                break;
        }
            
    }
} while (opc != 0);