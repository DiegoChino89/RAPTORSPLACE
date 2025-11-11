using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace RAPTORSPLACE
{
    public partial class Personas : Form
    {
        public Personas()
        {
            InitializeComponent();
        }
        BE.clsPersonas personas;
        BLL.logicaPersonas gpersonas = new BLL.logicaPersonas();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            personas = new BE.clsPersonas();
            personas.Dni = int.Parse(cbxDNI.Text);
            personas.Nombre=txbnombre.Text;
            personas.Apellido=txbapellido.Text;
            fa = gpersonas.Agregar(personas);
            if (fa != 0)
            {
                MessageBox.Show("Se realizó con exito, " + fa + " campos afectados.");
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void alum_tabla_Click(object sender, EventArgs e)
        {
            if (cbxDNI.Text != null && cbxDNI.Text != "")
            {
                //dataGridView1.DataSource = gpersonas.Listar();//preceptor.ListaPreceptorPorId(generica.obtenerIDdeComboBoxCombinado(cbxIdpreceptor.Text));
            }
            else
            {
                dataGridView1.DataSource = gpersonas.Listar();
                //dataGridView1.DataSource =; //preceptor.ListaPreceptorSinId();
            }
        }

        private void alum_limpiar_Click(object sender, EventArgs e)
        {
            foreach (Control controles in groupBox1
                .Controls)
            {
                if (controles is System.Windows.Forms.TextBox)
                {
                    System.Windows.Forms.TextBox texbox = (System.Windows.Forms.TextBox)controles;
                    texbox.Text = string.Empty;
                }
                else if (controles is System.Windows.Forms.ComboBox)
                {
                    System.Windows.Forms.ComboBox cbx = (System.Windows.Forms.ComboBox)controles;
                    cbx.Text = string.Empty;
                }
            }
            dataGridView1.DataSource = null;
        }
    }
}
