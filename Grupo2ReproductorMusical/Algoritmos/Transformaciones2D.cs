using System;
using System.Collections.Generic;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Algoritmos
{
    /// <summary>
    /// Transformaciones geométricas en 2D: traslación, escalado y rotación.
    /// Cada método devuelve una lista nueva y no cambia la original.
    /// </summary>
    public static class Transformaciones2D
    {
        public static List<Punto2D> Trasladar(List<Punto2D> puntos, double dx, double dy)
        {
            List<Punto2D> resultado = new List<Punto2D>();
            foreach (Punto2D p in puntos)
            {
                resultado.Add(new Punto2D(p.X + dx, p.Y + dy));
            }
            return resultado;
        }

        /// <summary>
        /// Escala respecto al origen (0, 0).
        /// </summary>
        public static List<Punto2D> Escalar(List<Punto2D> puntos, double sx, double sy)
        {
            List<Punto2D> resultado = new List<Punto2D>();
            foreach (Punto2D p in puntos)
            {
                resultado.Add(new Punto2D(p.X * sx, p.Y * sy));
            }
            return resultado;
        }

        /// <summary>
        /// Rota respecto al origen. El ángulo va en radianes.
        /// x' = x cos(a) - y sen(a)
        /// y' = x sen(a) + y cos(a)
        /// </summary>
        public static List<Punto2D> Rotar(List<Punto2D> puntos, double angulo)
        {
            double cos = Math.Cos(angulo);
            double sen = Math.Sin(angulo);
            List<Punto2D> resultado = new List<Punto2D>();
            foreach (Punto2D p in puntos)
            {
                resultado.Add(new Punto2D(p.X * cos - p.Y * sen, p.X * sen + p.Y * cos));
            }
            return resultado;
        }

        /// <summary>
        /// Polígono regular de radio 1 centrado en el origen. Sirve como figura base.
        /// </summary>
        public static List<Punto2D> PoligonoRegular(int lados)
        {
            List<Punto2D> puntos = new List<Punto2D>();
            for (int i = 0; i < lados; i++)
            {
                double angulo = 2 * Math.PI * i / lados;
                puntos.Add(new Punto2D(Math.Cos(angulo), Math.Sin(angulo)));
            }
            return puntos;
        }
    }
}
