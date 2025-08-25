using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TrabajoPractico_01
{
    internal class Ejercicio_02
    {
        public static void Ejecutar()
        {
            Console.Clear();

            const int const_horasNormales = 40;
            const double const_porcentajeExtra = 1.5;
            int var_horasExtras = 0, var_horasTrabajadas = 0;
            string var_nombreEmpleado = "";
            double var_valorHora = 0, var_totalPagar = 0;

            Console.Write("Ingrese el nombre del empleado: ");
            var_nombreEmpleado = Console.ReadLine();

            Console.Write("Ingrese las horas trabajadas: ");
            var_horasTrabajadas = Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese el valor por hora: ");
            var_valorHora = Convert.ToDouble(Console.ReadLine());

            if (var_horasTrabajadas > const_horasNormales)
            {
                var_horasExtras = var_horasTrabajadas - const_horasNormales;
                var_horasTrabajadas = const_horasNormales;
            }

            var_totalPagar = 
                (var_horasTrabajadas * var_valorHora) +
                (var_horasExtras * var_valorHora * const_porcentajeExtra);

            Console.WriteLine("\nEmpleado: " + var_nombreEmpleado);
            Console.WriteLine("Horas normales: " + var_horasTrabajadas);
            Console.WriteLine("Horas extras: " + var_horasExtras);
            Console.WriteLine("Total a cobrar: $" + var_totalPagar + "\n");
        }
    }
}
