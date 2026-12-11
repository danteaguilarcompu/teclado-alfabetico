using System;
using System.Text;

namespace TecladoAlfabetico
{
    /// <summary>Punto de entrada: dibuja el teclado y va procesando las teclas pulsadas.</summary>
    public static class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
            }
            catch (Exception)
            {
                // Algunas consolas antiguas no permiten cambiar la codificación.
            }

            Teclado teclado = new Teclado();
            bool salir = false;

            while (!salir)
            {
                Pantalla.Dibujar(teclado);
                ConsoleKeyInfo tecla = Console.ReadKey(true);
                int teclasAntes = teclado.TeclasRegistradas;
                salir = ProcesarTecla(teclado, tecla);
                if (!salir && teclado.TeclasRegistradas != teclasAntes)
                {
                    Pantalla.AnimarBus(teclado);
                }
            }
        }

        /// <summary>
        /// Traduce una tecla del teclado físico a una acción del teclado.
        /// Devuelve true cuando hay que salir del programa.
        /// </summary>
        public static bool ProcesarTecla(Teclado teclado, ConsoleKeyInfo tecla)
        {
            switch (tecla.Key)
            {
                case ConsoleKey.Escape:
                    return true;
                case ConsoleKey.Tab:
                    teclado.AlternarMayusculas();
                    return false;
                case ConsoleKey.F3:
                    teclado.AlternarAnimacionBus();
                    return false;
                case ConsoleKey.Backspace:
                    teclado.Borrar();
                    return false;
                case ConsoleKey.Delete:
                    teclado.Suprimir();
                    return false;
                case ConsoleKey.LeftArrow:
                    teclado.MoverIzquierda();
                    return false;
                case ConsoleKey.RightArrow:
                    teclado.MoverDerecha();
                    return false;
                case ConsoleKey.Home:
                    teclado.Inicio();
                    return false;
                case ConsoleKey.End:
                    teclado.Fin();
                    return false;
                case ConsoleKey.Enter:
                    teclado.NuevaLinea();
                    return false;
            }

            char caracter = tecla.KeyChar;
            if (caracter != '\0' && !char.IsControl(caracter))
            {
                teclado.Escribir(caracter);
            }
            return false;
        }
    }
}
