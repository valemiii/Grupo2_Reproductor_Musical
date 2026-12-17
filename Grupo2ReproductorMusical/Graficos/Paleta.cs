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

        public static Paleta Fuego()
        {
            return new Paleta("Fuego", Color.FromArgb(20, 5, 0),
                new Color[] { Color.FromArgb(150, 0, 0), Color.FromArgb(255, 120, 0), Color.FromArgb(255, 230, 80) });
        }

        public static Paleta Oceano()
        {
            return new Paleta("Océano", Color.FromArgb(0, 15, 30),
                new Color[] { Color.FromArgb(0, 80, 160), Color.FromArgb(0, 180, 200), Color.FromArgb(180, 255, 240) });
        }

        public static Paleta Bosque()
        {
            return new Paleta("Bosque", Color.FromArgb(5, 20, 10),
                new Color[] { Color.FromArgb(30, 120, 40), Color.FromArgb(120, 200, 60), Color.FromArgb(240, 240, 120) });
        }

        public static Paleta Arcoiris()
        {
            return new Paleta("Arcoíris", Color.FromArgb(15, 15, 15),
                new Color[] { Color.Red, Color.Orange, Color.Yellow, Color.Lime, Color.DeepSkyBlue, Color.Violet });
        }

        /// <summary>
        /// Lista de paletas para el ComboBox de personalización.
        /// </summary>
        public static List<Paleta> Todas()
        {
            List<Paleta> lista = new List<Paleta>();
            lista.Add(Neon());
            lista.Add(Fuego());
            lista.Add(Oceano());
            lista.Add(Bosque());
            lista.Add(Arcoiris());
            return lista;
        }
    }
}
