using System;
using System.Text;

namespace TecladoAlfabetico
{
    /// <summary>Dibuja toda la interfaz del teclado en la consola.</summary>
    public static class Pantalla
    {
        private const int Ancho = 60;

        /// <summary>Fila de la consola donde está dibujado el bus de datos (-1 si no se puede saber).</summary>
        private static int filaBus = -1;

        public static void Dibujar(Teclado teclado)
        {
            Dibujar(teclado, true);
        }

        /// <summary>
        /// Dibuja la pantalla completa. El parámetro "limpiarPantalla" permite
        /// dibujar sin borrar la consola (útil para probar la interfaz automáticamente).
        /// </summary>
        public static void Dibujar(Teclado teclado, bool limpiarPantalla)
        {
            if (limpiarPantalla)
            {
                Console.Clear();
            }

            Console.WriteLine();
            EscribirTitulo();
            Console.WriteLine();

            EscribirEtiqueta("Área de escritura:");
            EscribirBordeSuperior();
            string[] lineas = LineasDeEscritura(teclado, 3);
            for (int i = 0; i < lineas.Length; i++)
            {
                EscribirLineaDeCaja(lineas[i]);
            }
            EscribirBordeInferior();
            Console.WriteLine();

            DibujarTeclado(teclado);
            Console.WriteLine();

            DibujarConversion(teclado);
            EscribirTelemetria(teclado);
            Console.WriteLine();

            EscribirAyuda();
            DibujarBus();
        }

        // ------------------------------------------------------------------
        // Área de escritura
        // ------------------------------------------------------------------

        private static string[] LineasDeEscritura(Teclado teclado, int maximo)
        {
            string texto = teclado.Texto;
            int cursor = teclado.Cursor;

            // Insertamos un bloque visible en la posición del cursor.
            string conCursor = texto.Substring(0, cursor) + "█" + texto.Substring(cursor);
            string[] todas = conCursor.Split('\n');

            int lineaCursor = 0;
            for (int i = 0; i < cursor; i++)
            {
                if (texto[i] == '\n')
                {
                    lineaCursor++;
                }
            }
            int columnaCursor = cursor - InicioDeLinea(texto, cursor);

            int inicio = 0;
            if (todas.Length > maximo)
            {
                inicio = todas.Length - maximo;
                if (lineaCursor < inicio)
                {
                    inicio = lineaCursor;
                }
            }

            string[] resultado = new string[maximo];
            for (int i = 0; i < maximo; i++)
            {
                int indice = inicio + i;
                string linea = indice < todas.Length ? todas[indice] : "";
                if (indice == lineaCursor && linea.Length > Ancho)
                {
                    linea = Ventana(linea, columnaCursor, Ancho);
                }
                if (linea.Length > Ancho)
                {
                    linea = linea.Substring(0, Ancho);
                }
                resultado[i] = linea;
            }
            return resultado;
        }

        private static int InicioDeLinea(string texto, int cursor)
        {
            if (cursor == 0)
            {
                return 0;
            }
            return texto.LastIndexOf('\n', cursor - 1) + 1;
        }

        private static string Ventana(string linea, int posicion, int ancho)
        {
            int desde = posicion - ancho / 2;
            if (desde < 0)
            {
                desde = 0;
            }
            if (desde > linea.Length - ancho)
            {
                desde = linea.Length - ancho;
            }
            return linea.Substring(desde, ancho);
        }

        // ------------------------------------------------------------------
        // Teclado dibujado
        // ------------------------------------------------------------------

        private static void DibujarTeclado(Teclado teclado)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  Teclado en pantalla:   ");
            Console.ResetColor();

            if (teclado.Mayusculas)
            {
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write(" MAYÚS: ON ");
                Console.ResetColor();
                Console.Write("  (Tab para desactivar)");
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.DarkGray;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write(" MAYÚS: OFF ");
                Console.ResetColor();
                Console.Write("  (Tab para activar)");
            }
            Console.WriteLine();

            EscribirBordeSuperior();

            EscribirFilaDeLetras("QWERTYUIOP", teclado, 4);
            EscribirFilaDeLetras("ASDFGHJKLÑ", teclado, 5);
            EscribirFilaInferior(teclado);

            EscribirBordeInferior();
        }

