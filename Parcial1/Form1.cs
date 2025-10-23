using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Parcial1
{
    public partial class Form1 : Form
    {
        public int validacion;
        public Form1()
        {
            InitializeComponent();
            validacion = 0;
            
        }

        private void rtbGaming_CheckedChanged(object sender, EventArgs e)
        {
            pbxImagenes.Image = null;
            listVideos.Items.Clear();
            this.BackColor = Color.FromArgb(128, 64, 64);
            if (rtbGaming.Checked)
            {
                listVideos.Items.Add("Top 10 juegos mas basados");
                listVideos.Items.Add("Juegos friv");
                listVideos.Items.Add("Compra Stardew Valley");
                
            }
        }

        private void rbtVlogs_CheckedChanged(object sender, EventArgs e)
        {
            pbxImagenes.Image = null;
            listVideos.Items.Clear();
            this.BackColor = Color.LightBlue;
            if (rbtVlogs.Checked)
            {
                listVideos.Items.Add("GRWM para ir a la UTP");
                listVideos.Items.Add("El iceberg de las conspiraciones");
                listVideos.Items.Add("El vendedor de craneos");
                
            }
        }

        private void rbtEducativo_CheckedChanged(object sender, EventArgs e)
        {
            pbxImagenes.Image = null;
            listVideos.Items.Clear();
            this.BackColor = Color.Brown;
            if (rbtEducativo.Checked)
            {
                listVideos.Items.Add("Introduccion a C#");
                listVideos.Items.Add("Como hacer mariana con JavaScript");
                listVideos.Items.Add("Top 10 carreras mejor pagadas");
                
            }
            
        }
        //Crear metodo que envie una variable para confrmar que el usuario ingreso el registro de canal
        private void btRegistro_Click(object sender, EventArgs e)
        {
            //Validacion de campos 
            try
                {
                if (string.IsNullOrEmpty(txtNombreCanal.Text) || string.IsNullOrEmpty(txtSuscriptores.Text))
                {

                    MessageBox.Show("No puede dejar campos vacios");
                }
                else {
                    if (!Regex.IsMatch(txtNombreCanal.Text, @"^[a-zA-Z]+$") || !Regex.IsMatch(txtSuscriptores.Text, @"^\d+$") || int.Parse(txtSuscriptores.Text)<0)
                    {

                        MessageBox.Show("Ingrese correctamente los datos.");
                    }
                    else
                    {
                        validacion += 1;
                        MessageBox.Show("Su informacion a ingresado de forma correcta.");
                    }
                }
                
            }
            catch (Exception){
                MessageBox.Show("Se a producido un error en el ingreso de datos.");
            }
        }
        
            //Servicios adicionales
        private void button1_Click(object sender, EventArgs e)
        {
            float costoTotal = 0;
            float costoEdicion = 150.00f;
            float costoSEO = 75.00f;
            float costoDiseno = 90.00f;

            if (cbxDiseño.Checked)
            {
                costoTotal += costoDiseno;
            }
            if (cbxEdicion.Checked)
            {
                costoTotal += costoEdicion;
            }
            if (cbxSEO.Checked)
            {
                costoTotal += costoSEO;
            }
            if (costoTotal > 0) {
                MessageBox.Show("El costo total de servicios es " + costoTotal + "$");
                validacion +=1;
            }
            else
            {
                MessageBox.Show("Debe seleccionar un servicio");
            }
            
        }
        
        private void btnVideos_Click(object sender, EventArgs e)
        {

            // Verificar si hay un item seleccionado
            if (listVideos.SelectedItem != null)
            {   
                //Se convierte el item a string
                string videoSelected = listVideos.SelectedItem.ToString();
                // Enviar Message del nombre del video seleccionado
                MessageBox.Show(videoSelected);
                validacion += 1;
            }
            else
            {
                MessageBox.Show("Por favor selecciona un video.");
            }
        }

        private void cmbImagenes_SelectedIndexChanged(object sender, EventArgs e)
        {
                if (rbtVlogs.Checked){

                    if (cmbImagenes.SelectedIndex == 0)
                    {
                        using (MemoryStream ms = new MemoryStream(Properties.Imagenes.logo_dross))
                        {
                            pbxImagenes.Image = Image.FromStream(ms);
                        }
                    }
                    if (cmbImagenes.SelectedIndex == 1)
                    {
                        using (MemoryStream ms = new MemoryStream(Properties.Imagenes.Dross))
                        {
                            pbxImagenes.Image = Image.FromStream(ms);
                        }
                    }
                    if (cmbImagenes.SelectedIndex == 2)
                    {
                        using (MemoryStream ms = new MemoryStream(Properties.Imagenes.iceberg_dross))
                        {
                            pbxImagenes.Image = Image.FromStream(ms);
                        }
                    }
                }
            if (rbtEducativo.Checked)
            {

                if (cmbImagenes.SelectedIndex == 0)
                {
                    using (MemoryStream ms = new MemoryStream(Properties.Imagenes.holaMundo_logo))
                    {
                        pbxImagenes.Image = Image.FromStream(ms);
                    }
                }
                if (cmbImagenes.SelectedIndex == 1)
                {
                    using (MemoryStream ms = new MemoryStream(Properties.Imagenes.chanchitoFeliz))
                    {
                        pbxImagenes.Image = Image.FromStream(ms);
                    }
                }
                if (cmbImagenes.SelectedIndex == 2)
                {
                    using (MemoryStream ms = new MemoryStream(Properties.Imagenes.JSyMaicena))
                    {
                        pbxImagenes.Image = Image.FromStream(ms);
                    }
                }
            }
            if(rtbGaming.Checked)
            {

                if (cmbImagenes.SelectedIndex == 0)
                {
                    using (MemoryStream ms = new MemoryStream(Properties.Imagenes.logo_juego))
                    {
                        pbxImagenes.Image = Image.FromStream(ms);
                    }
                }
                if (cmbImagenes.SelectedIndex == 1)
                {
                    using (MemoryStream ms = new MemoryStream(Properties.Imagenes.Willyrex))
                    {
                        pbxImagenes.Image = Image.FromStream(ms);
                    }
                }
                if (cmbImagenes.SelectedIndex == 2)
                {
                    using (MemoryStream ms = new MemoryStream(Properties.Imagenes.reviewSV))
                    {
                        pbxImagenes.Image = Image.FromStream(ms);
                    }
                }
            }
            if (pbxImagenes != null)
            {
                validacion += 1;
            }
           }

        private void btPreview_Click(object sender, EventArgs e)
        {
            //if (txtNombreCanal.Text != null || txtSuscriptores.Text != null || RbtSelected() != null || CbxSelected() != null || listVideos.SelectedItem !=null) { }
            try
            {
                if (validacion>=4)
                {

                    string nombreCanal = txtNombreCanal.Text;
                    int cantSuscriptores = int.Parse(txtSuscriptores.Text);
                    string categoria = RbtSelected();
                    string servicio = CbxSelected();
                    string video = listVideos.SelectedItem.ToString();

                    Image imagen = pbxImagenes.Image;
                    Preview preview = new Preview(nombreCanal, cantSuscriptores, categoria, servicio, video, imagen);
                    preview.Show();
                    this.Hide();
                }

                else
                {
                    MessageBox.Show("La informacion es incompleta.");
                }
            }
            catch (Exception ex) { }
            
        }

        private string RbtSelected()
        {
            string radiobutton = null;
            if (rbtEducativo.Checked) {
                radiobutton = "Educativo";
            }
            if (rbtVlogs.Checked) {
                radiobutton = "Vlogs";
                
            }
            if (rtbGaming.Checked) {
                radiobutton = "Gaming";
            }
            if (radiobutton != null) {
                validacion += 1;
            }
            return radiobutton;

        }
        private string CbxSelected()
        {
            string checkbox = null;
            if (cbxDiseño.Checked)
            {
                checkbox += cbxDiseño.Text+"\n";
            }
            if (cbxEdicion.Checked)
            {
                checkbox += cbxEdicion.Text + "\n";

            }
            if (cbxSEO.Checked)
            {
                checkbox += cbxSEO.Text + "\n";
            }
            

            return checkbox;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void listVideos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    }
