using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RAPTORSPLACE
{
    public partial class Ganancias : Form
    {
        public Ganancias()
        {
            InitializeComponent();
        }
        BE.clsGanancias ganacias;
        BLL.logicaGanancias gganacias = new BLL.logicaGanancias();
        private void alum_modificar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            ganacias=new BE.clsGanancias();
            ganacias.IdDia = int.Parse(cbxIDDIA.Text);
            ganacias.Ganancias = int.Parse(txbGANANCIAS.Text);
            fa = gganacias.Editar(ganacias);
            if (fa != 0)
            {
                MessageBox.Show("Se realizó con exito, " + fa + " campos afectados.");
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            ganacias = new BE.clsGanancias();
            ganacias.IdDia = int.Parse(cbxIDDIA.Text);
            ganacias.Ganancias = int.Parse(txbGANANCIAS.Text);
            fa = gganacias.Agregar(ganacias);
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
            dataGridView1.DataSource = null;
            dataGridView1.DataSource=gganacias.Listar();
        }

        private void alum_eliminar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            ganacias = new BE.clsGanancias();
            ganacias.IdDia = int.Parse(cbxIDDIA.Text);
            fa = gganacias.Agregar(ganacias);
            if (fa != 0)
            {
                MessageBox.Show("Se realizó con exito, " + fa + " campos afectados.");
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
    }
}