        private static void EscribirFilaDeLetras(string letras, Teclado teclado, int sangria)
        {
            StringBuilder linea = new StringBuilder(new string(' ', sangria));
            for (int i = 0; i < letras.Length; i++)
            {
                linea.Append(Celda(letras[i].ToString(), MismaTecla(letras[i], teclado.UltimoCaracter)));
            }
            EscribirLineaDeCaja(linea.ToString());
        }

        private static void EscribirFilaInferior(Teclado teclado)
        {
            StringBuilder linea = new StringBuilder("   ");
            string letras = "ZXCVBNM";
            for (int i = 0; i < letras.Length; i++)
            {
                linea.Append(Celda(letras[i].ToString(), MismaTecla(letras[i], teclado.UltimoCaracter)));
            }
            linea.Append(Celda("⌫", teclado.UltimoCaracter == '\b'));

            int anchoEspacio = Ancho - linea.Length;
            string espacio = Centrar("ESPACIO", anchoEspacio);
            if (teclado.UltimoCaracter == ' ')
            {
                espacio = "[" + Centrar("ESPACIO", anchoEspacio - 2) + "]";
            }
            linea.Append(espacio);

            EscribirLineaDeCaja(linea.ToString());
        }

        private static string Celda(string contenido, bool resaltada)
        {
            string texto = resaltada ? "[" + contenido + "]" : " " + contenido + " ";
            return texto.PadRight(4);
        }

        /// <summary>Compara dos teclas sin distinguir mayúsculas de minúsculas.</summary>
        private static bool MismaTecla(char a, char b)
        {
            return char.ToUpperInvariant(a) == char.ToUpperInvariant(b);
        }

        private static string Centrar(string texto, int ancho)
        {
            if (texto.Length >= ancho)
            {
                return texto;
            }
            int izquierda = (ancho - texto.Length) / 2;
            return new string(' ', izquierda) + texto + new string(' ', ancho - texto.Length - izquierda);
        }

        // ------------------------------------------------------------------
        // Panel de conversión a binario
        // ------------------------------------------------------------------

        private static void DibujarConversion(Teclado teclado)
        {
            EscribirEtiqueta("Conversión a binario (lo que recibe la CPU):");
            EscribirBordeSuperior();

            Conversion actual = teclado.UltimaConversion;
            if (actual == null)
            {
                EscribirLineaDeCaja("Todavía no has pulsado ninguna tecla.");
                EscribirLineaDeCaja("Escribe una letra para ver su código binario.");
            }
            else
            {
                EscribirLineaDeCaja(string.Format(
                    "Tecla: '{0}'   Código: {1} ({2})   Unicode: {3}",
                    CodigoBinario.NombreVisible(actual.Caracter), actual.Codigo, actual.Hexadecimal, actual.Unicode));
                EscribirLineaDeCaja("Binario: " + actual.Bits);

                string bits = actual.Bits.Replace(" ", "");
                string ultimos = bits.Length > 8 ? bits.Substring(bits.Length - 8) : bits.PadLeft(8, '0');
                int[] pesos = { 128, 64, 32, 16, 8, 4, 2, 1 };
                StringBuilder lineaPesos = new StringBuilder("Pesos: ");
                StringBuilder lineaBits = new StringBuilder("Bits:  ");
                for (int i = 0; i < pesos.Length; i++)
                {
                    lineaPesos.Append(pesos[i].ToString().PadLeft(4));
                    lineaBits.Append((" " + ultimos[i]).PadLeft(4));
                }
                EscribirLineaDeCaja(lineaPesos.ToString());
                EscribirLineaDeCaja(lineaBits.ToString());

                // UTF-8: los bytes que viajan de verdad hasta la CPU.
                EscribirLineaDeCaja(string.Format(
                    "UTF-8: {0} ({1} {2}) → así viaja",
                    actual.Utf8Bits, actual.BytesUtf8, actual.BytesUtf8 == 1 ? "byte" : "bytes"));

                EscribirLineaDeCaja(string.Format(
                    "CPU: recibe {0} y lo lee como '{1}' ({2})",
                    actual.Bits, CodigoBinario.NombreVisible(actual.Caracter), actual.Codigo));

                if (char.IsLetter(actual.Caracter) && actual.Codigo <= 255)
                {
                    char otra = char.IsUpper(actual.Caracter) ? char.ToLower(actual.Caracter) : char.ToUpper(actual.Caracter);
                    string otroBits = CodigoBinario.Agrupar(CodigoBinario.ABinario(CodigoBinario.Codigo(otra)));
                    EscribirLineaDeCaja(string.Format(
                        "'{0}'={1} · '{2}'={3} → cambia el bit 32",
                        actual.Caracter, actual.Bits, otra, otroBits));
                }
            }

            EscribirBordeInferior();
        }

