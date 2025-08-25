using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace TrabajoPractico_01
{
    public static class Utils
    {
        public const ConsoleColor Clr_Cyan = ConsoleColor.DarkCyan;
        public const ConsoleColor Clr_Gray = ConsoleColor.DarkGray;
        public const ConsoleColor Clr_Green = ConsoleColor.DarkGreen;
        public const ConsoleColor Clr_Red = ConsoleColor.DarkRed;

        // Esta función recibe un string que será el mensaje
        // de error. Obtiene la posicion 'Y' del cursor y el
        // ancho de la consola. Muestra el mensaje de error,
        // espera 800ms, lleva el cursor al comienzo de la
        // linea y crea un string compuesto por caracteres ' '
        // del tamaño exacto del ancho de la consola , para
        // "borrar" esa linea. Luego posiciona el cursor al
        // comienzo de la linea superior, "borro" la linea y
        // finalmente situo el cursor al comienzo de esa
        // linea (x = 0). 
        public static void MostrarError(string mensaje_error = "")
        {
            int pos_cursorY = Console.CursorTop;
            int ancho_consola = Console.BufferWidth;
            CambiarColor(">>> ", clr: Clr_Cyan);
            CambiarColor(mensaje_error, clr: Clr_Gray);
            Thread.Sleep(800);
            Console.Write("\r" + new string(' ', ancho_consola));
            Console.SetCursorPosition(0, pos_cursorY - 1);
            Console.Write(new string(' ', ancho_consola) + "\r");
        }

        // Esta funcion recibe un string y un ConsoleColor,
        // primero cambia el color del texto, muestra en consola
        // el string que se le pasó y finalmente resetea el color.
        public static void CambiarColor(string txt, ConsoleColor clr = Clr_Cyan)
        {
            Console.ForegroundColor = clr;
            Console.Write(txt);
            Console.ResetColor();
        }

        // Esta función devuelve un int32 solo en el caso de que el 
        // usuario escriba uno en consola, si no escribe un int32
        // muestra un error y lo pide recursivamente. Además cambia
        // el color del texto mientras se escribe.
        public static int PedirInt()
        {
            int var_num = 0;
            do
            {
                try
                {
                    Console.ForegroundColor = Clr_Cyan;
                    var_num = Convert.ToInt32(Console.ReadLine());
                    Console.ResetColor();
                    return var_num;

                    // versión sin cambiar el color
                    //return Convert.ToInt32(Console.ReadLine());
                }
                catch
                {
                    MostrarError("Error, vuelva a intentar...");
                    continue;
                }
            } while (true);
        }
    }
}
