using System;
using System.Collections.Generic;
using System.Text;

namespace TecladoAlfabetico
{
    /// <summary>Conversión de una tecla a su código y a binario.</summary>
    public class Conversion
    {
        public char Caracter { get; private set; }
        public int Codigo { get; private set; }
        public string Bits { get; private set; }
        public string Unicode { get; private set; }
        public string Hexadecimal { get; private set; }
        public string Utf8Bits { get; private set; }
        public int BytesUtf8 { get; private set; }

        public Conversion(char caracter)
        {
            Caracter = caracter;
            Codigo = CodigoBinario.Codigo(caracter);
            Bits = CodigoBinario.Agrupar(CodigoBinario.ABinario(Codigo));
            Unicode = "U+" + Codigo.ToString("X4");
            Hexadecimal = "0x" + Codigo.ToString("X2");

            // UTF-8 es la codificación con la que el texto viaja de verdad
            // hasta la CPU (una 'ñ' ocupa 2 bytes, un '€' ocupa 3).
            byte[] utf8 = Encoding.UTF8.GetBytes(caracter.ToString());
            Utf8Bits = CodigoBinario.BytesABits(utf8);
            BytesUtf8 = utf8.Length;
        }
    }

    /// <summary>
    /// Estado del teclado: texto escrito, posición del cursor,
    /// mayúsculas activadas o no, y las últimas conversiones a binario.
    /// </summary>
    public class Teclado
    {
        private const int MaximoHistorial = 6;

        private readonly StringBuilder texto = new StringBuilder();
        private readonly List<Conversion> historial = new List<Conversion>();
        private readonly Dictionary<char, int> frecuencia = new Dictionary<char, int>();
        private int cursor;
        private int teclasRegistradas;
        private int bytesEnviados;
        private char masUsado;
        private int vecesMasUsado;

        public Teclado()
        {
            AnimacionBus = true;
        }

        public bool Mayusculas { get; private set; }

        /// <summary>Indica si el bus de datos se anima al pulsar cada tecla (se cambia con F3).</summary>
        public bool AnimacionBus { get; private set; }

        public int Cursor { get { return cursor; } }

        public string Texto { get { return texto.ToString(); } }

        public IList<Conversion> Historial { get { return historial; } }

        /// <summary>Total de teclas registradas en la sesión.</summary>
        public int TeclasRegistradas { get { return teclasRegistradas; } }

        /// <summary>Total de bytes UTF-8 enviados a la CPU en la sesión.</summary>
        public int BytesEnviados { get { return bytesEnviados; } }

        /// <summary>Carácter visible que más veces se ha escrito ('\0' si todavía no hay ninguno).</summary>
        public char CaracterMasUsado { get { return masUsado; } }

        public int VecesMasUsado { get { return vecesMasUsado; } }

        public Conversion UltimaConversion
        {
            get { return historial.Count == 0 ? null : historial[historial.Count - 1]; }
        }

        /// <summary>Carácter de la última tecla registrada ('\0' si todavía no hay ninguna).</summary>
        public char UltimoCaracter
        {
            get { return historial.Count == 0 ? '\0' : historial[historial.Count - 1].Caracter; }
        }

        /// <summary>Activa o desactiva las mayúsculas (el "botón" Mayús).</summary>
        public void AlternarMayusculas()
        {
            Mayusculas = !Mayusculas;
        }

        /// <summary>Activa o desactiva la animación del bus de datos (tecla F3).</summary>
        public void AlternarAnimacionBus()
        {
            AnimacionBus = !AnimacionBus;
        }

        /// <summary>Escribe un carácter en la posición del cursor.</summary>
        public void Escribir(char caracter)
        {
            if (Mayusculas)
            {
                caracter = char.ToUpper(caracter);
            }
            texto.Insert(cursor, caracter);
            cursor++;
            Registrar(caracter);
        }

        /// <summary>Inserta un salto de línea (tecla Enter).</summary>
        public void NuevaLinea()
        {
            texto.Insert(cursor, '\n');
            cursor++;
            Registrar('\n');
        }

        /// <summary>Borra el carácter anterior al cursor (retroceso). Devuelve false si no había nada.</summary>
        public bool Borrar()
        {
            if (cursor == 0)
            {
                return false;
            }
            texto.Remove(cursor - 1, 1);
            cursor--;
            Registrar('\b');
            return true;
        }

        /// <summary>Borra el carácter que está sobre el cursor (Supr). Devuelve false si no había nada.</summary>
        public bool Suprimir()
        {
            if (cursor >= texto.Length)
            {
                return false;
            }
            texto.Remove(cursor, 1);
            Registrar('\u007F');
            return true;
        }

        public void MoverIzquierda()
        {
            if (cursor > 0)
            {
                cursor--;
            }
        }

        public void MoverDerecha()
        {
            if (cursor < texto.Length)
            {
                cursor++;
            }
        }

        public void Inicio()
        {
            cursor = 0;
        }

        public void Fin()
        {
            cursor = texto.Length;
        }

        private void Registrar(char caracter)
        {
            Conversion conversion = new Conversion(caracter);
            historial.Add(conversion);
            if (historial.Count > MaximoHistorial)
            {
                historial.RemoveAt(0);
            }

            teclasRegistradas++;
            bytesEnviados += conversion.BytesUtf8;

            if (!char.IsControl(caracter))
            {
                int veces = frecuencia.ContainsKey(caracter) ? frecuencia[caracter] + 1 : 1;
                frecuencia[caracter] = veces;
                if (veces > vecesMasUsado)
                {
                    vecesMasUsado = veces;
                    masUsado = caracter;
                }
            }
        }
    }
}
