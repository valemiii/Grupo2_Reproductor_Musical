using System.Collections.Generic;
using System.Drawing;
using Grupo2ReproductorMusical.Graficos;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Algoritmos
{
    /// <summary>
    /// Recorte contra la ventana del lienzo.
    /// Cohen-Sutherland recorta líneas y Sutherland-Hodgman recorta polígonos.
    /// </summary>
    public static class Recorte
    {
        // Códigos de región de Cohen-Sutherland (4 bits).
        private const int Dentro = 0;     // 0000
        private const int Izquierda = 1;  // 0001
        private const int Derecha = 2;    // 0010
        private const int Abajo = 4;      // 0100 (y mayor, abajo en pantalla)
        private const int Arriba = 8;     // 1000 (y menor, arriba en pantalla)

        private static int Codigo(double x, double y, Rectangle v)
        {
            int codigo = Dentro;
            if (x < v.Left) codigo |= Izquierda;
            else if (x > v.Right - 1) codigo |= Derecha;
            if (y < v.Top) codigo |= Arriba;
            else if (y > v.Bottom - 1) codigo |= Abajo;
            return codigo;
        }

        /// <summary>
        /// Recorta la línea a la ventana. Devuelve false si queda totalmente afuera.
        /// Los valores se modifican por referencia con el resultado recortado.
        /// </summary>
        public static bool CohenSutherland(ref double x0, ref double y0, ref double x1, ref double y1, Rectangle v)
        {
            double xMin = v.Left, xMax = v.Right - 1, yMin = v.Top, yMax = v.Bottom - 1;
            int codigo0 = Codigo(x0, y0, v);
            int codigo1 = Codigo(x1, y1, v);

            while (true)
            {
                if ((codigo0 | codigo1) == 0)
                {
                    return true;   // los dos puntos están dentro
                }
                if ((codigo0 & codigo1) != 0)
                {
                    return false;  // los dos están del mismo lado afuera
                }

                // Se toma el punto que está afuera y se mueve hasta el borde.
                int codigoFuera = codigo0 != 0 ? codigo0 : codigo1;
                double x = 0, y = 0;

                if ((codigoFuera & Arriba) != 0)
                {
                    x = x0 + (x1 - x0) * (yMin - y0) / (y1 - y0);
                    y = yMin;
                }
                else if ((codigoFuera & Abajo) != 0)
                {
                    x = x0 + (x1 - x0) * (yMax - y0) / (y1 - y0);
                    y = yMax;
                }
                else if ((codigoFuera & Derecha) != 0)
                {
                    y = y0 + (y1 - y0) * (xMax - x0) / (x1 - x0);
                    x = xMax;
                }
                else if ((codigoFuera & Izquierda) != 0)
                {
                    y = y0 + (y1 - y0) * (xMin - x0) / (x1 - x0);
                    x = xMin;
                }

                if (codigoFuera == codigo0)
                {
                    x0 = x; y0 = y;
                    codigo0 = Codigo(x0, y0, v);
                }
                else
                {
                    x1 = x; y1 = y;
                    codigo1 = Codigo(x1, y1, v);
                }
            }
        }

        /// <summary>
        /// Recorta la línea con Cohen-Sutherland contra la ventana actual
        /// y después la dibuja con Bresenham. Sin recorte la ventana es todo el lienzo.
        /// </summary>
        public static void Linea(Lienzo lienzo, double x0, double y0, double x1, double y1, Color color)
        {
            bool visible = CohenSutherland(ref x0, ref y0, ref x1, ref y1, lienzo.Ventana);
            if (!visible)
            {
                return;
            }
            Lineas.Bresenham(lienzo, (int)System.Math.Round(x0), (int)System.Math.Round(y0),
                (int)System.Math.Round(x1), (int)System.Math.Round(y1), color);
        }

        /// <summary>
        /// Sutherland-Hodgman: recorta el polígono contra los cuatro bordes, uno por uno.
        /// </summary>
        public static List<Punto2D> SutherlandHodgman(List<Punto2D> poligono, Rectangle v)
        {
            List<Punto2D> resultado = poligono;
            for (int borde = 0; borde < 4; borde++)
            {
                resultado = RecortarContraBorde(resultado, borde, v);
                if (resultado.Count == 0)
                {
                    break;
                }
            }
            return resultado;
        }

        // borde: 0 = izquierdo, 1 = derecho, 2 = superior, 3 = inferior
        private static List<Punto2D> RecortarContraBorde(List<Punto2D> entrada, int borde, Rectangle v)
        {
            List<Punto2D> salida = new List<Punto2D>();
            for (int i = 0; i < entrada.Count; i++)
            {
                Punto2D actual = entrada[i];
                Punto2D anterior = entrada[(i + entrada.Count - 1) % entrada.Count];
                bool actualDentro = EstaDentroDelBorde(actual, borde, v);
                bool anteriorDentro = EstaDentroDelBorde(anterior, borde, v);

                if (actualDentro)
                {
                    if (!anteriorDentro)
                    {
                        salida.Add(Interseccion(anterior, actual, borde, v));
                    }
                    salida.Add(actual);
                }
                else if (anteriorDentro)
                {
                    salida.Add(Interseccion(anterior, actual, borde, v));
                }
            }
            return salida;
        }

        private static bool EstaDentroDelBorde(Punto2D p, int borde, Rectangle v)
        {
            switch (borde)
            {
                case 0: return p.X >= v.Left;
                case 1: return p.X <= v.Right - 1;
                case 2: return p.Y >= v.Top;
                default: return p.Y <= v.Bottom - 1;
            }
        }

        private static Punto2D Interseccion(Punto2D a, Punto2D b, int borde, Rectangle v)
        {
            double t;
            switch (borde)
            {
                case 0: t = (v.Left - a.X) / (b.X - a.X); break;
                case 1: t = (v.Right - 1 - a.X) / (b.X - a.X); break;
                case 2: t = (v.Top - a.Y) / (b.Y - a.Y); break;
                default: t = (v.Bottom - 1 - a.Y) / (b.Y - a.Y); break;
            }
            return new Punto2D(a.X + t * (b.X - a.X), a.Y + t * (b.Y - a.Y));
        }

        /// <summary>
        /// Recorta el polígono con Sutherland-Hodgman contra la ventana actual
        /// y dibuja su contorno. Devuelve el polígono que quedó.
        /// </summary>
        public static List<Punto2D> Poligono(Lienzo lienzo, List<Punto2D> puntos, Color color)
        {
            List<Punto2D> dibujar = SutherlandHodgman(puntos, lienzo.Ventana);
            for (int i = 0; i < dibujar.Count; i++)
            {
                Punto2D a = dibujar[i];
                Punto2D b = dibujar[(i + 1) % dibujar.Count];
                Lineas.Bresenham(lienzo, a.XEntero, a.YEntero, b.XEntero, b.YEntero, color);
            }
            return dibujar;
        }
    }
}
