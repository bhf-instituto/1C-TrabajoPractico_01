using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace TrabajoPractico_01
{
    internal class Program
    {
        public static void Menu()
        {
            string[] arr_opciones = {
                "Verificar número",
                "Calcular sueldo",
                "Arreglo de números",
                "Carrito de compras",
                "Uso de funciones",
                "Salir"
                };
            Console.WriteLine("TRABAJO PRACTICO N° 1\n");
            Console.WriteLine("    Ejercicios: ");
            for (int i = 0; i < arr_opciones.Length; i++)
            {

                Utils.CambiarColor("\t" + (i + 1) + ". ", Utils.Clr_Cyan);
                Console.WriteLine(arr_opciones[i]);
            }
            Utils.CambiarColor("\n>>> ", Utils.Clr_Cyan);
            Console.Write("Seleccionar opción: ");
        }
        static void Main(string[] args)
        {
            string var_opc = "";
            bool bool_ejecutando = true;

            do
            {
                Console.Clear();
                Menu();

                Console.ForegroundColor = Utils.Clr_Cyan;
                var_opc = Console.ReadLine();
                Console.ResetColor();

                switch (var_opc)
                {
                    case "1":
                        Ejercicio_01.Ejecutar();
                        break;
                    case "2":
                        Ejercicio_02.Ejecutar();
                        break;
                    case "3":
                        Ejercicio_03.Ejecutar();
                        break;
                    case "4":
                        Ejercicio_04.Ejecutar();
                        break;
                    case "5":
                        Ejercicio_05.Ejecutar();
                        break;
                    case "6":
                        bool_ejecutando = false;
                        break;
                    default:
                        Utils.MostrarError("Opción incorrecta, reintentar...");
                        continue;
                }

                if (!bool_ejecutando) break;

                do
                {
                    Console.Write("¿Volver al menú principal? (s/n): ");
                    var_opc = Console.ReadLine().ToLower();

                    if (var_opc == "s")
                    {
                        break;
                    }
                    else if (var_opc == "n") bool_ejecutando = false;
                    else
                    {
                        Utils.MostrarError("Opción incorrecta, reintentar...");
                        continue;
                    }
                    ;

                } while (var_opc != "s" && var_opc != "n");

            } while (bool_ejecutando);

            Utils.CambiarColor("\n>>> ", Utils.Clr_Cyan);
            Console.WriteLine("Saliendo...");
        }
    }
}
