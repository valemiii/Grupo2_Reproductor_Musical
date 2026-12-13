using System;
using System.Drawing;
using System.Windows.Forms;
using Grupo2ReproductorMusical.Audio;
using Grupo2ReproductorMusical.Graficos;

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
            cmbPaleta.Items.Add(paleta);
            cmbPaleta.SelectedIndex = 0;
            lienzo.Limpiar(paleta.Fondo);
            lienzo.CopiarABitmap(imagen);
            picLienzo.Invalidate();
            tmrAnimacion.Start();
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

        // ---------------- Animación ----------------

        /// <summary>
        /// Se ejecuta unas 30 veces por segundo.
        /// </summary>
        private void tmrAnimacion_Tick(object sender, EventArgs e)
        {
            lblInfo.Text = FormatoTiempo(reproductor.Posicion) + " / " + FormatoTiempo(reproductor.Duracion);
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
