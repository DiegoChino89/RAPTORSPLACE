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
    public partial class Vendedor : Form
    {
        public Vendedor()
        {
            InitializeComponent();
        }
        BE.clsVendedor vendedor;
        BLL.logicaVendedor gvendedor=new BLL.logicaVendedor();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            vendedor=new BE.clsVendedor();
            vendedor.IdVendedor = int.Parse(cbxIdVendedor.Text);
            vendedor.Dni = int.Parse(cbxDNI.Text);
            vendedor.Ganancias = int.Parse(txbGanancias.Text);
            vendedor.PorcentajeVentas = int.Parse(txbPorcentajeVentas.Text);
            fa = gvendedor.Agregar(vendedor);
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
            dataGridView1.DataSource=gvendedor.Listar();
        }

        private void alum_modificar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            vendedor = new BE.clsVendedor();
            vendedor.IdVendedor = int.Parse(cbxIdVendedor.Text);
            vendedor.Dni = int.Parse(cbxDNI.Text);
            vendedor.Ganancias = int.Parse(txbGanancias.Text);
            vendedor.PorcentajeVentas = int.Parse(txbPorcentajeVentas.Text);
            fa = gvendedor.Editar(vendedor);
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
            vendedor = new BE.clsVendedor();
            vendedor.IdVendedor = int.Parse(cbxIdVendedor.Text);
            fa = gvendedor.Eliminar(vendedor);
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
