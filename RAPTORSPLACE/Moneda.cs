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
    public partial class Moneda : Form
    {
        public Moneda()
        {
            InitializeComponent();
        }
        BE.clsMoneda moneda;
        BLL.logicaMoneda gmoneda = new BLL.logicaMoneda();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            moneda= new BE.clsMoneda();
            moneda.IdMoneda = int.Parse(cbxIDMONEDA.Text);
            moneda.Nombre= txbnombres.Text;
            moneda.ValorEnDolares = int.Parse(txbVALORDOLARES.Text);
            moneda.Valor = int.Parse(txbVALOR.Text);
            fa = gmoneda.Agregar(moneda);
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
            dataGridView1.DataSource=gmoneda.Listar();
        }

        private void alum_modificar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            moneda = new BE.clsMoneda();
            moneda.IdMoneda = int.Parse(cbxIDMONEDA.Text);
            moneda.Nombre = txbnombres.Text;
            moneda.ValorEnDolares = int.Parse(txbVALORDOLARES.Text);
            moneda.Valor = int.Parse(txbVALOR.Text);
            fa = gmoneda.Editar(moneda);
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
            moneda = new BE.clsMoneda();
            moneda.IdMoneda = int.Parse(cbxIDMONEDA.Text);
            fa = gmoneda.Eliminar(moneda);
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
