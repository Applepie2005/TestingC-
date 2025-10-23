using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parcial1
{
    public partial class Preview : Form
    {
        public Preview(String canal, int cantidad, string categorias, string servicios, string videoSelec, Image image)
        {
            InitializeComponent();
            this.txtnombreCanal.Text = canal;
            this.txtCantSus.Text = cantidad.ToString();
            pbxImageSelected.Image = image;
            this.txtCategoria.Text = categorias;
            this.txtServicio.Text = servicios;
            this.txtVideo.Text = videoSelec;

        }

        private void pbxImageSelected_Click(object sender, EventArgs e)
        {

        }

        private void txtnombreCanal_Click(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
