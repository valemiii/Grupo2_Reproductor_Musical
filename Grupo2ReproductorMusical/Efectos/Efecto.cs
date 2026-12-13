using Grupo2ReproductorMusical.Graficos;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Efectos
{
    /// <summary>
    /// Clase base de todos los efectos visuales.
    /// Cada efecto escribe su propia versión de Dibujar (polimorfismo).
    /// </summary>
    public abstract class Efecto
    {
        public abstract string Nombre { get; }

        /// <param name="lienzo">Donde se dibuja.</param>
        /// <param name="datos">Amplitud y frecuencias del instante actual.</param>
        /// <param name="paleta">Colores elegidos por el usuario.</param>
        /// <param name="tiempo">Segundos desde que arrancó el programa. Sirve para animar.</param>
        public abstract void Dibujar(Lienzo lienzo, DatosAudio datos, Paleta paleta, double tiempo);

        public override string ToString()
        {
            return Nombre;
        }
    }
}
