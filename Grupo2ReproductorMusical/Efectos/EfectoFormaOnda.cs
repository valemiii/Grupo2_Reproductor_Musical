using System.Drawing;
using Grupo2ReproductorMusical.Algoritmos;
using Grupo2ReproductorMusical.Graficos;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Efectos
{
    /// <summary>
    /// Dibuja la amplitud de la señal en función del tiempo.
    /// Cada muestra es un punto y los puntos se unen con líneas DDA.
    /// </summary>
    public class EfectoFormaOnda : Efecto
    {
        public override string Nombre
        {
            get { return "Forma de onda"; }
        }

        public override void Dibujar(Lienzo lienzo, DatosAudio datos, Paleta paleta, double tiempo)
        {
            int centroY = lienzo.Alto / 2;
            float[] muestras = datos.Muestras;

            // Línea central de referencia con Bresenham.
            // Se usa el primer color de la paleta pero más oscuro.
            Color c = paleta.ColorSegun(0);
            Color colorEje = Color.FromArgb(c.R / 3, c.G / 3, c.B / 3);
            Lineas.Bresenham(lienzo, 0, centroY, lienzo.Ancho - 1, centroY, colorEje);

            Color color = paleta.ColorSegun(datos.Amplitud);
            double escalaY = lienzo.Alto * 0.45;

            int xAnterior = 0;
            int yAnterior = centroY - (int)(muestras[0] * escalaY);
            for (int x = 1; x < lienzo.Ancho; x++)
            {
                // Se reparte el arreglo de muestras a lo ancho del lienzo.
                int indice = x * (muestras.Length - 1) / (lienzo.Ancho - 1);
                int y = centroY - (int)(muestras[indice] * escalaY);
                Lineas.DDA(lienzo, xAnterior, yAnterior, x, y, color);
                xAnterior = x;
                yAnterior = y;
            }
        }
    }
}