        // ------------------------------------------------------------------
        // Ayuda y utilidades de dibujo
        // ------------------------------------------------------------------

        private static void EscribirAyuda()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Escribe con tu teclado · Tab: mayúsculas · Enter: nueva línea");
            Console.WriteLine("  Espacio · Retroceso/Supr · ← → Inicio/Fin · F3: bus · Esc: salir");
            Console.ResetColor();
        }

        private static void EscribirTelemetria(Teclado teclado)
        {
            string masUsada = teclado.VecesMasUsado > 0
                ? "'" + CodigoBinario.NombreVisible(teclado.CaracterMasUsado) + "' (" + teclado.VecesMasUsado + ")"
                : "ninguna todavía";
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(string.Format(
                "  Sesión: {0} teclas · {1} bytes UTF-8 → CPU · más usada: {2}",
                teclado.TeclasRegistradas, teclado.BytesEnviados, masUsada));
            Console.ResetColor();
        }

        private static void DibujarBus()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  BUS: ");
            Console.Write(new string('·', 42));
            Console.ResetColor();
            Console.Write(" ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("[CPU]");
            Console.ResetColor();
            Console.WriteLine();

            if (Console.IsOutputRedirected)
            {
                filaBus = -1;
            }
            else
            {
                try
                {
                    filaBus = Console.CursorTop - 1;
                    if (filaBus < 0)
                    {
                        filaBus = 0;
                    }
                }
                catch (Exception)
                {
                    // Terminales sin soporte de posición del cursor.
                    filaBus = -1;
                }
            }
        }

        /// <summary>
        /// Animación del bus de datos: el byte de la última tecla viaja hasta la CPU.
        /// Se puede desactivar con F3.
        /// </summary>
        public static void AnimarBus(Teclado teclado)
        {
            Conversion actual = teclado.UltimaConversion;
            if (!teclado.AnimacionBus || actual == null || Console.IsOutputRedirected || filaBus < 0)
            {
                return;
            }

            try
            {
                string byteTexto = actual.Bits;
                int inicio = 7;
                int fin = 46 - byteTexto.Length;
                int pasos = 8;

                for (int paso = 0; paso <= pasos; paso++)
                {
                    int posicion = inicio + (fin - inicio) * paso / pasos;
                    if (paso > 0)
                    {
                        int anterior = inicio + (fin - inicio) * (paso - 1) / pasos;
                        Console.SetCursorPosition(anterior, filaBus);
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(new string('·', byteTexto.Length));
                    }
                    Console.SetCursorPosition(posicion, filaBus);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write(byteTexto);
                    System.Threading.Thread.Sleep(18);
                }
                Console.ResetColor();
            }
            catch (Exception)
            {
                // Si la consola no permite mover el cursor, simplemente no se anima.
            }
        }

        private static void EscribirTitulo()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            string titulo = "TECLADO ALFABÉTICO  ·  C# en consola";
            int relleno = (Ancho - titulo.Length) / 2;
            if (relleno < 0)
            {
                relleno = 0;
            }
            Console.WriteLine("  " + new string(' ', relleno) + titulo);
            Console.ResetColor();
        }

        private static void EscribirEtiqueta(string texto)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  " + texto);
            Console.ResetColor();
        }

        private static void EscribirBordeSuperior()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  ┌" + new string('─', Ancho + 2) + "┐");
            Console.ResetColor();
        }

        private static void EscribirBordeInferior()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  └" + new string('─', Ancho + 2) + "┘");
            Console.ResetColor();
        }

        private static void EscribirLineaDeCaja(string contenido)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  │ ");
            Console.ResetColor();
            if (contenido.Length > Ancho)
            {
                contenido = contenido.Substring(0, Ancho);
            }
            Console.Write(contenido.PadRight(Ancho));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(" │");
            Console.ResetColor();
        }
    }
}
