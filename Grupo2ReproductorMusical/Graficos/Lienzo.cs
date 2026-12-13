using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Grupo2ReproductorMusical.Graficos
{
    /// <summary>
    /// Lienzo propio. Guarda los píxeles en un arreglo de enteros (un color por píxel).
    /// Todos los algoritmos dibujan aquí con PonerPixel. No se usa Graphics para dibujar.
    /// </summary>
    public class Lienzo
    {
        private readonly int[] pixeles;

        public int Ancho { get; private set; }
        public int Alto { get; private set; }

        /// <summary>
        /// Indica si la ventana de recorte está reducida.
        /// </summary>
        public bool RecorteActivo { get; private set; }

        /// <summary>
        /// Zona donde se permite dibujar. Sin recorte es todo el lienzo.
        /// </summary>
        public Rectangle Ventana { get; private set; }

        public Lienzo(int ancho, int alto)
        {
            Ancho = ancho;
            Alto = alto;
            pixeles = new int[ancho * alto];
            Ventana = new Rectangle(0, 0, ancho, alto);
        }

        /// <summary>
        /// Activa o desactiva la ventana de recorte con un margen en píxeles.
        /// </summary>
        public void ConfigurarRecorte(bool activo, int margen)
        {
            RecorteActivo = activo;
            if (activo)
            {
                Ventana = new Rectangle(margen, margen, Ancho - 2 * margen, Alto - 2 * margen);
            }
            else
            {
                Ventana = new Rectangle(0, 0, Ancho, Alto);
            }
        }

        public bool EstaDentro(int x, int y)
        {
            return x >= Ventana.Left && x < Ventana.Right && y >= Ventana.Top && y < Ventana.Bottom;
        }

        public void PonerPixel(int x, int y, Color color)
        {
            // Si el punto cae fuera de la ventana no se pinta.
            if (!EstaDentro(x, y))
            {
                return;
            }
            pixeles[y * Ancho + x] = color.ToArgb();
        }

        /// <summary>
        /// Devuelve el color del píxel como entero ARGB. Fuera del lienzo devuelve 0.
        /// </summary>
        public int LeerPixel(int x, int y)
        {
            if (x < 0 || x >= Ancho || y < 0 || y >= Alto)
            {
                return 0;
            }
            return pixeles[y * Ancho + x];
        }

        public void Limpiar(Color fondo)
        {
            int valor = fondo.ToArgb();
            for (int i = 0; i < pixeles.Length; i++)
            {
                pixeles[i] = valor;
            }
        }

        /// <summary>
        /// Copia el arreglo al Bitmap que se muestra en pantalla.
        /// Se copia todo de una vez porque Bitmap.SetPixel es muy lento.
        /// </summary>
        public void CopiarABitmap(Bitmap imagen)
        {
            Rectangle area = new Rectangle(0, 0, Ancho, Alto);
            BitmapData datos = imagen.LockBits(area, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(pixeles, 0, datos.Scan0, pixeles.Length);
            imagen.UnlockBits(datos);
        }
    }
}
