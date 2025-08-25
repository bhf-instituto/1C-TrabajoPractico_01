using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TrabajoPractico_01
{
    internal class Ejercicio_01
    {

        public static void Ejecutar()
        {
            Console.Clear();

            int var_num;

            Console.Write("Ingrese número: ");
            Console.ForegroundColor = ConsoleColor.Red;
            var_num = Convert.ToInt32(Console.ReadLine());
            Console.ForegroundColor = ConsoleColor.White;

            if (var_num > 0) 
                Console.WriteLine("\nEl número es positivo.");
            else if (var_num < 0) 
                Console.WriteLine("\nEl número es negativo.");
            else Console.WriteLine("\nEl número es cero.");

            if (var_num % 2 == 0) 
                Console.WriteLine("El número es par.");
            else Console.WriteLine("El número es impar.");

            if (var_num >= 1 && var_num <= 100) 
                Console.WriteLine
                    ("Número dentro del rango permitido.\n");
            else Console.WriteLine
                    ("Número fuera del rango permitido\n");
        }
    }
}
