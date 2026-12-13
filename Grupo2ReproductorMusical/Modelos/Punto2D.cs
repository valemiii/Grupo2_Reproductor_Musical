namespace Grupo2ReproductorMusical.Modelos
{
    /// <summary>
    /// Punto en el plano. Se usa double para no perder precisión
    /// al rotar o escalar. Al dibujar se redondea a entero.
    /// </summary>
    public class Punto2D
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Punto2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        public int XEntero
        {
            get { return (int)System.Math.Round(X); }
        }

        public int YEntero
        {
            get { return (int)System.Math.Round(Y); }
        }
    }
}
