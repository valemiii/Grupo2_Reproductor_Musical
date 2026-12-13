using System;
using System.Collections.Generic;
using System.Drawing;

namespace Grupo2ReproductorMusical.Graficos
{
    /// <summary>
    /// Conjunto de colores. ColorSegun recibe un valor de 0 a 1
    /// (por ejemplo la intensidad del audio) y devuelve un color mezclado.
    /// </summary>
    public class Paleta
    {
        public string Nombre { get; private set; }
        public Color Fondo { get; private set; }
        public Color[] Colores { get; private set; }

        public Paleta(string nombre, Color fondo, Color[] colores)
        {
            Nombre = nombre;
            Fondo = fondo;
            Colores = colores;
        }

        public Color ColorSegun(double valor)
        {
            if (valor < 0) valor = 0;
            if (valor > 1) valor = 1;

            // Se ubica el valor entre dos colores de la lista y se mezclan.
            double posicion = valor * (Colores.Length - 1);
            int indice = (int)posicion;
            if (indice >= Colores.Length - 1)
            {
                return Colores[Colores.Length - 1];
            }
            double t = posicion - indice;
            Color a = Colores[indice];
            Color b = Colores[indice + 1];
            int r = (int)(a.R + (b.R - a.R) * t);
            int g = (int)(a.G + (b.G - a.G) * t);
            int bl = (int)(a.B + (b.B - a.B) * t);
            return Color.FromArgb(255, r, g, bl);
        }

        public override string ToString()
        {
            return Nombre;
        }

        public static Paleta Neon()
        {
            return new Paleta("Neón", Color.FromArgb(10, 10, 25),
                new Color[] { Color.FromArgb(0, 200, 255), Color.FromArgb(180, 0, 255), Color.FromArgb(255, 0, 150) });
        }
    }
}
