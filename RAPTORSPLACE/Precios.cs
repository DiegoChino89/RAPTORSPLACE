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
    public partial class Precios : Form
    {
        public Precios()
        {
            InitializeComponent();
        }
        BE.clsPrecios precio;
        BLL.logicaPrecios gprecio = new BLL.logicaPrecios();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            precio= new BE.clsPrecios();
            precio.IdPrecio = int.Parse(cbxIDPRECIO.Text);
            precio.FechaPrecio = DateTime.Parse(txbFECHAPRECIO.Text);
            precio.IdProducto = int.Parse(cbxIDPRODUCTO.Text);
            precio.IdMoneda = int.Parse(cbxIDMONEDA.Text);
            precio.Precio = int.Parse(txbPRECIO.Text);
            fa=gprecio.Agregar(precio);
            if (fa != 0)
            {
                MessageBox.Show("Se realizó con exito, " + fa + " campos afectados.");
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void alum_modificar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            precio = new BE.clsPrecios();
            precio.IdPrecio = int.Parse(cbxIDPRECIO.Text);
            precio.FechaPrecio = DateTime.Parse(txbFECHAPRECIO.Text);
            precio.IdProducto = int.Parse(cbxIDPRODUCTO.Text);
            precio.IdMoneda = int.Parse(cbxIDMONEDA.Text);
            precio.Precio = int.Parse(txbPRECIO.Text);
            fa = gprecio.Editar(precio);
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
            precio = new BE.clsPrecios();
            precio.IdPrecio = int.Parse(cbxIDPRECIO.Text);
            fa = gprecio.Eliminar(precio);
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
            dataGridView1.DataSource = gprecio.Listar();
        }
    }
}
