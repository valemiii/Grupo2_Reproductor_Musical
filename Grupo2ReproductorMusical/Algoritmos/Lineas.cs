using System;
using System.Drawing;
using Grupo2ReproductorMusical.Graficos;

namespace Grupo2ReproductorMusical.Algoritmos
{
    /// <summary>
    /// Algoritmos para dibujar líneas: DDA y Bresenham.
    /// </summary>
    public static class Lineas
    {
        /// <summary>
        /// DDA: avanza en pasos iguales y suma un incremento decimal en x y en y.
        /// </summary>
        public static void DDA(Lienzo lienzo, int x0, int y0, int x1, int y1, Color color)
        {
            int dx = x1 - x0;
            int dy = y1 - y0;
            int pasos = Math.Max(Math.Abs(dx), Math.Abs(dy));

            if (pasos == 0)
            {
                lienzo.PonerPixel(x0, y0, color);
                return;
            }

            double incX = dx / (double)pasos;
            double incY = dy / (double)pasos;
            double x = x0;
            double y = y0;

            for (int i = 0; i <= pasos; i++)
            {
                lienzo.PonerPixel((int)Math.Round(x), (int)Math.Round(y), color);
                x = x + incX;
                y = y + incY;
            }
        }

        /// <summary>
        /// Bresenham: solo usa enteros. El error decide cuándo avanzar en x y cuándo en y.
        /// Funciona en los ocho octantes.
        /// </summary>
        public static void Bresenham(Lienzo lienzo, int x0, int y0, int x1, int y1, Color color)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int error = dx - dy;

            while (true)
            {
                lienzo.PonerPixel(x0, y0, color);
                if (x0 == x1 && y0 == y1)
                {
                    break;
                }

                int e2 = 2 * error;
                if (e2 > -dy)
                {
                    error = error - dy;
                    x0 = x0 + sx;
                }
                if (e2 < dx)
                {
                    error = error + dx;
                    y0 = y0 + sy;
                }
            }
        }
    }
}
