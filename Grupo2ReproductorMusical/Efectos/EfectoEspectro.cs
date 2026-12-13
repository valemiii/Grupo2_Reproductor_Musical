using System;
using System.Drawing;
using Grupo2ReproductorMusical.Algoritmos;
using Grupo2ReproductorMusical.Graficos;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Efectos
{
    /// <summary>
    /// Barras dinámicas. Cada barra es una banda de frecuencia:
    /// a la izquierda los graves y a la derecha los agudos.
    /// La barra se pinta con líneas horizontales de Bresenham.
    /// </summary>
    public class EfectoEspectro : Efecto
    {
        public override string Nombre
        {
            get { return "Espectro de frecuencias"; }
        }

        public override void Dibujar(Lienzo lienzo, DatosAudio datos, Paleta paleta, double tiempo)
        {
            float[] bandas = datos.Bandas;
            int cantidad = bandas.Length;
            int anchoBarra = lienzo.Ancho / cantidad;
            int separacion = 3;
            int piso = lienzo.Alto - 10;
            int alturaMaxima = lienzo.Alto - 30;

            for (int b = 0; b < cantidad; b++)
            {
                int altura = (int)(bandas[b] * alturaMaxima);
                int xIzquierda = b * anchoBarra + separacion;
                int xDerecha = (b + 1) * anchoBarra - separacion;
                int yArriba = piso - altura;

                // Cada fila de la barra tiene un color según su altura.
                for (int y = piso; y >= yArriba; y--)
                {
                    double nivel = (piso - y) / (double)alturaMaxima;
                    Color color = paleta.ColorSegun(nivel);
                    Lineas.Bresenham(lienzo, xIzquierda, y, xDerecha, y, color);
                }

                // Una línea clara arriba de cada barra marca el valor actual.
                Color tope = paleta.ColorSegun(1);
                Lineas.Bresenham(lienzo, xIzquierda, yArriba - 3, xDerecha, yArriba - 3, tope);
            }
        }
    }
}
