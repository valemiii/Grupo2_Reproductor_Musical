using System;
using NAudio.Dsp;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical.Audio
{
    /// <summary>
    /// Calcula la amplitud y las frecuencias de las muestras.
    /// Para las frecuencias se usa la FFT de NAudio (permitida por el enunciado).
    /// </summary>
    public class AnalizadorAudio
    {
        private const int TamanoFFT = 1024;   // debe ser potencia de 2
        private const int Exponente = 10;     // 2^10 = 1024

        public const int CantidadBandas = 32;

        private readonly Complex[] datosFFT = new Complex[TamanoFFT];
        private readonly float[] bandasSuaves = new float[CantidadBandas];
        private float amplitudSuave;

        public DatosAudio Analizar(float[] muestras, int frecuenciaMuestreo)
        {
            DatosAudio datos = new DatosAudio();
            datos.Muestras = muestras;

            // 1. Amplitud: raíz del promedio de los cuadrados (RMS).
            double suma = 0;
            for (int i = 0; i < muestras.Length; i++)
            {
                suma += muestras[i] * muestras[i];
            }
            float rms = (float)Math.Sqrt(suma / muestras.Length);
            float amplitud = Math.Min(1f, rms * 3f);
            amplitudSuave = Suavizar(amplitudSuave, amplitud);
            datos.Amplitud = amplitudSuave;

            // 2. FFT: se aplica la ventana de Hamming y luego la transformada.
            for (int i = 0; i < TamanoFFT; i++)
            {
                datosFFT[i].X = muestras[i] * (float)FastFourierTransform.HammingWindow(i, TamanoFFT);
                datosFFT[i].Y = 0;
            }
            FastFourierTransform.FFT(true, Exponente, datosFFT);

            // Solo la primera mitad tiene información útil.
            int mitad = TamanoFFT / 2;
            float[] magnitudes = new float[mitad];
            int indiceMayor = 1;
            for (int k = 0; k < mitad; k++)
            {
                float re = datosFFT[k].X;
                float im = datosFFT[k].Y;
                magnitudes[k] = (float)Math.Sqrt(re * re + im * im);
                if (k > 0 && magnitudes[k] > magnitudes[indiceMayor])
                {
                    indiceMayor = k;
                }
            }
            datos.FrecuenciaDominante = indiceMayor * frecuenciaMuestreo / (float)TamanoFFT;

            // 3. Bandas: se agrupan las frecuencias. Las bandas altas abarcan más valores
            // porque el oído percibe las frecuencias de forma logarítmica.
            float[] bandas = new float[CantidadBandas];
            int inicio = 1; // el valor 0 es la componente continua y no se usa
            for (int b = 0; b < CantidadBandas; b++)
            {
                int fin = (int)Math.Pow(mitad, (b + 1) / (double)CantidadBandas);
                if (fin <= inicio) fin = inicio + 1;
                if (fin > mitad) fin = mitad;
                if (inicio >= fin) inicio = fin - 1;

                float promedio = 0;
                for (int k = inicio; k < fin; k++)
                {
                    promedio += magnitudes[k];
                }
                promedio = promedio / (fin - inicio);

                // Se pasa a decibeles y se lleva a un rango de 0 a 1.
                double decibeles = 20 * Math.Log10(promedio + 1e-9);
                float valor = (float)((decibeles + 70) / 60);
                if (valor < 0) valor = 0;
                if (valor > 1) valor = 1;

                bandasSuaves[b] = Suavizar(bandasSuaves[b], valor);
                bandas[b] = bandasSuaves[b];
                inicio = fin;
            }
            datos.Bandas = bandas;

            datos.Graves = Promedio(bandas, 0, 8);
            datos.Medios = Promedio(bandas, 8, 20);
            datos.Agudos = Promedio(bandas, 20, CantidadBandas);
            return datos;
        }

        /// <summary>
        /// Sube rápido y baja despacio para que la animación no parpadee.
        /// </summary>
        private float Suavizar(float anterior, float nuevo)
        {
            if (nuevo > anterior)
            {
                return nuevo;
            }
            return anterior * 0.85f + nuevo * 0.15f;
        }

        private float Promedio(float[] valores, int desde, int hasta)
        {
            float suma = 0;
            for (int i = desde; i < hasta; i++)
            {
                suma += valores[i];
            }
            return suma / (hasta - desde);
        }
    }
}
