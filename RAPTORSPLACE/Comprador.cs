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
    public partial class Comprador : Form
    {
        public Comprador()
        {
            InitializeComponent();
        }
        BE.clsComprador comprador;
        BLL.logicaComprador gcomprador =new BLL.logicaComprador();
        private void button1_Click(object sender, EventArgs e)
        {
            int fa = 0;
            comprador = new BE.clsComprador();
            comprador.IdComprador = int.Parse(cbxIDCOMPRADOR.Text);
            comprador.Dni = int.Parse(cbxDNI.Text);
            comprador.FechaAlta=DateTime.Parse(txbFECHAALTA.Text);
            comprador.CantidadCompras = int.Parse(txbCANTIDADCOMPRAS.Text);
            fa = gcomprador.Agregar(comprador);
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
            comprador = new BE.clsComprador();
            comprador.IdComprador = int.Parse(cbxIDCOMPRADOR.Text);
            comprador.Dni = int.Parse(cbxDNI.Text);
            comprador.FechaAlta = DateTime.Parse(txbFECHAALTA.Text);
            comprador.CantidadCompras = int.Parse(txbCANTIDADCOMPRAS.Text);
            fa = gcomprador.Editar(comprador);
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
            comprador = new BE.clsComprador();
            comprador.IdComprador = int.Parse(cbxIDCOMPRADOR.Text);
            fa = gcomprador.Eliminar(comprador);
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
            dataGridView1.DataSource = gcomprador.Listar();
        }
    }
}
