using System;
using System.Text;

namespace TecladoAlfabetico
{
    /// <summary>
    /// Utilidades para convertir un carácter en su código numérico
    /// (ASCII/Unicode) y después en binario, que es lo que entiende la CPU.
    /// </summary>
    public static class CodigoBinario
    {
        /// <summary>Devuelve el código numérico del carácter (por ejemplo, 'A' = 65).</summary>
        public static int Codigo(char caracter)
        {
            return (int)caracter;
        }

        /// <summary>
        /// Convierte un código en una cadena de bits.
        /// Se usan 8 bits (1 byte) si el código cabe en un byte, y 16 bits si no.
        /// </summary>
        public static string ABinario(int codigo)
        {
            string bits = Convert.ToString(codigo, 2);
            int tamano = bits.Length <= 8 ? 8 : 16;
            return bits.PadLeft(tamano, '0');
        }

        /// <summary>Agrupa los bits de 4 en 4 para poder leerlos mejor: 01000001 -> "0100 0001".</summary>
        public static string Agrupar(string bits)
        {
            StringBuilder resultado = new StringBuilder();
            for (int i = 0; i < bits.Length; i++)
            {
                if (i > 0 && i % 4 == 0)
                {
                    resultado.Append(' ');
                }
                resultado.Append(bits[i]);
            }
            return resultado.ToString();
        }

        /// <summary>
        /// Convierte los bytes UTF-8 en bits, separando cada byte:
        /// {0xC3, 0xB1} -> "11000011 10110001".
        /// </summary>
        public static string BytesABits(byte[] bytes)
        {
            StringBuilder resultado = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                if (i > 0)
                {
                    resultado.Append(' ');
                }
                resultado.Append(ABinario(bytes[i]));
            }
            return resultado.ToString();
        }

        /// <summary>Nombre legible para las teclas que no se ven (espacio, retroceso, enter...).</summary>
        public static string NombreVisible(char caracter)
        {
            switch (caracter)
            {
                case ' ': return "espacio";
                case '\b': return "retroceso";
                case '\n': return "enter";
                case '\u007F': return "suprimir";
                default: return caracter.ToString();
            }
        }
    }
}
