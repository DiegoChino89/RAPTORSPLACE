using BE;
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
    public partial class Dueño : Form
    {
        public Dueño()
        {
            InitializeComponent();
        }
        BE.clsDueño dueño;
        BLL.logicaDueño gdueño = new BLL.logicaDueño();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            dueño = new BE.clsDueño();
            dueño.IdDueno = int.Parse(cbxIDDUEÑO.Text);
            dueño.Dni = int.Parse(cbxDNI.Text);
            dueño.Ganancias = int.Parse(txbGANANCIAS.Text);
            dueño.PorcentajeVentas = int.Parse(txbPORCENTAJEVENTA.Text);
            fa = gdueño.Agregar(dueño);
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
            dataGridView1.DataSource = gdueño.Listar();
        }

        private void alum_modificar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            dueño = new BE.clsDueño();
            dueño.IdDueno = int.Parse(cbxIDDUEÑO.Text);
            dueño.Dni = int.Parse(cbxDNI.Text);
            dueño.Ganancias = int.Parse(txbGANANCIAS.Text);
            dueño.PorcentajeVentas = int.Parse(txbPORCENTAJEVENTA.Text);
            fa = gdueño.Editar(dueño);
            if (fa != 0)
            {
                MessageBox.Show("Se realizó con exito, " + fa + " campos afectados.");
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void alum_eliminar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            dueño = new BE.clsDueño();
            dueño.IdDueno = int.Parse(cbxIDDUEÑO.Text);
            fa = gdueño.Eliminar(dueño);
            if (fa != 0)
            {
                MessageBox.Show("Se realizó con exito, "+fa+" campos afectados.");
            }
            else
            {
                MessageBox.Show("Error");
            }
        }
    }
}
