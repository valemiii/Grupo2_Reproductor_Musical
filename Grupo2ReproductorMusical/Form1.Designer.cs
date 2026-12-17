namespace Grupo2ReproductorMusical
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlControles = new System.Windows.Forms.Panel();
            this.btnAbrir = new System.Windows.Forms.Button();
            this.btnReproducir = new System.Windows.Forms.Button();
            this.btnPausar = new System.Windows.Forms.Button();
            this.btnDetener = new System.Windows.Forms.Button();
            this.lblVolumenTitulo = new System.Windows.Forms.Label();
            this.trkVolumen = new System.Windows.Forms.TrackBar();
            this.lblVolumen = new System.Windows.Forms.Label();
            this.lblArchivo = new System.Windows.Forms.Label();
            this.lblEfecto = new System.Windows.Forms.Label();
            this.cmbEfecto = new System.Windows.Forms.ComboBox();
            this.lblPaleta = new System.Windows.Forms.Label();
            this.cmbPaleta = new System.Windows.Forms.ComboBox();
            this.chkRecorte = new System.Windows.Forms.CheckBox();
            this.lblMargen = new System.Windows.Forms.Label();
            this.trkMargen = new System.Windows.Forms.TrackBar();
            this.lblInfo = new System.Windows.Forms.Label();
            this.picLienzo = new System.Windows.Forms.PictureBox();
            this.tmrAnimacion = new System.Windows.Forms.Timer(this.components);
            this.pnlControles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolumen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkMargen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLienzo)).BeginInit();
            this.SuspendLayout();
            //
            // pnlControles
            //
            this.pnlControles.Controls.Add(this.btnAbrir);
            this.pnlControles.Controls.Add(this.btnReproducir);
            this.pnlControles.Controls.Add(this.btnPausar);
            this.pnlControles.Controls.Add(this.btnDetener);
            this.pnlControles.Controls.Add(this.lblVolumenTitulo);
            this.pnlControles.Controls.Add(this.trkVolumen);
            this.pnlControles.Controls.Add(this.lblVolumen);
            this.pnlControles.Controls.Add(this.lblArchivo);
            this.pnlControles.Controls.Add(this.lblEfecto);
            this.pnlControles.Controls.Add(this.cmbEfecto);
            this.pnlControles.Controls.Add(this.lblPaleta);
            this.pnlControles.Controls.Add(this.cmbPaleta);
            this.pnlControles.Controls.Add(this.chkRecorte);
            this.pnlControles.Controls.Add(this.lblMargen);
            this.pnlControles.Controls.Add(this.trkMargen);
            this.pnlControles.Controls.Add(this.lblInfo);
            this.pnlControles.Location = new System.Drawing.Point(0, 0);
            this.pnlControles.Name = "pnlControles";
            this.pnlControles.Size = new System.Drawing.Size(1000, 88);
            this.pnlControles.TabIndex = 0;
            //
            // btnAbrir
            //
            this.btnAbrir.Location = new System.Drawing.Point(10, 10);
            this.btnAbrir.Name = "btnAbrir";
            this.btnAbrir.Size = new System.Drawing.Size(110, 28);
            this.btnAbrir.TabIndex = 0;
            this.btnAbrir.Text = "Abrir archivo";
            this.btnAbrir.UseVisualStyleBackColor = true;
            this.btnAbrir.Click += new System.EventHandler(this.btnAbrir_Click);
            //
            // btnReproducir
            //
            this.btnReproducir.Location = new System.Drawing.Point(126, 10);
            this.btnReproducir.Name = "btnReproducir";
            this.btnReproducir.Size = new System.Drawing.Size(95, 28);
            this.btnReproducir.TabIndex = 1;
            this.btnReproducir.Text = "Reproducir";
            this.btnReproducir.UseVisualStyleBackColor = true;
            this.btnReproducir.Click += new System.EventHandler(this.btnReproducir_Click);
            //
            // btnPausar
            //
            this.btnPausar.Location = new System.Drawing.Point(227, 10);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new System.Drawing.Size(85, 28);
            this.btnPausar.TabIndex = 2;
            this.btnPausar.Text = "Pausar";
            this.btnPausar.UseVisualStyleBackColor = true;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);
            //
            // btnDetener
            //
            this.btnDetener.Location = new System.Drawing.Point(318, 10);
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.Size = new System.Drawing.Size(85, 28);
            this.btnDetener.TabIndex = 3;
            this.btnDetener.Text = "Detener";
            this.btnDetener.UseVisualStyleBackColor = true;
            this.btnDetener.Click += new System.EventHandler(this.btnDetener_Click);
            //
            // lblVolumenTitulo
            //
            this.lblVolumenTitulo.AutoSize = true;
            this.lblVolumenTitulo.Location = new System.Drawing.Point(420, 17);
            this.lblVolumenTitulo.Name = "lblVolumenTitulo";
            this.lblVolumenTitulo.Size = new System.Drawing.Size(51, 13);
            this.lblVolumenTitulo.TabIndex = 4;
            this.lblVolumenTitulo.Text = "Volumen:";
            //
            // trkVolumen
            //
            this.trkVolumen.AutoSize = false;
            this.trkVolumen.Location = new System.Drawing.Point(475, 12);
            this.trkVolumen.Maximum = 100;
            this.trkVolumen.Name = "trkVolumen";
            this.trkVolumen.Size = new System.Drawing.Size(150, 26);
            this.trkVolumen.TabIndex = 5;
            this.trkVolumen.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkVolumen.Value = 80;
            this.trkVolumen.Scroll += new System.EventHandler(this.trkVolumen_Scroll);
            //
            // lblVolumen
            //
            this.lblVolumen.AutoSize = true;
            this.lblVolumen.Location = new System.Drawing.Point(630, 17);
            this.lblVolumen.Name = "lblVolumen";
            this.lblVolumen.Size = new System.Drawing.Size(30, 13);
            this.lblVolumen.TabIndex = 6;
            this.lblVolumen.Text = "80 %";
            //
            // lblArchivo
            //
            this.lblArchivo.AutoSize = true;
            this.lblArchivo.Location = new System.Drawing.Point(690, 17);
            this.lblArchivo.Name = "lblArchivo";
            this.lblArchivo.Size = new System.Drawing.Size(125, 13);
            this.lblArchivo.TabIndex = 7;
            this.lblArchivo.Text = "Ningún archivo cargado";
            //
            // lblEfecto
            //
            this.lblEfecto.AutoSize = true;
            this.lblEfecto.Location = new System.Drawing.Point(10, 56);
            this.lblEfecto.Name = "lblEfecto";
            this.lblEfecto.Size = new System.Drawing.Size(41, 13);
            this.lblEfecto.TabIndex = 8;
            this.lblEfecto.Text = "Efecto:";
            //
            // cmbEfecto
            //
            this.cmbEfecto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEfecto.FormattingEnabled = true;
            this.cmbEfecto.Location = new System.Drawing.Point(57, 52);
            this.cmbEfecto.Name = "cmbEfecto";
            this.cmbEfecto.Size = new System.Drawing.Size(190, 21);
            this.cmbEfecto.TabIndex = 9;
            //
            // lblPaleta
            //
            this.lblPaleta.AutoSize = true;
            this.lblPaleta.Location = new System.Drawing.Point(262, 56);
            this.lblPaleta.Name = "lblPaleta";
            this.lblPaleta.Size = new System.Drawing.Size(45, 13);
            this.lblPaleta.TabIndex = 10;
            this.lblPaleta.Text = "Colores:";
            //
            // cmbPaleta
            //
            this.cmbPaleta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaleta.FormattingEnabled = true;
            this.cmbPaleta.Location = new System.Drawing.Point(313, 52);
            this.cmbPaleta.Name = "cmbPaleta";
            this.cmbPaleta.Size = new System.Drawing.Size(120, 21);
            this.cmbPaleta.TabIndex = 11;
            this.cmbPaleta.SelectedIndexChanged += new System.EventHandler(this.cmbPaleta_SelectedIndexChanged);
            //
            // chkRecorte
            //
            this.chkRecorte.AutoSize = true;
            this.chkRecorte.Location = new System.Drawing.Point(450, 54);
            this.chkRecorte.Name = "chkRecorte";
            this.chkRecorte.Size = new System.Drawing.Size(105, 17);
            this.chkRecorte.TabIndex = 12;
            this.chkRecorte.Text = "Activar recorte";
            this.chkRecorte.UseVisualStyleBackColor = true;
            this.chkRecorte.CheckedChanged += new System.EventHandler(this.chkRecorte_CheckedChanged);
            //
            // lblMargen
            //
            this.lblMargen.AutoSize = true;
            this.lblMargen.Location = new System.Drawing.Point(565, 56);
            this.lblMargen.Name = "lblMargen";
            this.lblMargen.Size = new System.Drawing.Size(61, 13);
            this.lblMargen.TabIndex = 13;
            this.lblMargen.Text = "Margen: 80";
            //
            // trkMargen
            //
            this.trkMargen.AutoSize = false;
            this.trkMargen.Location = new System.Drawing.Point(630, 50);
            this.trkMargen.Maximum = 200;
            this.trkMargen.Minimum = 20;
            this.trkMargen.Name = "trkMargen";
            this.trkMargen.Size = new System.Drawing.Size(120, 26);
            this.trkMargen.TabIndex = 14;
            this.trkMargen.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkMargen.Value = 80;
            this.trkMargen.Scroll += new System.EventHandler(this.trkMargen_Scroll);
            //
            // lblInfo
            //
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(760, 56);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(67, 13);
            this.lblInfo.TabIndex = 15;
            this.lblInfo.Text = "00:00 / 00:00";
            //
            // picLienzo
            //
            this.picLienzo.BackColor = System.Drawing.Color.Black;
            this.picLienzo.Location = new System.Drawing.Point(10, 90);
            this.picLienzo.Name = "picLienzo";
            this.picLienzo.Size = new System.Drawing.Size(980, 540);
            this.picLienzo.TabIndex = 1;
            this.picLienzo.TabStop = false;
            //
            // tmrAnimacion
            //
            this.tmrAnimacion.Interval = 33;
            this.tmrAnimacion.Tick += new System.EventHandler(this.tmrAnimacion_Tick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.picLienzo);
            this.Controls.Add(this.pnlControles);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grupo 2 - Reproductor Musical";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlControles.ResumeLayout(false);
            this.pnlControles.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolumen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkMargen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLienzo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlControles;
        private System.Windows.Forms.Button btnAbrir;
        private System.Windows.Forms.Button btnReproducir;
        private System.Windows.Forms.Button btnPausar;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.Label lblVolumenTitulo;
        private System.Windows.Forms.TrackBar trkVolumen;
        private System.Windows.Forms.Label lblVolumen;
        private System.Windows.Forms.Label lblArchivo;
        private System.Windows.Forms.Label lblEfecto;
        private System.Windows.Forms.ComboBox cmbEfecto;
        private System.Windows.Forms.Label lblPaleta;
        private System.Windows.Forms.ComboBox cmbPaleta;
        private System.Windows.Forms.CheckBox chkRecorte;
        private System.Windows.Forms.Label lblMargen;
        private System.Windows.Forms.TrackBar trkMargen;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.PictureBox picLienzo;
        private System.Windows.Forms.Timer tmrAnimacion;
    }
}
