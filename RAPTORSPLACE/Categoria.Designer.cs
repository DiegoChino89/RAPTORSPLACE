namespace RAPTORSPLACE
{
    partial class Categoria
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel3 = new System.Windows.Forms.Panel();
            this.alum_volver = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.alum_apellido = new System.Windows.Forms.Label();
            this.txbNOMBRECATEGORIA = new System.Windows.Forms.TextBox();
            this.alum_nombre = new System.Windows.Forms.Label();
            this.cbxIDCATEGORIA = new System.Windows.Forms.ComboBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.alum_tabla = new System.Windows.Forms.Button();
            this.alum_limpiar = new System.Windows.Forms.Button();
            this.alum_buscar = new System.Windows.Forms.Button();
            this.alum_modificar = new System.Windows.Forms.Button();
            this.alum_eliminar = new System.Windows.Forms.Button();
            this.panel7 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_Salir = new System.Windows.Forms.Button();
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btn_Salir);
            this.panel3.Controls.Add(this.alum_volver);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1863, 74);
            this.panel3.TabIndex = 177;
            // 
            // alum_volver
            // 
            this.alum_volver.Location = new System.Drawing.Point(64, 18);
            this.alum_volver.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.alum_volver.Name = "alum_volver";
            this.alum_volver.Size = new System.Drawing.Size(112, 40);
            this.alum_volver.TabIndex = 38;
            this.alum_volver.Text = "Volver";
            this.alum_volver.UseVisualStyleBackColor = true;
            this.alum_volver.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox2.Controls.Add(this.alum_apellido);
            this.groupBox2.Controls.Add(this.txbNOMBRECATEGORIA);
            this.groupBox2.Controls.Add(this.alum_nombre);
            this.groupBox2.Controls.Add(this.cbxIDCATEGORIA);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(18, 112);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(873, 537);
            this.groupBox2.TabIndex = 178;
            this.groupBox2.TabStop = false;
            // 
            // alum_apellido
            // 
            this.alum_apellido.AutoSize = true;
            this.alum_apellido.Location = new System.Drawing.Point(10, 205);
            this.alum_apellido.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.alum_apellido.Name = "alum_apellido";
            this.alum_apellido.Size = new System.Drawing.Size(227, 25);
            this.alum_apellido.TabIndex = 6;
            this.alum_apellido.Text = "NOMBRE CATEGORIA:";
            // 
            // txbNOMBRECATEGORIA
            // 
            this.txbNOMBRECATEGORIA.Location = new System.Drawing.Point(315, 195);
            this.txbNOMBRECATEGORIA.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbNOMBRECATEGORIA.Name = "txbNOMBRECATEGORIA";
            this.txbNOMBRECATEGORIA.Size = new System.Drawing.Size(530, 30);
            this.txbNOMBRECATEGORIA.TabIndex = 5;
            // 
            // alum_nombre
            // 
            this.alum_nombre.AutoSize = true;
            this.alum_nombre.Location = new System.Drawing.Point(10, 151);
            this.alum_nombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.alum_nombre.Name = "alum_nombre";
            this.alum_nombre.Size = new System.Drawing.Size(160, 25);
            this.alum_nombre.TabIndex = 5;
            this.alum_nombre.Text = "ID CATEGORIA:";
            // 
            // cbxIDCATEGORIA
            // 
            this.cbxIDCATEGORIA.FormattingEnabled = true;
            this.cbxIDCATEGORIA.Location = new System.Drawing.Point(315, 140);
            this.cbxIDCATEGORIA.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbxIDCATEGORIA.Name = "cbxIDCATEGORIA";
            this.cbxIDCATEGORIA.Size = new System.Drawing.Size(530, 33);
            this.cbxIDCATEGORIA.TabIndex = 10;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel5.Controls.Add(this.button1);
            this.panel5.Controls.Add(this.alum_tabla);
            this.panel5.Controls.Add(this.alum_limpiar);
            this.panel5.Controls.Add(this.alum_buscar);
            this.panel5.Controls.Add(this.alum_modificar);
            this.panel5.Controls.Add(this.alum_eliminar);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel5.Location = new System.Drawing.Point(0, 763);
            this.panel5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1863, 82);
            this.panel5.TabIndex = 179;
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.button1.AutoSize = true;
            this.button1.Location = new System.Drawing.Point(472, 11);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(136, 62);
            this.button1.TabIndex = 190;
            this.button1.Text = "Guardar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // alum_tabla
            // 
            this.alum_tabla.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.alum_tabla.AutoSize = true;
            this.alum_tabla.Location = new System.Drawing.Point(632, 11);
            this.alum_tabla.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.alum_tabla.Name = "alum_tabla";
            this.alum_tabla.Size = new System.Drawing.Size(136, 62);
            this.alum_tabla.TabIndex = 139;
            this.alum_tabla.Text = "Tabla";
            this.alum_tabla.UseVisualStyleBackColor = true;
            this.alum_tabla.Click += new System.EventHandler(this.alum_tabla_Click);
            // 
            // alum_limpiar
            // 
            this.alum_limpiar.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.alum_limpiar.Location = new System.Drawing.Point(1232, 11);
            this.alum_limpiar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.alum_limpiar.Name = "alum_limpiar";
            this.alum_limpiar.Size = new System.Drawing.Size(136, 62);
            this.alum_limpiar.TabIndex = 37;
            this.alum_limpiar.Text = "Limpiar";
            this.alum_limpiar.UseVisualStyleBackColor = true;
            // 
            // alum_buscar
            // 
            this.alum_buscar.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.alum_buscar.Location = new System.Drawing.Point(786, 11);
            this.alum_buscar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.alum_buscar.Name = "alum_buscar";
            this.alum_buscar.Size = new System.Drawing.Size(136, 62);
            this.alum_buscar.TabIndex = 36;
            this.alum_buscar.Text = "Buscar";
            this.alum_buscar.UseVisualStyleBackColor = true;
            // 
            // alum_modificar
            // 
            this.alum_modificar.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.alum_modificar.Location = new System.Drawing.Point(938, 11);
            this.alum_modificar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.alum_modificar.Name = "alum_modificar";
            this.alum_modificar.Size = new System.Drawing.Size(136, 62);
            this.alum_modificar.TabIndex = 34;
            this.alum_modificar.Text = "Modificar";
            this.alum_modificar.UseVisualStyleBackColor = true;
            this.alum_modificar.Click += new System.EventHandler(this.alum_modificar_Click);
            // 
            // alum_eliminar
            // 
            this.alum_eliminar.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.alum_eliminar.Location = new System.Drawing.Point(1086, 11);
            this.alum_eliminar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.alum_eliminar.Name = "alum_eliminar";
            this.alum_eliminar.Size = new System.Drawing.Size(136, 62);
            this.alum_eliminar.TabIndex = 35;
            this.alum_eliminar.Text = "Eliminar";
            this.alum_eliminar.UseVisualStyleBackColor = true;
            this.alum_eliminar.Click += new System.EventHandler(this.alum_eliminar_Click);
            // 
            // panel7
            // 
            this.panel7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel7.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel7.Controls.Add(this.dataGridView1);
            this.panel7.Location = new System.Drawing.Point(990, 83);
            this.panel7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(855, 671);
            this.panel7.TabIndex = 180;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(21, 23);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(810, 626);
            this.dataGridView1.TabIndex = 135;
            // 
            // btn_Salir
            // 
            this.btn_Salir.Location = new System.Drawing.Point(235, 19);
            this.btn_Salir.Name = "btn_Salir";
            this.btn_Salir.Size = new System.Drawing.Size(140, 39);
            this.btn_Salir.TabIndex = 39;
            this.btn_Salir.Text = "Salir";
            this.btn_Salir.UseVisualStyleBackColor = true;
            this.btn_Salir.Click += new System.EventHandler(this.btn_Salir_Click);
            // 
            // Categoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1863, 845);
            this.Controls.Add(this.panel7);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.panel3);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Categoria";
            this.Text = "Categoria";
            this.panel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button alum_volver;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label alum_apellido;
        private System.Windows.Forms.TextBox txbNOMBRECATEGORIA;
        private System.Windows.Forms.Label alum_nombre;
        private System.Windows.Forms.ComboBox cbxIDCATEGORIA;
        private System.Windows.Forms.Panel panel5;
        internal System.Windows.Forms.Button button1;
        internal System.Windows.Forms.Button alum_tabla;
        private System.Windows.Forms.Button alum_limpiar;
        private System.Windows.Forms.Button alum_buscar;
        private System.Windows.Forms.Button alum_modificar;
        private System.Windows.Forms.Button alum_eliminar;
        private System.Windows.Forms.Panel panel7;
        internal System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_Salir;
    }
}