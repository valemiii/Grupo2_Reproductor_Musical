using System.Collections.Generic;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Algoritmos
{
    /// <summary>
    /// Curvas paramétricas: Bézier cúbica y B-Spline cúbica uniforme.
    /// Las dos devuelven una lista de puntos. Después se unen con líneas.
    /// </summary>
    public static class Curvas
    {
        /// <summary>
        /// Bézier cúbica con los polinomios de Bernstein:
        /// B(t) = (1-t)^3 P0 + 3(1-t)^2 t P1 + 3(1-t) t^2 P2 + t^3 P3, con t de 0 a 1.
        /// </summary>
        public static List<Punto2D> Bezier(Punto2D p0, Punto2D p1, Punto2D p2, Punto2D p3, int pasos)
        {
            List<Punto2D> puntos = new List<Punto2D>();
            for (int i = 0; i <= pasos; i++)
            {
                double t = i / (double)pasos;
                double u = 1 - t;
                double b0 = u * u * u;
                double b1 = 3 * u * u * t;
                double b2 = 3 * u * t * t;
                double b3 = t * t * t;
                double x = b0 * p0.X + b1 * p1.X + b2 * p2.X + b3 * p3.X;
                double y = b0 * p0.Y + b1 * p1.Y + b2 * p2.Y + b3 * p3.Y;
                puntos.Add(new Punto2D(x, y));
            }
            return puntos;
        }

        /// <summary>
        /// B-Spline cúbica uniforme. Cada grupo de 4 puntos de control seguidos
        /// forma un tramo. La curva pasa cerca de los puntos pero no por ellos.
        /// </summary>
        public static List<Punto2D> BSpline(List<Punto2D> control, int pasosPorTramo)
        {
            List<Punto2D> puntos = new List<Punto2D>();
            for (int i = 0; i + 3 < control.Count; i++)
            {
                Punto2D p0 = control[i];
                Punto2D p1 = control[i + 1];
                Punto2D p2 = control[i + 2];
                Punto2D p3 = control[i + 3];

                for (int j = 0; j <= pasosPorTramo; j++)
                {
                    double t = j / (double)pasosPorTramo;
                    double t2 = t * t;
                    double t3 = t2 * t;
                    // Funciones base de la B-Spline cúbica uniforme.
                    double b0 = (-t3 + 3 * t2 - 3 * t + 1) / 6;
                    double b1 = (3 * t3 - 6 * t2 + 4) / 6;
                    double b2 = (-3 * t3 + 3 * t2 + 3 * t + 1) / 6;
                    double b3 = t3 / 6;
                    double x = b0 * p0.X + b1 * p1.X + b2 * p2.X + b3 * p3.X;
                    double y = b0 * p0.Y + b1 * p1.Y + b2 * p2.Y + b3 * p3.Y;
                    puntos.Add(new Punto2D(x, y));
                }
            }
            return puntos;
        }
    }
}
