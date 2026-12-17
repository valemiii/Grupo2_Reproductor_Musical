using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Grupo2ReproductorMusical.Algoritmos;
using Grupo2ReproductorMusical.Audio;
using Grupo2ReproductorMusical.Efectos;
using Grupo2ReproductorMusical.Graficos;
using Grupo2ReproductorMusical.Modelos;

namespace Grupo2ReproductorMusical
{
    /// <summary>
    /// Ventana principal. Solo maneja los controles y llama a las otras clases.
    /// </summary>
    public partial class Form1 : Form
    {
        private Lienzo lienzo;
        private Bitmap imagen;
        private Paleta paleta = Paleta.Neon();
        private readonly ReproductorAudio reproductor = new ReproductorAudio();
        private readonly AnalizadorAudio analizador = new AnalizadorAudio();
        private readonly float[] muestras = new float[ReproductorAudio.TamanoMuestras];
        private readonly Stopwatch reloj = Stopwatch.StartNew();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // El lienzo tiene el mismo tamaño que el PictureBox.
            lienzo = new Lienzo(picLienzo.Width, picLienzo.Height);
            imagen = new Bitmap(picLienzo.Width, picLienzo.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            picLienzo.Image = imagen;
            CargarEfectos();
            CargarPaletas();
            lienzo.Limpiar(paleta.Fondo);
            lienzo.CopiarABitmap(imagen);
            picLienzo.Invalidate();
            tmrAnimacion.Start();
        }

        /// <summary>
        /// Llena la lista de efectos. Cada elemento es un objeto de una clase hija de Efecto.
        /// </summary>
        private void CargarEfectos()
        {
            cmbEfecto.Items.Add(new EfectoFormaOnda());
            cmbEfecto.Items.Add(new EfectoEspectro());
            cmbEfecto.Items.Add(new EfectoFiguras());
            cmbEfecto.Items.Add(new EfectoCurvas());
            cmbEfecto.Items.Add(new EfectoCubo3D());
            cmbEfecto.SelectedIndex = 0;
        }

        private void CargarPaletas()
        {
            foreach (Paleta p in Paleta.Todas())
            {
                cmbPaleta.Items.Add(p);
            }
            cmbPaleta.SelectedIndex = 0;
        }

        private void cmbPaleta_SelectedIndexChanged(object sender, EventArgs e)
        {
            Paleta elegida = cmbPaleta.SelectedItem as Paleta;
            if (elegida != null)
            {
                paleta = elegida;
            }
        }

        // ---------------- Reproductor ----------------

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogo = new OpenFileDialog())
            {
                dialogo.Title = "Seleccionar canción";
                dialogo.Filter = "Archivos de audio (*.mp3;*.wav)|*.mp3;*.wav";
                if (dialogo.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                try
                {
                    reproductor.Cargar(dialogo.FileName);
                    lblArchivo.Text = reproductor.NombreArchivo;
                    reproductor.Reproducir();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo abrir el archivo.\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnReproducir_Click(object sender, EventArgs e)
        {
            if (!reproductor.HayArchivo)
            {
                MessageBox.Show("Primero abre un archivo MP3 o WAV.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            reproductor.Reproducir();
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            reproductor.Pausar();
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            reproductor.Detener();
        }

        private void trkVolumen_Scroll(object sender, EventArgs e)
        {
            reproductor.Volumen = trkVolumen.Value / 100f;
            lblVolumen.Text = trkVolumen.Value + " %";
        }

        // ---------------- Recorte ----------------

        private void chkRecorte_CheckedChanged(object sender, EventArgs e)
        {
            lienzo.ConfigurarRecorte(chkRecorte.Checked, trkMargen.Value);
        }

        private void trkMargen_Scroll(object sender, EventArgs e)
        {
            lblMargen.Text = "Margen: " + trkMargen.Value;
            lienzo.ConfigurarRecorte(chkRecorte.Checked, trkMargen.Value);
        }

        /// <summary>
        /// Dibuja el borde de la ventana de recorte para que se vea el límite.
        /// </summary>
        private void DibujarBordeVentana()
        {
            if (!lienzo.RecorteActivo)
            {
                return;
            }
            Rectangle v = lienzo.Ventana;
            Color color = Color.Gray;
            Lineas.Bresenham(lienzo, v.Left, v.Top, v.Right - 1, v.Top, color);
            Lineas.Bresenham(lienzo, v.Right - 1, v.Top, v.Right - 1, v.Bottom - 1, color);
            Lineas.Bresenham(lienzo, v.Right - 1, v.Bottom - 1, v.Left, v.Bottom - 1, color);
            Lineas.Bresenham(lienzo, v.Left, v.Bottom - 1, v.Left, v.Top, color);
        }

        // ---------------- Animación ----------------

        /// <summary>
        /// Se ejecuta unas 30 veces por segundo.
        /// </summary>
        private void tmrAnimacion_Tick(object sender, EventArgs e)
        {
            lblInfo.Text = FormatoTiempo(reproductor.Posicion) + " / " + FormatoTiempo(reproductor.Duracion);

            // 1. Se leen las últimas muestras y se analizan.
            reproductor.ObtenerMuestras(muestras);
            DatosAudio datos = analizador.Analizar(muestras, reproductor.FrecuenciaMuestreo);

            // 2. Se borra el lienzo y el efecto elegido dibuja el cuadro.
            lienzo.Limpiar(paleta.Fondo);
            Efecto efecto = cmbEfecto.SelectedItem as Efecto;
            if (efecto != null)
            {
                efecto.Dibujar(lienzo, datos, paleta, reloj.Elapsed.TotalSeconds);
            }
            DibujarBordeVentana();

            // 3. Se copia el resultado a la pantalla.
            lienzo.CopiarABitmap(imagen);
            picLienzo.Invalidate();

            lblInfo.Text = lblInfo.Text + "  |  Amp " + datos.Amplitud.ToString("0.00")
                + "  |  " + datos.FrecuenciaDominante.ToString("0") + " Hz";
        }

        private string FormatoTiempo(TimeSpan t)
        {
            return ((int)t.TotalMinutes).ToString("00") + ":" + t.Seconds.ToString("00");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrAnimacion.Stop();
            reproductor.Dispose();
        }
    }
}
