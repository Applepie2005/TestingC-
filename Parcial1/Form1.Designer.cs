namespace Parcial1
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
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.rtbGaming = new System.Windows.Forms.RadioButton();
            this.rbtVlogs = new System.Windows.Forms.RadioButton();
            this.rbtEducativo = new System.Windows.Forms.RadioButton();
            this.cbxEdicion = new System.Windows.Forms.CheckBox();
            this.cbxSEO = new System.Windows.Forms.CheckBox();
            this.cbxDiseño = new System.Windows.Forms.CheckBox();
            this.btServicios = new System.Windows.Forms.Button();
            this.listVideos = new System.Windows.Forms.ListBox();
            this.btnVideos = new System.Windows.Forms.Button();
            this.pbxImagenes = new System.Windows.Forms.PictureBox();
            this.cmbImagenes = new System.Windows.Forms.ComboBox();
            this.btPreview = new System.Windows.Forms.Button();
            this.txtNombreCanal = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSuscriptores = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btRegistro = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbxImagenes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(223, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(421, 75);
            this.label1.TabIndex = 0;
            this.label1.Text = "Youtube Manager";
            // 
            // rtbGaming
            // 
            this.rtbGaming.AutoSize = true;
            this.rtbGaming.Font = new System.Drawing.Font("Rockwell", 12F);
            this.rtbGaming.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.rtbGaming.Location = new System.Drawing.Point(427, 177);
            this.rtbGaming.Name = "rtbGaming";
            this.rtbGaming.Size = new System.Drawing.Size(105, 26);
            this.rtbGaming.TabIndex = 6;
            this.rtbGaming.TabStop = true;
            this.rtbGaming.Text = "Gaming";
            this.rtbGaming.UseVisualStyleBackColor = true;
            this.rtbGaming.CheckedChanged += new System.EventHandler(this.rtbGaming_CheckedChanged);
            // 
            // rbtVlogs
            // 
            this.rbtVlogs.AutoSize = true;
            this.rbtVlogs.Font = new System.Drawing.Font("Rockwell", 12F);
            this.rbtVlogs.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.rbtVlogs.Location = new System.Drawing.Point(427, 206);
            this.rbtVlogs.Name = "rbtVlogs";
            this.rbtVlogs.Size = new System.Drawing.Size(84, 26);
            this.rbtVlogs.TabIndex = 7;
            this.rbtVlogs.TabStop = true;
            this.rbtVlogs.Text = "Vlogs";
            this.rbtVlogs.UseVisualStyleBackColor = true;
            this.rbtVlogs.CheckedChanged += new System.EventHandler(this.rbtVlogs_CheckedChanged);
            // 
            // rbtEducativo
            // 
            this.rbtEducativo.AutoSize = true;
            this.rbtEducativo.Font = new System.Drawing.Font("Rockwell", 12F);
            this.rbtEducativo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.rbtEducativo.Location = new System.Drawing.Point(427, 238);
            this.rbtEducativo.Name = "rbtEducativo";
            this.rbtEducativo.Size = new System.Drawing.Size(123, 26);
            this.rbtEducativo.TabIndex = 8;
            this.rbtEducativo.TabStop = true;
            this.rbtEducativo.Text = "Educativo";
            this.rbtEducativo.UseVisualStyleBackColor = true;
            this.rbtEducativo.CheckedChanged += new System.EventHandler(this.rbtEducativo_CheckedChanged);
            // 
            // cbxEdicion
            // 
            this.cbxEdicion.AutoSize = true;
            this.cbxEdicion.Font = new System.Drawing.Font("Rockwell", 12F);
            this.cbxEdicion.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.cbxEdicion.Location = new System.Drawing.Point(621, 235);
            this.cbxEdicion.Name = "cbxEdicion";
            this.cbxEdicion.Size = new System.Drawing.Size(197, 26);
            this.cbxEdicion.TabIndex = 9;
            this.cbxEdicion.Text = "Edición de videos";
            this.cbxEdicion.UseVisualStyleBackColor = true;
            // 
            // cbxSEO
            // 
            this.cbxSEO.AutoSize = true;
            this.cbxSEO.Font = new System.Drawing.Font("Rockwell", 12F);
            this.cbxSEO.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.cbxSEO.Location = new System.Drawing.Point(621, 207);
            this.cbxSEO.Name = "cbxSEO";
            this.cbxSEO.Size = new System.Drawing.Size(228, 26);
            this.cbxSEO.TabIndex = 10;
            this.cbxSEO.Text = "Optimización de SEO";
            this.cbxSEO.UseVisualStyleBackColor = true;
            // 
            // cbxDiseño
            // 
            this.cbxDiseño.AutoSize = true;
            this.cbxDiseño.Font = new System.Drawing.Font("Rockwell", 12F);
            this.cbxDiseño.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.cbxDiseño.Location = new System.Drawing.Point(621, 175);
            this.cbxDiseño.Name = "cbxDiseño";
            this.cbxDiseño.Size = new System.Drawing.Size(225, 26);
            this.cbxDiseño.TabIndex = 11;
            this.cbxDiseño.Text = "Diseño de miniaturas";
            this.cbxDiseño.UseVisualStyleBackColor = true;
            // 
            // btServicios
            // 
            this.btServicios.BackColor = System.Drawing.Color.RosyBrown;
            this.btServicios.Font = new System.Drawing.Font("Rockwell", 10.2F);
            this.btServicios.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btServicios.Location = new System.Drawing.Point(621, 267);
            this.btServicios.Name = "btServicios";
            this.btServicios.Size = new System.Drawing.Size(106, 31);
            this.btServicios.TabIndex = 20;
            this.btServicios.Text = "Calcular";
            this.btServicios.UseVisualStyleBackColor = false;
            this.btServicios.Click += new System.EventHandler(this.button1_Click);
            // 
            // listVideos
            // 
            this.listVideos.BackColor = System.Drawing.Color.RosyBrown;
            this.listVideos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listVideos.Font = new System.Drawing.Font("Rockwell", 10.2F);
            this.listVideos.FormattingEnabled = true;
            this.listVideos.ItemHeight = 20;
            this.listVideos.Location = new System.Drawing.Point(36, 339);
            this.listVideos.Name = "listVideos";
            this.listVideos.Size = new System.Drawing.Size(351, 100);
            this.listVideos.TabIndex = 14;
            this.listVideos.SelectedIndexChanged += new System.EventHandler(this.listVideos_SelectedIndexChanged);
            // 
            // btnVideos
            // 
            this.btnVideos.BackColor = System.Drawing.Color.RosyBrown;
            this.btnVideos.Font = new System.Drawing.Font("Rockwell", 10.2F);
            this.btnVideos.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnVideos.Location = new System.Drawing.Point(37, 445);
            this.btnVideos.Name = "btnVideos";
            this.btnVideos.Size = new System.Drawing.Size(121, 33);
            this.btnVideos.TabIndex = 15;
            this.btnVideos.Text = "Seleccionar";
            this.btnVideos.UseVisualStyleBackColor = false;
            this.btnVideos.Click += new System.EventHandler(this.btnVideos_Click);
            // 
            // pbxImagenes
            // 
            this.pbxImagenes.BackColor = System.Drawing.Color.RosyBrown;
            this.pbxImagenes.Location = new System.Drawing.Point(407, 339);
            this.pbxImagenes.Name = "pbxImagenes";
            this.pbxImagenes.Size = new System.Drawing.Size(422, 196);
            this.pbxImagenes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxImagenes.TabIndex = 16;
            this.pbxImagenes.TabStop = false;
            // 
            // cmbImagenes
            // 
            this.cmbImagenes.BackColor = System.Drawing.Color.RosyBrown;
            this.cmbImagenes.Font = new System.Drawing.Font("Rockwell", 12F);
            this.cmbImagenes.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.cmbImagenes.FormattingEnabled = true;
            this.cmbImagenes.Items.AddRange(new object[] {
            "Logo del canal",
            "Foto del youtuber",
            "Miniatura del video"});
            this.cmbImagenes.Location = new System.Drawing.Point(407, 303);
            this.cmbImagenes.Name = "cmbImagenes";
            this.cmbImagenes.Size = new System.Drawing.Size(208, 30);
            this.cmbImagenes.TabIndex = 17;
            this.cmbImagenes.Text = "Perfil";
            this.cmbImagenes.SelectedIndexChanged += new System.EventHandler(this.cmbImagenes_SelectedIndexChanged);
            // 
            // btPreview
            // 
            this.btPreview.BackColor = System.Drawing.Color.RosyBrown;
            this.btPreview.Font = new System.Drawing.Font("Rockwell", 12F);
            this.btPreview.Location = new System.Drawing.Point(733, 559);
            this.btPreview.Margin = new System.Windows.Forms.Padding(0);
            this.btPreview.Name = "btPreview";
            this.btPreview.Size = new System.Drawing.Size(125, 42);
            this.btPreview.TabIndex = 20;
            this.btPreview.Text = "Preview";
            this.btPreview.UseVisualStyleBackColor = false;
            this.btPreview.Click += new System.EventHandler(this.btPreview_Click);
            // 
            // txtNombreCanal
            // 
            this.txtNombreCanal.BackColor = System.Drawing.Color.RosyBrown;
            this.txtNombreCanal.Location = new System.Drawing.Point(37, 156);
            this.txtNombreCanal.Name = "txtNombreCanal";
            this.txtNombreCanal.Size = new System.Drawing.Size(168, 22);
            this.txtNombreCanal.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Rockwell", 12F);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(32, 181);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 22);
            this.label3.TabIndex = 4;
            this.label3.Text = "Suscriptores";
            // 
            // txtSuscriptores
            // 
            this.txtSuscriptores.BackColor = System.Drawing.Color.RosyBrown;
            this.txtSuscriptores.Location = new System.Drawing.Point(37, 210);
            this.txtSuscriptores.Name = "txtSuscriptores";
            this.txtSuscriptores.Size = new System.Drawing.Size(100, 22);
            this.txtSuscriptores.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(32, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(173, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "Nombre del canal";
            // 
            // btRegistro
            // 
            this.btRegistro.BackColor = System.Drawing.Color.RosyBrown;
            this.btRegistro.Font = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegistro.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btRegistro.Location = new System.Drawing.Point(236, 177);
            this.btRegistro.Name = "btRegistro";
            this.btRegistro.Size = new System.Drawing.Size(119, 34);
            this.btRegistro.TabIndex = 5;
            this.btRegistro.Text = "Ingresar";
            this.btRegistro.UseVisualStyleBackColor = false;
            this.btRegistro.Click += new System.EventHandler(this.btRegistro_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Rockwell", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(422, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 28);
            this.label4.TabIndex = 21;
            this.label4.Text = "Categoría";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Rockwell", 13.8F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(616, 127);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 28);
            this.label5.TabIndex = 22;
            this.label5.Text = "Servicios";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(33, 311);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(147, 22);
            this.label6.TabIndex = 23;
            this.label6.Text = "Lista de videos";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.ErrorImage = null;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(660, -15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(124, 131);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(867, 610);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbImagenes);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.listVideos);
            this.Controls.Add(this.cbxEdicion);
            this.Controls.Add(this.pbxImagenes);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnVideos);
            this.Controls.Add(this.btRegistro);
            this.Controls.Add(this.rbtEducativo);
            this.Controls.Add(this.txtNombreCanal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rbtVlogs);
            this.Controls.Add(this.txtSuscriptores);
            this.Controls.Add(this.rtbGaming);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btServicios);
            this.Controls.Add(this.btPreview);
            this.Controls.Add(this.cbxDiseño);
            this.Controls.Add(this.cbxSEO);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "Form1";
            this.Text = "Form1";
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbxImagenes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rtbGaming;
        private System.Windows.Forms.RadioButton rbtVlogs;
        private System.Windows.Forms.RadioButton rbtEducativo;
        private System.Windows.Forms.CheckBox cbxEdicion;
        private System.Windows.Forms.CheckBox cbxSEO;
        private System.Windows.Forms.CheckBox cbxDiseño;
        private System.Windows.Forms.ListBox listVideos;
        private System.Windows.Forms.Button btnVideos;
        private System.Windows.Forms.PictureBox pbxImagenes;
        private System.Windows.Forms.ComboBox cmbImagenes;
        private System.Windows.Forms.Button btServicios;
        private System.Windows.Forms.Button btPreview;
        private System.Windows.Forms.TextBox txtNombreCanal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSuscriptores;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btRegistro;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

