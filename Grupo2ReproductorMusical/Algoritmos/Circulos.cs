using System.Drawing;
using Grupo2ReproductorMusical.Graficos;

namespace Grupo2ReproductorMusical.Algoritmos
{
    /// <summary>
    /// Algoritmo del punto medio para círculos y elipses.
    /// </summary>
    public static class Circulos
    {
        /// <summary>
        /// Calcula un octante y lo copia a los otros siete por simetría.
        /// </summary>
        public static void CirculoPuntoMedio(Lienzo lienzo, int xc, int yc, int r, Color color)
        {
            int x = 0;
            int y = r;
            int p = 1 - r;

            Simetria8(lienzo, xc, yc, x, y, color);
            while (x < y)
            {
                x++;
                if (p < 0)
                {
                    p = p + 2 * x + 1;
                }
                else
                {
                    y--;
                    p = p + 2 * (x - y) + 1;
                }
                Simetria8(lienzo, xc, yc, x, y, color);
            }
        }

        private static void Simetria8(Lienzo lienzo, int xc, int yc, int x, int y, Color color)
        {
            lienzo.PonerPixel(xc + x, yc + y, color);
            lienzo.PonerPixel(xc - x, yc + y, color);
            lienzo.PonerPixel(xc + x, yc - y, color);
            lienzo.PonerPixel(xc - x, yc - y, color);
            lienzo.PonerPixel(xc + y, yc + x, color);
            lienzo.PonerPixel(xc - y, yc + x, color);
            lienzo.PonerPixel(xc + y, yc - x, color);
            lienzo.PonerPixel(xc - y, yc - x, color);
        }

        /// <summary>
        /// Elipse por punto medio. Se divide en dos regiones:
        /// en la región 1 la pendiente es menor a 1 y se avanza en x,
        /// en la región 2 la pendiente es mayor a 1 y se avanza en y.
        /// </summary>
        public static void ElipsePuntoMedio(Lienzo lienzo, int xc, int yc, int rx, int ry, Color color)
        {
            double rx2 = rx * rx;
            double ry2 = ry * ry;
            double x = 0;
            double y = ry;

            // Región 1
            double p1 = ry2 - rx2 * ry + 0.25 * rx2;
            while (2 * ry2 * x < 2 * rx2 * y)
            {
                Simetria4(lienzo, xc, yc, (int)x, (int)y, color);
                x++;
                if (p1 < 0)
                {
                    p1 = p1 + 2 * ry2 * x + ry2;
                }
                else
                {
                    y--;
                    p1 = p1 + 2 * ry2 * x - 2 * rx2 * y + ry2;
                }
            }

            // Región 2
            double p2 = ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1) * (y - 1) - rx2 * ry2;
            while (y >= 0)
            {
                Simetria4(lienzo, xc, yc, (int)x, (int)y, color);
                y--;
                if (p2 > 0)
                {
                    p2 = p2 - 2 * rx2 * y + rx2;
                }
                else
                {
                    x++;
                    p2 = p2 + 2 * ry2 * x - 2 * rx2 * y + rx2;
                }
            }
        }

        private static void Simetria4(Lienzo lienzo, int xc, int yc, int x, int y, Color color)
        {
            lienzo.PonerPixel(xc + x, yc + y, color);
            lienzo.PonerPixel(xc - x, yc + y, color);
            lienzo.PonerPixel(xc + x, yc - y, color);
            lienzo.PonerPixel(xc - x, yc - y, color);
        }
    }
}
