using System;
using System.Collections.Generic;
using System.Drawing;
using Grupo2ReproductorMusical.Algoritmos;
using Grupo2ReproductorMusical.Graficos;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Efectos
{
    /// <summary>
    /// Círculos, elipses, líneas y polígonos que cambian con el audio.
    /// Usa punto medio, Flood Fill, Bresenham, recorte y transformaciones 2D.
    /// - Graves: tamaño del hexágono y de la elipse.
    /// - Medios: giro del hexágono y de los triángulos.
    /// - Agudos: ancho de la elipse.
    /// - Bandas: tamaño de los círculos y largo de las líneas.
    /// </summary>
    public class EfectoFiguras : Efecto
    {
        public override string Nombre
        {
            get { return "Figuras geométricas"; }
        }

        public override void Dibujar(Lienzo lienzo, DatosAudio datos, Paleta paleta, double tiempo)
        {
            double cx = lienzo.Ancho / 2.0;
            double cy = lienzo.Alto / 2.0;
            float[] bandas = datos.Bandas;

            // 1. Hexágono central: se escala, se rota y se traslada.
            double radio = 50 + datos.Graves * 90;
            double giro = tiempo * 0.6 + datos.Medios * 2;
            List<Punto2D> hexagono = Transformaciones2D.PoligonoRegular(6);
            hexagono = Transformaciones2D.Escalar(hexagono, radio, radio);
            hexagono = Transformaciones2D.Rotar(hexagono, giro);
            hexagono = Transformaciones2D.Trasladar(hexagono, cx, cy);

            Color borde = Color.White;
            Color relleno = paleta.ColorSegun(datos.Amplitud);
            List<Punto2D> dibujado = Recorte.Poligono(lienzo, hexagono, borde);

            // Se rellena desde el centro si ese punto sigue visible.
            int semillaX = (int)cx;
            int semillaY = (int)cy;
            if (dibujado.Count >= 3 && radio > 5 && lienzo.LeerPixel(semillaX, semillaY) == paleta.Fondo.ToArgb())
            {
                Relleno.FloodFill(lienzo, semillaX, semillaY, relleno);
            }

            // 2. Elipse alrededor del hexágono.
            int rx = (int)(radio + 40 + datos.Agudos * 120);
            int ry = (int)(radio * 0.6 + 20 + datos.Graves * 40);
            Circulos.ElipsePuntoMedio(lienzo, (int)cx, (int)cy, rx, ry, paleta.ColorSegun(datos.Agudos));

            // 3. Líneas que salen del centro como rayos.
            int rayos = bandas.Length;
            for (int i = 0; i < rayos; i++)
            {
                double angulo = 2 * Math.PI * i / rayos + tiempo * 0.3;
                double largo = radio + 20 + bandas[i] * 260;
                double x0 = cx + Math.Cos(angulo) * (radio + 10);
                double y0 = cy + Math.Sin(angulo) * (radio + 10);
                double x1 = cx + Math.Cos(angulo) * largo;
                double y1 = cy + Math.Sin(angulo) * largo;
                Recorte.Linea(lienzo, x0, y0, x1, y1, paleta.ColorSegun(bandas[i]));
            }

            // 4. Círculos que giran alrededor. Su posición cambia con el tiempo y los graves.
            int cantidadCirculos = 8;
            double orbita = 190 + datos.Graves * 40;
            for (int i = 0; i < cantidadCirculos; i++)
            {
                double angulo = 2 * Math.PI * i / cantidadCirculos - tiempo * 0.5;
                int x = (int)(cx + Math.Cos(angulo) * orbita * 1.5);
                int y = (int)(cy + Math.Sin(angulo) * orbita);
                float valor = bandas[i * bandas.Length / cantidadCirculos];
                int r = 8 + (int)(valor * 35);
                Circulos.CirculoPuntoMedio(lienzo, x, y, r, paleta.ColorSegun(valor));
            }

            // 5. Triángulos pequeños en una órbita más grande.
            // Al activar el recorte se ve cómo Sutherland-Hodgman corta sus bordes.
            for (int i = 0; i < 6; i++)
            {
                double angulo = 2 * Math.PI * i / 6 + tiempo * 0.4;
                double tx = cx + Math.Cos(angulo) * 330;
                double ty = cy + Math.Sin(angulo) * 210;
                double tamano = 25 + datos.Medios * 30;

                List<Punto2D> triangulo = Transformaciones2D.PoligonoRegular(3);
                triangulo = Transformaciones2D.Escalar(triangulo, tamano, tamano);
                triangulo = Transformaciones2D.Rotar(triangulo, -giro * 2);
                triangulo = Transformaciones2D.Trasladar(triangulo, tx, ty);
                Recorte.Poligono(lienzo, triangulo, paleta.ColorSegun(datos.Medios));
            }
        }
    }
}
