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
    public partial class Stock : Form
    {
        public Stock()
        {
            InitializeComponent();
        }
        BE.clsStock stock;
        BLL.logicaStock gstock = new BLL.logicaStock();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            stock = new BE.clsStock();
            stock.IdStock = int.Parse(cbxIDSTOCK.Text);
            stock.IdProducto = int.Parse(cbxIdProducto.Text);
            stock.CantidadIngreso = int.Parse(txbCantidadIngreso.Text);
            stock.CantidadSalida = int.Parse(txbCantidadSalida.Text);
            stock.Ingreso = DateTime.Parse(txbIngreso.Text);
            stock.Salida = DateTime.Parse(txbSalida.Text);
            stock.IdpRECIO = int.Parse(cbxIdPrecio.Text);
            fa = gstock.Agregar(stock);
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
            dataGridView1.DataSource = gstock.Listar();
        }

        private void alum_modificar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            stock = new BE.clsStock();
            stock.IdStock = int.Parse(cbxIDSTOCK.Text);
            stock.IdProducto = int.Parse(cbxIdProducto.Text);
            stock.CantidadIngreso = int.Parse(txbCantidadIngreso.Text);
            stock.CantidadSalida = int.Parse(txbCantidadSalida.Text);
            stock.Ingreso = DateTime.Parse(txbIngreso.Text);
            stock.Salida = DateTime.Parse(txbSalida.Text);
            stock.IdpRECIO = int.Parse(cbxIdPrecio.Text);
            fa = gstock.Editar(stock);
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
            stock = new BE.clsStock();
            stock.IdStock = int.Parse(cbxIDSTOCK.Text);
            fa = gstock.Eliminar(stock);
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
