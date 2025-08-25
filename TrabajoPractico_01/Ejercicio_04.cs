using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace TrabajoPractico_01
{
    internal class Ejercicio_04
    {
        public static void Ejecutar()
        {
            Console.Clear();

            bool bool_continuar = true;
            int var_precio = 0, var_total = 0;
            string var_nombre = "", var_opc = "";
            List<string> var_nombres = new List<string>();
            List<int> var_precios = new List<int>();

            do
            {
                Console.Write("Ingrese el nombre del producto (o escriba");
                Utils.CambiarColor("'fin'", Utils.Clr_Green);
                Console.Write("para terminar): ");

                var_nombre = Console.ReadLine().ToLower();
                if (var_nombre.Trim().Length == 0)
                {
                    Utils.MostrarError("Error, reintentar...");
                    continue;
                }
                else if (var_nombre == "fin")
                {
                    bool_continuar = false;
                    break;
                }

                while (var_precio <= 0)
                {
                    Console.Write("Ingrese el precio: ");
                    try
                    {
                        var_precio = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine();
                        break;
                    }
                    catch
                    {
                        Utils.MostrarError("Error, reintentar...");
                        continue;
                    }
                }

                var_nombres.Add(var_nombre);
                var_precios.Add(var_precio);

                do
                {
                    Console.Write("¿Desea ingresar otro producto? (s/n): ");

                    var_opc = Console.ReadLine().ToLower();

                    if (var_opc == "n")
                    {
                        bool_continuar = false;
                    }
                    else if (var_opc == "s")
                    {
                        var_nombre = "";
                        var_precio = 0;
                        Console.Clear();
                    }
                    else
                    {
                        Utils.MostrarError("Opción incorrecta, reintentar...");
                    }
                } while (var_opc != "s" && var_opc != "n");

            } while (bool_continuar);

            Console.WriteLine("\nLista de productos:");

            for (int i = 0; i < var_nombres.Count; i++)
            {
                var_total += var_precios[i];
                Console.Write("- ");
                Console.Write(var_nombres[i] + ": ");
                Utils.CambiarColor
                    ("$" + var_precios[i] + "\n", clr: Utils.Clr_Red);
            }

            Console.Write("\nTotal a pagar: ");
            Utils.CambiarColor("$" + var_total + "\n\n", clr: Utils.Clr_Red);

        }
    }
}
