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
    public partial class Ventas : Form
    {
        public Ventas()
        {
            InitializeComponent();
        }
        BE.clsVentas ventas;
        BLL.logicaVentas gventas = new BLL.logicaVentas();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            ventas= new BE.clsVentas();
            ventas.IdVenta = int.Parse(cbxIdVenta.Text);
            ventas.DniComprador = int.Parse(txbDniComprador.Text);
            ventas.DniVendedor = int.Parse(txbDNIVENDEDOR.Text);
            ventas.IdStock = int.Parse(cbxIDSTOCK.Text);
            ventas.Cantidad = int.Parse(txbCANTIDAD.Text);
            ventas.IdMoneda = int.Parse(cbxIDMONEDA.Text);
            fa=gventas.Agregar(ventas);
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
            ventas = new BE.clsVentas();
            ventas.IdVenta = int.Parse(cbxIdVenta.Text);
            ventas.DniComprador = int.Parse(txbDniComprador.Text);
            ventas.DniVendedor = int.Parse(txbDNIVENDEDOR.Text);
            ventas.IdStock = int.Parse(cbxIDSTOCK.Text);
            ventas.Cantidad = int.Parse(txbCANTIDAD.Text);
            ventas.IdMoneda = int.Parse(cbxIDMONEDA.Text);
            fa = gventas.Editar(ventas);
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
            ventas = new BE.clsVentas();
            ventas.IdVenta = int.Parse(cbxIdVenta.Text);
            fa = gventas.Eliminar(ventas);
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
            dataGridView1.DataSource = gventas.Listar();
        }
    }
}
