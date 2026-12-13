using System;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Grupo2ReproductorMusical.Audio
{
    /// <summary>
    /// Reproduce archivos MP3 o WAV con NAudio.
    /// AudioFileReader lee el archivo, el capturador guarda muestras
    /// y WaveOutEvent envía el sonido a los parlantes.
    /// </summary>
    public class ReproductorAudio : IDisposable
    {
        public const int TamanoMuestras = 1024;

        private AudioFileReader lector;
        private WaveOutEvent salida;
        private CapturadorMuestras capturador;
        private float volumen = 0.8f;

        public string NombreArchivo { get; private set; }

        public bool HayArchivo
        {
            get { return lector != null; }
        }

        public bool EstaSonando
        {
            get { return salida != null && salida.PlaybackState == PlaybackState.Playing; }
        }

        public int FrecuenciaMuestreo
        {
            get { return lector != null ? lector.WaveFormat.SampleRate : 44100; }
        }

        public TimeSpan Posicion
        {
            get { return lector != null ? lector.CurrentTime : TimeSpan.Zero; }
        }

        public TimeSpan Duracion
        {
            get { return lector != null ? lector.TotalTime : TimeSpan.Zero; }
        }

        /// <summary>
        /// Volumen de 0 a 1.
        /// </summary>
        public float Volumen
        {
            get { return volumen; }
            set
            {
                volumen = value;
                if (lector != null)
                {
                    lector.Volume = value;
                }
            }
        }

        public void Cargar(string ruta)
        {
            Liberar();
            lector = new AudioFileReader(ruta);
            lector.Volume = volumen;
            capturador = new CapturadorMuestras(lector, TamanoMuestras);

            salida = new WaveOutEvent();
            salida.DesiredLatency = 150;
            salida.Init(new SampleToWaveProvider16(capturador));
            NombreArchivo = System.IO.Path.GetFileName(ruta);
        }

        public void Reproducir()
        {
            if (salida == null)
            {
                return;
            }
            // Si la canción ya terminó, vuelve al inicio.
            if (lector.Position >= lector.Length)
            {
                lector.Position = 0;
            }
            salida.Play();
        }

        public void Pausar()
        {
            if (salida != null)
            {
                salida.Pause();
            }
        }

        public void Detener()
        {
            if (salida != null)
            {
                salida.Stop();
                lector.Position = 0;
                capturador.Limpiar();
            }
        }

        /// <summary>
        /// Entrega las últimas muestras que se enviaron a los parlantes.
        /// </summary>
        public void ObtenerMuestras(float[] destino)
        {
            if (capturador == null)
            {
                Array.Clear(destino, 0, destino.Length);
                return;
            }
            capturador.Copiar(destino);
        }

        private void Liberar()
        {
            if (salida != null)
            {
                salida.Stop();
                salida.Dispose();
                salida = null;
            }
            if (lector != null)
            {
                lector.Dispose();
                lector = null;
            }
            capturador = null;
        }

        public void Dispose()
        {
            Liberar();
        }
    }
}
