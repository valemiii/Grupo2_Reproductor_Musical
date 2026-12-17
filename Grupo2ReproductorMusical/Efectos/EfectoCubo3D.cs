using System;
using System.Collections.Generic;
using System.Drawing;
using Grupo2ReproductorMusical.Algoritmos;
using Grupo2ReproductorMusical.Graficos;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Efectos
{
    /// <summary>
    /// Efecto 3D con modelo Wireframe (solo aristas).
    /// Hay dos cubos: uno grande que crece con los graves
    /// y uno pequeño adentro que gira al revés con los agudos.
    /// Cada vértice se escala, se rota, se aleja de la cámara y se proyecta en perspectiva.
    /// </summary>
    public class EfectoCubo3D : Efecto
    {
        // Ocho vértices del cubo de lado 2 centrado en el origen.
        private readonly Punto3D[] vertices =
        {
            new Punto3D(-1, -1, -1), new Punto3D(1, -1, -1), new Punto3D(1, 1, -1), new Punto3D(-1, 1, -1),
            new Punto3D(-1, -1, 1),  new Punto3D(1, -1, 1),  new Punto3D(1, 1, 1),  new Punto3D(-1, 1, 1)
        };

        // Doce aristas: pares de índices de vértices.
        private readonly int[,] aristas =
        {
            { 0, 1 }, { 1, 2 }, { 2, 3 }, { 3, 0 },   // cara de atrás
            { 4, 5 }, { 5, 6 }, { 6, 7 }, { 7, 4 },   // cara de adelante
            { 0, 4 }, { 1, 5 }, { 2, 6 }, { 3, 7 }    // uniones
        };

        private const double DistanciaFocal = 500;
        private const double DistanciaCamara = 600;

        public override string Nombre
        {
            get { return "Cubo 3D Wireframe"; }
        }

        public override void Dibujar(Lienzo lienzo, DatosAudio datos, Paleta paleta, double tiempo)
        {
            double cx = lienzo.Ancho / 2.0;
            double cy = lienzo.Alto / 2.0;

            // Cubo grande
            double escala = 90 + datos.Graves * 70;
            double rotX = tiempo * 0.7;
            double rotY = tiempo * 0.5 + datos.Medios * 1.5;
            double rotZ = datos.Agudos * 0.6;
            DibujarCubo(lienzo, escala, rotX, rotY, rotZ, cx, cy, paleta.ColorSegun(datos.Amplitud));

            // Cubo pequeño, gira en sentido contrario
            double escalaChica = 35 + datos.Agudos * 45;
            DibujarCubo(lienzo, escalaChica, -rotX * 1.5, -rotY * 1.5, rotZ, cx, cy, paleta.ColorSegun(1 - datos.Amplitud));
        }

        private void DibujarCubo(Lienzo lienzo, double escala, double rotX, double rotY, double rotZ,
            double cx, double cy, Color color)
        {
            List<Punto2D> proyectados = new List<Punto2D>();
            foreach (Punto3D v in vertices)
            {
                Punto3D p = Transformaciones3D.Escalar(v, escala);
                p = Transformaciones3D.RotarX(p, rotX);
                p = Transformaciones3D.RotarY(p, rotY);
                p = Transformaciones3D.RotarZ(p, rotZ);
                p = Transformaciones3D.Trasladar(p, 0, 0, DistanciaCamara);
                proyectados.Add(Transformaciones3D.Proyectar(p, DistanciaFocal, cx, cy));
            }

            for (int i = 0; i < aristas.GetLength(0); i++)
            {
                Punto2D a = proyectados[aristas[i, 0]];
                Punto2D b = proyectados[aristas[i, 1]];
                Recorte.Linea(lienzo, a.X, a.Y, b.X, b.Y, color);
            }

            // Los vértices se marcan con círculos pequeños.
            foreach (Punto2D p in proyectados)
            {
                Circulos.CirculoPuntoMedio(lienzo, p.XEntero, p.YEntero, 4, color);
            }
        }
    }
}
