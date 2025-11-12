namespace RAPTORSPLACE
{
    partial class Login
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
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.log_titulo = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.log_clave = new System.Windows.Forms.Label();
            this.log_ingresar = new System.Windows.Forms.Button();
            this.txbUsuario = new System.Windows.Forms.TextBox();
            this.txbContraseña = new System.Windows.Forms.TextBox();
            this.log_usuario = new System.Windows.Forms.Label();
            this.log_recuperar = new System.Windows.Forms.LinkLabel();
            this.btn_Salir = new System.Windows.Forms.Button();
            this.panel3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel3.Controls.Add(this.btn_Salir);
            this.panel3.Controls.Add(this.comboBox1);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.log_titulo);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1896, 120);
            this.panel3.TabIndex = 181;
            // 
            // comboBox1
            // 
            this.comboBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(1696, 18);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(180, 28);
            this.comboBox1.TabIndex = 141;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1623, 23);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 20);
            this.label5.TabIndex = 140;
            this.label5.Text = "Idiomas";
            // 
            // log_titulo
            // 
            this.log_titulo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.log_titulo.AutoSize = true;
            this.log_titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.log_titulo.Location = new System.Drawing.Point(813, 29);
            this.log_titulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.log_titulo.Name = "log_titulo";
            this.log_titulo.Size = new System.Drawing.Size(389, 69);
            this.log_titulo.TabIndex = 137;
            this.log_titulo.Text = "RaptorsPlace";
            this.log_titulo.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.Controls.Add(this.log_clave);
            this.groupBox1.Controls.Add(this.log_ingresar);
            this.groupBox1.Controls.Add(this.txbUsuario);
            this.groupBox1.Controls.Add(this.txbContraseña);
            this.groupBox1.Controls.Add(this.log_usuario);
            this.groupBox1.Location = new System.Drawing.Point(312, 308);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(1274, 432);
            this.groupBox1.TabIndex = 189;
            this.groupBox1.TabStop = false;
            // 
            // log_clave
            // 
            this.log_clave.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.log_clave.AutoSize = true;
            this.log_clave.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.log_clave.Location = new System.Drawing.Point(51, 223);
            this.log_clave.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.log_clave.Name = "log_clave";
            this.log_clave.Size = new System.Drawing.Size(183, 37);
            this.log_clave.TabIndex = 13;
            this.log_clave.Text = "Contraseña";
            // 
            // log_ingresar
            // 
            this.log_ingresar.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.log_ingresar.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.log_ingresar.Location = new System.Drawing.Point(566, 332);
            this.log_ingresar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.log_ingresar.Name = "log_ingresar";
            this.log_ingresar.Size = new System.Drawing.Size(177, 58);
            this.log_ingresar.TabIndex = 3;
            this.log_ingresar.Text = "Ingresar";
            this.log_ingresar.UseVisualStyleBackColor = true;
            this.log_ingresar.Click += new System.EventHandler(this.log_ingresar_Click);
            // 
            // txbUsuario
            // 
            this.txbUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txbUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbUsuario.Location = new System.Drawing.Point(450, 85);
            this.txbUsuario.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbUsuario.Name = "txbUsuario";
            this.txbUsuario.Size = new System.Drawing.Size(718, 44);
            this.txbUsuario.TabIndex = 1;
            // 
            // txbContraseña
            // 
            this.txbContraseña.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txbContraseña.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbContraseña.Location = new System.Drawing.Point(450, 226);
            this.txbContraseña.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txbContraseña.Name = "txbContraseña";
            this.txbContraseña.Size = new System.Drawing.Size(718, 44);
            this.txbContraseña.TabIndex = 2;
            this.txbContraseña.UseSystemPasswordChar = true;
            // 
            // log_usuario
            // 
            this.log_usuario.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.log_usuario.AutoSize = true;
            this.log_usuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.log_usuario.Location = new System.Drawing.Point(51, 85);
            this.log_usuario.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.log_usuario.Name = "log_usuario";
            this.log_usuario.Size = new System.Drawing.Size(128, 37);
            this.log_usuario.TabIndex = 11;
            this.log_usuario.Text = "Usuario";
            // 
            // log_recuperar
            // 
            this.log_recuperar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.log_recuperar.AutoSize = true;
            this.log_recuperar.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.log_recuperar.Location = new System.Drawing.Point(18, 965);
            this.log_recuperar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.log_recuperar.Name = "log_recuperar";
            this.log_recuperar.Size = new System.Drawing.Size(340, 37);
            this.log_recuperar.TabIndex = 190;
            this.log_recuperar.TabStop = true;
            this.log_recuperar.Text = "Recuperar Contraseña";
            // 
            // btn_Salir
            // 
            this.btn_Salir.Location = new System.Drawing.Point(265, 35);
            this.btn_Salir.Name = "btn_Salir";
            this.btn_Salir.Size = new System.Drawing.Size(165, 51);
            this.btn_Salir.TabIndex = 142;
            this.btn_Salir.Text = "Salir";
            this.btn_Salir.UseVisualStyleBackColor = true;
            this.btn_Salir.Click += new System.EventHandler(this.btn_Salir_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1896, 1048);
            this.Controls.Add(this.log_recuperar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel3);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Login";
            this.Text = "Login";
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label log_titulo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label log_clave;
        private System.Windows.Forms.Button log_ingresar;
        private System.Windows.Forms.TextBox txbUsuario;
        private System.Windows.Forms.TextBox txbContraseña;
        private System.Windows.Forms.Label log_usuario;
        private System.Windows.Forms.LinkLabel log_recuperar;
        private System.Windows.Forms.Button btn_Salir;
    }
}