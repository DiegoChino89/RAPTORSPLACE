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
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }
        public void LimpiarPanel()
        {
            // Verificar si el panel tiene controles y eliminarlos
            if (panel1.Controls.Count > 0)
            {
                foreach (Control control in panel1.Controls)
                {
                    control.Dispose();  // Liberar los recursos de cada control
                }
                panel1.Controls.Clear(); // Limpiar la colección de controles
            }
        }
        public void AbrirFormularioEnPanel(Form Inscripcion_Carrera_Guardar)
        {
            // Limpiar el panel contenedor
            if (panel1.Controls.Count > 0)
            {
                panel1.Controls.RemoveAt(0);
                panel1.Controls.Clear();
            }
            // Configurar el formulario hijo
            Inscripcion_Carrera_Guardar.TopLevel = false;
            Inscripcion_Carrera_Guardar.Dock = DockStyle.Fill;
            Inscripcion_Carrera_Guardar.FormBorderStyle = FormBorderStyle.None;
            // Agregar el formulario hijo al panel
            panel1.Controls.Add(Inscripcion_Carrera_Guardar);
            panel1.Tag = Inscripcion_Carrera_Guardar;
            // Mostrar el formulario hijo
            Inscripcion_Carrera_Guardar.Show();
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Categoria cate = new Categoria();
            AbrirFormularioEnPanel(cate);
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            Comprador comprador = new Comprador();
            AbrirFormularioEnPanel(comprador);
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            Dueño dueño = new Dueño();
            AbrirFormularioEnPanel(dueño);
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Ganancias gan = new Ganancias();
            AbrirFormularioEnPanel(gan);
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            Moneda mon = new Moneda();
            AbrirFormularioEnPanel(mon);
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            Personas per = new Personas();
            AbrirFormularioEnPanel(per);
        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            Precios pre = new Precios();
            AbrirFormularioEnPanel(pre);
        }

        private void toolStripButton8_Click(object sender, EventArgs e)
        {
            Producto pro = new Producto();
            AbrirFormularioEnPanel(pro);
        }

        private void toolStripButton9_Click(object sender, EventArgs e)
        {
            Stock stk = new Stock();
            AbrirFormularioEnPanel(stk);
        }

        private void toolStripButton10_Click(object sender, EventArgs e)
        {
            Vendedor ven = new Vendedor();
            AbrirFormularioEnPanel(ven);
        }

        private void toolStripButton11_Click(object sender, EventArgs e)
        {
            Ventas venta = new Ventas();
            AbrirFormularioEnPanel (venta);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Btn_Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
