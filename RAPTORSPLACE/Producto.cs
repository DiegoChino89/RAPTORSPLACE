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
    public partial class Producto : Form
    {
        public Producto()
        {
            InitializeComponent();
        }
        BE.clsProducto producto;
        BLL.logicaProducto gproducto = new BLL.logicaProducto();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            producto= new BE.clsProducto();
            producto.IdProducto = int.Parse(cbxIDPRODUCTO.Text);
            producto.NombreProducto=txbNOMBREPRODUCTO.Text;
            producto.Descripcion=txbDESCRIPCION.Text;
            producto.Caracteristicas=txbCARACTERISTICAS.Text;
            producto.IdCategoria = int.Parse(cbxIDCATEGORIA.Text);
            fa = gproducto.Agregar(producto);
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
            dataGridView1.DataSource = gproducto.Listar();
        }

        private void alum_modificar_Click(object sender, EventArgs e)
        {
            int fa = 0;
            producto = new BE.clsProducto();
            producto.IdProducto = int.Parse(cbxIDPRODUCTO.Text);
            producto.NombreProducto = txbNOMBREPRODUCTO.Text;
            producto.Descripcion = txbDESCRIPCION.Text;
            producto.Caracteristicas = txbCARACTERISTICAS.Text;
            producto.IdCategoria = int.Parse(cbxIDCATEGORIA.Text);
            fa = gproducto.Editar(producto);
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
            producto = new BE.clsProducto();
            producto.IdProducto = int.Parse(cbxIDPRODUCTO.Text);
            fa = gproducto.Eliminar(producto);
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
