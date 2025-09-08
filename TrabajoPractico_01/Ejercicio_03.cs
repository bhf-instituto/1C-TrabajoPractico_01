using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace TrabajoPractico_01
{
    internal class Ejercicio_03
    {
        public static void Ejecutar()
        {
            Console.Clear();

            int var_opc = 0, var_numBuscado = 0;
            double var_acumSuma = 0;
            bool bool_cerrarPrograma = false;
            int[] arr_numeros = new int[5];
            string[] arr_menu = {
                                    "Cargar números",
                                    "Mostrar arreglo",
                                    "Calcular promedio",
                                    "Buscar número",
                                    "Salir"
                                };

            for (int iMenu = 0; iMenu >= 0; iMenu++)
            {
                Console.WriteLine("---- MENÚ ----\n");
                for (int iArr_menu = 0; iArr_menu < arr_menu.Length; iArr_menu++)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write((iArr_menu + 1) + ". ");
                    Console.ResetColor();
                    Console.WriteLine(arr_menu[iArr_menu]);
                }

                Console.Write("\nSeleccione una opción: ");
                try
                {
                    var_opc = Convert.ToInt32(Console.ReadLine());
                }
                catch
                {
                    // Le asigno el valor 0 para que continúe la ejecución y pase
                    // por default en el switch, y asi manejar el mensaje de error
                    // y el limpiado de consola desde ese punto. 
                    var_opc = 0;
                }

                switch (var_opc)
                {
                    case 1:
                        Console.WriteLine("\nCargando números...");

                        for (int iCargar = 0; iCargar < arr_numeros.Length; iCargar++)
                        {
                            Console.Write("Ingrese el número " + (iCargar + 1) + ": ");
                            try
                            {
                                arr_numeros[iCargar] = Convert.ToInt32(Console.ReadLine());
                            }
                            catch
                            {
                                Console.WriteLine("¡Error! Ingrese un número válido.\n");
                                iCargar--;
                            }
                        }
                        break;

                    case 2:
                        Console.WriteLine("\nMostrando números...");

                        foreach (int numero in arr_numeros)
                        {
                            Thread.Sleep(200);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("- ");
                            Console.ResetColor();
                            Console.WriteLine(numero);
                        }
                        break;

                    case 3:
                        foreach (int numero in arr_numeros) var_acumSuma += numero;
                        Console.WriteLine
                            ("El promedio es: " + (var_acumSuma / arr_numeros.Length));

                        // reseteo var_acumSuma por si se carga el array nuevamente.
                        var_acumSuma = 0;
                        break;

                    case 4:
                        for (int intento = 1; intento != 0; intento++)
                        {
                            Console.Write("Ingrese el número a buscar: ");
                            try
                            {
                                var_numBuscado = Convert.ToInt32(Console.ReadLine());
                                Console.WriteLine();
                                break;
                            }
                            catch
                            {
                                Console.WriteLine("¡Error! Ingrese un número válido.\n");
                                continue;
                            }
                        }

                        for (int iBuscar = 0; iBuscar < arr_numeros.Length; iBuscar++)
                        {
                            if (var_numBuscado == arr_numeros[iBuscar])
                            {
                                Console.WriteLine("El número "
                                                  + var_numBuscado
                                                  + " está en el arreglo.");
                                break;
                            }
                            if (iBuscar == arr_numeros.Length - 1)
                                Console.WriteLine("El número "
                                                  + var_numBuscado
                                                  + " no está en el arreglo.");
                        }
                        break;

                    case 5:
                        Console.WriteLine("\nSaliendo del programa...\n");
                        bool_cerrarPrograma = true;
                        break;

                    default:
                        // Esto es igual tanto para un error de tipo de datos 
                        // al momento de elegir la opción en el menú, como para
                        // la elección de la misma opción pero inválida, es decir
                        // fuera del rango del menú.
                        Console.WriteLine("¡Error! Ingrese una opción válida...");
                        break;
                }

                if (bool_cerrarPrograma) break;
                else
                {
                    Thread.Sleep(1500);
                    Console.Clear();
                }
                ;

            }
        }
    }

}
