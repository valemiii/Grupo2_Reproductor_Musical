using System;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Algoritmos
{
    /// <summary>
    /// Transformaciones en 3D y proyección en perspectiva.
    /// Se trabaja con un punto a la vez para que sea fácil de seguir.
    /// </summary>
    public static class Transformaciones3D
    {
        public static Punto3D Trasladar(Punto3D p, double dx, double dy, double dz)
        {
            return new Punto3D(p.X + dx, p.Y + dy, p.Z + dz);
        }

        public static Punto3D Escalar(Punto3D p, double s)
        {
            return new Punto3D(p.X * s, p.Y * s, p.Z * s);
        }

        /// <summary>Rotación alrededor del eje X (cambian Y y Z).</summary>
        public static Punto3D RotarX(Punto3D p, double a)
        {
            double cos = Math.Cos(a), sen = Math.Sin(a);
            return new Punto3D(p.X, p.Y * cos - p.Z * sen, p.Y * sen + p.Z * cos);
        }

        /// <summary>Rotación alrededor del eje Y (cambian X y Z).</summary>
        public static Punto3D RotarY(Punto3D p, double a)
        {
            double cos = Math.Cos(a), sen = Math.Sin(a);
            return new Punto3D(p.X * cos + p.Z * sen, p.Y, -p.X * sen + p.Z * cos);
        }

        /// <summary>Rotación alrededor del eje Z (cambian X y Y).</summary>
        public static Punto3D RotarZ(Punto3D p, double a)
        {
            double cos = Math.Cos(a), sen = Math.Sin(a);
            return new Punto3D(p.X * cos - p.Y * sen, p.X * sen + p.Y * cos, p.Z);
        }

        /// <summary>
        /// Proyección en perspectiva por triángulos semejantes:
        /// x' = x * d / z  y  y' = y * d / z.
        /// Lo que está más lejos (z mayor) se ve más pequeño.
        /// </summary>
        public static Punto2D Proyectar(Punto3D p, double distanciaFocal, double centroX, double centroY)
        {
            double z = p.Z;
            if (z < 1)
            {
                z = 1; // evita dividir para cero si el punto pasa detrás de la cámara
            }
            double x = p.X * distanciaFocal / z;
            double y = p.Y * distanciaFocal / z;
            // En pantalla la y crece hacia abajo, por eso se resta.
            return new Punto2D(centroX + x, centroY - y);
        }
    }
}
