using System;
using NAudio.Wave;

namespace Grupo2ReproductorMusical.Audio
{
    /// <summary>
    /// Se pone entre el archivo y la salida de audio. Deja pasar el sonido
    /// y guarda una copia de las últimas muestras para poder analizarlas.
    /// Las muestras se guardan en mono (promedio de los canales).
    /// </summary>
    public class CapturadorMuestras : ISampleProvider
    {
        private readonly ISampleProvider fuente;
        private readonly float[] ultimas;
        private int posicion;
        private readonly object candado = new object();

        public CapturadorMuestras(ISampleProvider fuente, int cantidad)
        {
            this.fuente = fuente;
            ultimas = new float[cantidad];
        }

        public WaveFormat WaveFormat
        {
            get { return fuente.WaveFormat; }
        }

        /// <summary>
        /// NAudio llama a este método cada vez que necesita más sonido.
        /// </summary>
        public int Read(float[] buffer, int offset, int count)
        {
            int leidas = fuente.Read(buffer, offset, count);
            int canales = fuente.WaveFormat.Channels;

            // Este método corre en otro hilo, por eso se usa lock.
            lock (candado)
            {
                for (int i = 0; i + canales - 1 < leidas; i += canales)
                {
                    float suma = 0;
                    for (int c = 0; c < canales; c++)
                    {
                        suma += buffer[offset + i + c];
                    }
                    ultimas[posicion] = suma / canales;
                    posicion = (posicion + 1) % ultimas.Length;
                }
            }
            return leidas;
        }

        /// <summary>
        /// Copia las últimas muestras en orden, de la más vieja a la más nueva.
        /// </summary>
        public void Copiar(float[] destino)
        {
            lock (candado)
            {
                int n = Math.Min(destino.Length, ultimas.Length);
                for (int i = 0; i < n; i++)
                {
                    destino[i] = ultimas[(posicion + i) % ultimas.Length];
                }
            }
        }

        public void Limpiar()
        {
            lock (candado)
            {
                Array.Clear(ultimas, 0, ultimas.Length);
            }
        }
    }
}
