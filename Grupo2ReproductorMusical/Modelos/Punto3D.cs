namespace Grupo2ReproductorMusical.Modelos
{
    /// <summary>
    /// Punto en el espacio. Z crece hacia el fondo de la pantalla.
    /// </summary>
    public class Punto3D
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Punto3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }
}
