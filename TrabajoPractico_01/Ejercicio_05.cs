using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace TrabajoPractico_01
{
    internal class Ejercicio_05
    {
        public static void Saludar()
        {
            Console.WriteLine("Bienvenido al sistema de funciones");
        }
        public static void SumarEnteros(int num_a, int num_b)
        {
            Console.WriteLine("La suma es: " + (num_a + num_b) + "\n");
            // concatenar un string con un int convierte al int en
            // string.
        }
        public static int generaRnd()
        {
            Random rnd = new Random();
            Thread.Sleep(300);
            return rnd.Next(1, 101);
        }
        public static int obtenerCuadrado(int usuarioInput)
        {
            return usuarioInput * usuarioInput;
        }

        // En este caso el método de Ejecutar() suplanta a 
        // static void Main(string[] args){} de Program.cs
        public static void Ejecutar()
        {
            Console.Clear();

            Saludar();

            Console.WriteLine("\nIngrese dos números para sumar");
            SumarEnteros(Utils.PedirInt(), Utils.PedirInt());

            Console.WriteLine
                ("\nGenerando un número aleatorio...");
            Console.WriteLine
                ("El número generado es: " + generaRnd() + "\n");
            Console.WriteLine
                ("Ingrese un número para elevar al cuadrado: ");
            Console.WriteLine
                ("El cuadrado es: " + obtenerCuadrado(Utils.PedirInt()));
            Console.WriteLine();
        }
    }
}
