namespace Grupo2ReproductorMusical.Modelos
{
    /// <summary>
    /// Resultado del análisis de un instante de audio.
    /// Todos los valores van de 0 a 1 para que los efectos sean fáciles de escribir.
    /// </summary>
    public class DatosAudio
    {
        /// <summary>Muestras de la señal en el tiempo (de -1 a 1).</summary>
        public float[] Muestras { get; set; }

        /// <summary>Energía de cada banda de frecuencia (de 0 a 1).</summary>
        public float[] Bandas { get; set; }

        /// <summary>Amplitud general o intensidad (de 0 a 1).</summary>
        public float Amplitud { get; set; }

        public float Graves { get; set; }
        public float Medios { get; set; }
        public float Agudos { get; set; }

        /// <summary>Frecuencia con más energía, en Hz.</summary>
        public float FrecuenciaDominante { get; set; }
    }
}
