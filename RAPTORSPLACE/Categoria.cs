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
    public partial class Categoria : Form
    {
        public Categoria()
        {
            InitializeComponent();
        }
        BE.clsCategoria categoria;
        BLL.logicaCategoria gcategoria = new BLL.logicaCategoria();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            categoria = new BE.clsCategoria();
            categoria.IdCategoria = int.Parse(cbxIDCATEGORIA.Text);
            categoria.NombreCategoria=txbNOMBRECATEGORIA.Text;
            fa = gcategoria.Agregar(categoria);
            if(fa!=0)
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
            categoria = new BE.clsCategoria();
            categoria.IdCategoria = int.Parse(cbxIDCATEGORIA.Text);
            categoria.NombreCategoria = txbNOMBRECATEGORIA.Text;
            fa = gcategoria.Editar(categoria);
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
            categoria = new BE.clsCategoria();
            categoria.IdCategoria = int.Parse(cbxIDCATEGORIA.Text);
            fa = gcategoria.Eliminar(categoria);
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
            dataGridView1.DataSource = gcategoria.Listar();
        }

        private void btn_Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
