using System.Collections.Generic;
using System.Drawing;
using Grupo2ReproductorMusical.Graficos;

namespace Grupo2ReproductorMusical.Algoritmos
{
    /// <summary>
    /// Relleno por inundación (Flood Fill) con conectividad 4.
    /// Se usa una pila propia en vez de recursión porque la recursión
    /// puede desbordar la pila de llamadas en regiones grandes.
    /// </summary>
    public static class Relleno
    {
        public static void FloodFill(Lienzo lienzo, int x, int y, Color colorNuevo)
        {
            if (!lienzo.EstaDentro(x, y))
            {
                return;
            }

            int objetivo = lienzo.LeerPixel(x, y);
            int nuevo = colorNuevo.ToArgb();
            if (objetivo == nuevo)
            {
                return;
            }

            Stack<Point> pila = new Stack<Point>();
            pila.Push(new Point(x, y));

            while (pila.Count > 0)
            {
                Point p = pila.Pop();

                // Se ignoran los puntos fuera de la ventana o de otro color.
                if (!lienzo.EstaDentro(p.X, p.Y))
                {
                    continue;
                }
                if (lienzo.LeerPixel(p.X, p.Y) != objetivo)
                {
                    continue;
                }

                lienzo.PonerPixel(p.X, p.Y, colorNuevo);

                pila.Push(new Point(p.X + 1, p.Y));
                pila.Push(new Point(p.X - 1, p.Y));
                pila.Push(new Point(p.X, p.Y + 1));
                pila.Push(new Point(p.X, p.Y - 1));
            }
        }
    }
}
