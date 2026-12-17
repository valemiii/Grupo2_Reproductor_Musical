using System;
using System.Collections.Generic;
using System.Drawing;
using Grupo2ReproductorMusical.Algoritmos;
using Grupo2ReproductorMusical.Graficos;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Efectos
{
    /// <summary>
    /// Arriba: varias curvas Bézier que ondulan con los graves y los agudos.
    /// Abajo: una B-Spline cuyos puntos de control suben según cada banda.
    /// </summary>
    public class EfectoCurvas : Efecto
    {
        public override string Nombre
        {
            get { return "Curvas Bézier y B-Spline"; }
        }

        public override void Dibujar(Lienzo lienzo, DatosAudio datos, Paleta paleta, double tiempo)
        {
            int ancho = lienzo.Ancho;
            int alto = lienzo.Alto;

            // 1. Curvas Bézier. Los extremos quedan fijos y los puntos del medio se mueven.
            double centroBezier = alto * 0.3;
            int cantidadCurvas = 5;
            for (int i = 0; i < cantidadCurvas; i++)
            {
                double fase = tiempo * 2 + i * 0.8;
                double fuerzaGraves = (40 + datos.Graves * alto * 0.35) * Math.Sin(fase);
                double fuerzaAgudos = (40 + datos.Agudos * alto * 0.35) * Math.Cos(fase * 1.3);

                Punto2D p0 = new Punto2D(0, centroBezier);
                Punto2D p1 = new Punto2D(ancho * 0.33, centroBezier - fuerzaGraves);
                Punto2D p2 = new Punto2D(ancho * 0.66, centroBezier + fuerzaAgudos);
                Punto2D p3 = new Punto2D(ancho - 1, centroBezier);

                List<Punto2D> curva = Curvas.Bezier(p0, p1, p2, p3, 120);
                Color color = paleta.ColorSegun(i / (double)(cantidadCurvas - 1) * 0.5 + datos.Amplitud * 0.5);
                DibujarLista(lienzo, curva, color);
            }

            // 2. B-Spline. Un punto de control por cada dos bandas.
            float[] bandas = datos.Bandas;
            int cantidad = bandas.Length / 2;
            double piso = alto * 0.92;
            List<Punto2D> control = new List<Punto2D>();
            for (int i = 0; i < cantidad; i++)
            {
                double x = i * (ancho - 1) / (double)(cantidad - 1);
                double y = piso - bandas[i * 2] * alto * 0.5;
                control.Add(new Punto2D(x, y));
            }

            // Polígono de control en color tenue y puntos de control como círculos pequeños.
            Color tenue = paleta.ColorSegun(0);
            tenue = Color.FromArgb(tenue.R / 2, tenue.G / 2, tenue.B / 2);
            DibujarLista(lienzo, control, tenue);
            foreach (Punto2D p in control)
            {
                Circulos.CirculoPuntoMedio(lienzo, p.XEntero, p.YEntero, 3, tenue);
            }

            List<Punto2D> spline = Curvas.BSpline(control, 12);
            DibujarLista(lienzo, spline, paleta.ColorSegun(datos.Amplitud + 0.3));
        }

        /// <summary>
        /// Une los puntos seguidos con líneas recortadas.
        /// </summary>
        private void DibujarLista(Lienzo lienzo, List<Punto2D> puntos, Color color)
        {
            for (int i = 0; i + 1 < puntos.Count; i++)
            {
                Recorte.Linea(lienzo, puntos[i].X, puntos[i].Y, puntos[i + 1].X, puntos[i + 1].Y, color);
            }
        }
    }
}
