using System;
using System.Drawing;
using System.Windows.Forms;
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
        }
    }
}
