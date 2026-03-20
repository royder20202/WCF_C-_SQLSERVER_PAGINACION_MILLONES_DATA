namespace pjmantenimientoproducto
{
    partial class fproducto
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtdecripcion = new System.Windows.Forms.TextBox();
            this.txtstock = new System.Windows.Forms.TextBox();
            this.txtprecio = new System.Windows.Forms.TextBox();
            this.dtfechavencimiento = new System.Windows.Forms.DateTimePicker();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.nguardar = new System.Windows.Forms.ToolStripMenuItem();
            this.nmodificar = new System.Windows.Forms.ToolStripMenuItem();
            this.neliminar = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.nsalir = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgdatos = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cbcantidad = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnbuscar = new System.Windows.Forms.Button();
            this.panelbuscar = new System.Windows.Forms.Panel();
            this.txtbuscar = new System.Windows.Forms.TextBox();
            this.piclupa = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnultimo = new System.Windows.Forms.Button();
            this.btnsiguiente = new System.Windows.Forms.Button();
            this.btnanterior = new System.Windows.Forms.Button();
            this.lblpagina = new System.Windows.Forms.Label();
            this.btnprimero = new System.Windows.Forms.Button();
            this.LblTotalRegistros = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgdatos)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.panelbuscar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piclupa)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Descripción:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(436, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Stock:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(56, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Precio:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(388, 101);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Fecha Vencimiento:";
            // 
            // txtdecripcion
            // 
            this.txtdecripcion.Location = new System.Drawing.Point(126, 57);
            this.txtdecripcion.MaxLength = 50;
            this.txtdecripcion.Name = "txtdecripcion";
            this.txtdecripcion.Size = new System.Drawing.Size(249, 26);
            this.txtdecripcion.TabIndex = 4;
            this.txtdecripcion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtdecripcion_KeyPress);
            // 
            // txtstock
            // 
            this.txtstock.Location = new System.Drawing.Point(502, 57);
            this.txtstock.MaxLength = 5;
            this.txtstock.Name = "txtstock";
            this.txtstock.Size = new System.Drawing.Size(249, 26);
            this.txtstock.TabIndex = 5;
            this.txtstock.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtstock_KeyPress);
            // 
            // txtprecio
            // 
            this.txtprecio.Location = new System.Drawing.Point(126, 98);
            this.txtprecio.MaxLength = 8;
            this.txtprecio.Name = "txtprecio";
            this.txtprecio.Size = new System.Drawing.Size(249, 26);
            this.txtprecio.TabIndex = 6;
            this.txtprecio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtprecio_KeyPress);
            // 
            // dtfechavencimiento
            // 
            this.dtfechavencimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtfechavencimiento.Location = new System.Drawing.Point(554, 101);
            this.dtfechavencimiento.Name = "dtfechavencimiento";
            this.dtfechavencimiento.Size = new System.Drawing.Size(197, 26);
            this.dtfechavencimiento.TabIndex = 7;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.DodgerBlue;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nguardar,
            this.nmodificar,
            this.neliminar,
            this.toolStripMenuItem1,
            this.nsalir});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(795, 29);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // nguardar
            // 
            this.nguardar.ForeColor = System.Drawing.Color.White;
            this.nguardar.Name = "nguardar";
            this.nguardar.Size = new System.Drawing.Size(99, 25);
            this.nguardar.Text = "GUARDAR";
            this.nguardar.Click += new System.EventHandler(this.nguardar_Click);
            // 
            // nmodificar
            // 
            this.nmodificar.ForeColor = System.Drawing.Color.White;
            this.nmodificar.Name = "nmodificar";
            this.nmodificar.Size = new System.Drawing.Size(110, 25);
            this.nmodificar.Text = "MODIFICAR";
            this.nmodificar.Click += new System.EventHandler(this.nmodificar_Click);
            // 
            // neliminar
            // 
            this.neliminar.ForeColor = System.Drawing.Color.White;
            this.neliminar.Name = "neliminar";
            this.neliminar.Size = new System.Drawing.Size(98, 25);
            this.neliminar.Text = "ELIMINAR";
            this.neliminar.Click += new System.EventHandler(this.neliminar_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.ForeColor = System.Drawing.Color.White;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(27, 25);
            this.toolStripMenuItem1.Text = "|";
            // 
            // nsalir
            // 
            this.nsalir.ForeColor = System.Drawing.Color.White;
            this.nsalir.Name = "nsalir";
            this.nsalir.Size = new System.Drawing.Size(65, 25);
            this.nsalir.Text = "SALIR";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgdatos);
            this.groupBox1.Location = new System.Drawing.Point(12, 186);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(763, 263);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            // 
            // dgdatos
            // 
            this.dgdatos.AllowUserToAddRows = false;
            this.dgdatos.AllowUserToDeleteRows = false;
            this.dgdatos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgdatos.BackgroundColor = System.Drawing.Color.White;
            this.dgdatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgdatos.Location = new System.Drawing.Point(6, 16);
            this.dgdatos.Name = "dgdatos";
            this.dgdatos.ReadOnly = true;
            this.dgdatos.Size = new System.Drawing.Size(751, 241);
            this.dgdatos.TabIndex = 10;
            this.dgdatos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgdatos_CellClick);
            this.dgdatos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgdatos_CellDoubleClick);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.cbcantidad);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.btnbuscar);
            this.groupBox2.Controls.Add(this.panelbuscar);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(12, 133);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(763, 63);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(661, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(94, 20);
            this.label8.TabIndex = 19;
            this.label8.Text = "por página";
            // 
            // cbcantidad
            // 
            this.cbcantidad.FormattingEnabled = true;
            this.cbcantidad.Location = new System.Drawing.Point(518, 22);
            this.cbcantidad.Name = "cbcantidad";
            this.cbcantidad.Size = new System.Drawing.Size(137, 28);
            this.cbcantidad.TabIndex = 18;
            this.cbcantidad.SelectedIndexChanged += new System.EventHandler(this.cbcantidad_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(437, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 20);
            this.label7.TabIndex = 17;
            this.label7.Text = "Mostrar:";
            // 
            // btnbuscar
            // 
            this.btnbuscar.Location = new System.Drawing.Point(348, 20);
            this.btnbuscar.Name = "btnbuscar";
            this.btnbuscar.Size = new System.Drawing.Size(83, 30);
            this.btnbuscar.TabIndex = 16;
            this.btnbuscar.Text = "&Buscar";
            this.btnbuscar.UseVisualStyleBackColor = true;
            this.btnbuscar.Click += new System.EventHandler(this.btnbuscar_Click);
            // 
            // panelbuscar
            // 
            this.panelbuscar.BackColor = System.Drawing.Color.White;
            this.panelbuscar.Controls.Add(this.txtbuscar);
            this.panelbuscar.Controls.Add(this.piclupa);
            this.panelbuscar.Location = new System.Drawing.Point(92, 20);
            this.panelbuscar.Name = "panelbuscar";
            this.panelbuscar.Size = new System.Drawing.Size(250, 30);
            this.panelbuscar.TabIndex = 15;
            this.panelbuscar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelbuscar_Paint);
            // 
            // txtbuscar
            // 
            this.txtbuscar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtbuscar.ForeColor = System.Drawing.Color.Gray;
            this.txtbuscar.Location = new System.Drawing.Point(30, 5);
            this.txtbuscar.Name = "txtbuscar";
            this.txtbuscar.Size = new System.Drawing.Size(215, 19);
            this.txtbuscar.TabIndex = 14;
            this.txtbuscar.Text = "Buscar";
            this.txtbuscar.Enter += new System.EventHandler(this.txtbuscar_Enter);
            this.txtbuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbuscar_KeyDown);
            this.txtbuscar.Leave += new System.EventHandler(this.txtbuscar_Leave);
            // 
            // piclupa
            // 
            this.piclupa.Image = global::pjmantenimientoproducto.Properties.Resources.lupa;
            this.piclupa.Location = new System.Drawing.Point(5, 5);
            this.piclupa.Name = "piclupa";
            this.piclupa.Size = new System.Drawing.Size(20, 20);
            this.piclupa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.piclupa.TabIndex = 0;
            this.piclupa.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(11, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "Buscar: ";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnultimo);
            this.groupBox3.Controls.Add(this.btnsiguiente);
            this.groupBox3.Controls.Add(this.btnanterior);
            this.groupBox3.Controls.Add(this.lblpagina);
            this.groupBox3.Controls.Add(this.btnprimero);
            this.groupBox3.Location = new System.Drawing.Point(12, 439);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(763, 63);
            this.groupBox3.TabIndex = 14;
            this.groupBox3.TabStop = false;
            // 
            // btnultimo
            // 
            this.btnultimo.Location = new System.Drawing.Point(646, 16);
            this.btnultimo.Name = "btnultimo";
            this.btnultimo.Size = new System.Drawing.Size(109, 36);
            this.btnultimo.TabIndex = 24;
            this.btnultimo.Text = "Último >>";
            this.btnultimo.UseVisualStyleBackColor = true;
            this.btnultimo.Click += new System.EventHandler(this.btnultimo_Click);
            // 
            // btnsiguiente
            // 
            this.btnsiguiente.Location = new System.Drawing.Point(531, 16);
            this.btnsiguiente.Name = "btnsiguiente";
            this.btnsiguiente.Size = new System.Drawing.Size(109, 36);
            this.btnsiguiente.TabIndex = 22;
            this.btnsiguiente.Text = "Siguiente >";
            this.btnsiguiente.UseVisualStyleBackColor = true;
            this.btnsiguiente.Click += new System.EventHandler(this.btnsiguiente_Click);
            // 
            // btnanterior
            // 
            this.btnanterior.Location = new System.Drawing.Point(130, 16);
            this.btnanterior.Name = "btnanterior";
            this.btnanterior.Size = new System.Drawing.Size(109, 36);
            this.btnanterior.TabIndex = 20;
            this.btnanterior.Text = "<< Anterior";
            this.btnanterior.UseVisualStyleBackColor = true;
            this.btnanterior.Click += new System.EventHandler(this.btnanterior_Click);
            // 
            // lblpagina
            // 
            this.lblpagina.Location = new System.Drawing.Point(245, 24);
            this.lblpagina.Name = "lblpagina";
            this.lblpagina.Size = new System.Drawing.Size(280, 20);
            this.lblpagina.TabIndex = 17;
            this.lblpagina.Text = "Página 1 de 14";
            this.lblpagina.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnprimero
            // 
            this.btnprimero.Location = new System.Drawing.Point(15, 16);
            this.btnprimero.Name = "btnprimero";
            this.btnprimero.Size = new System.Drawing.Size(109, 36);
            this.btnprimero.TabIndex = 16;
            this.btnprimero.Text = "<< Primero";
            this.btnprimero.UseVisualStyleBackColor = true;
            this.btnprimero.Click += new System.EventHandler(this.btnprimero_Click);
            // 
            // LblTotalRegistros
            // 
            this.LblTotalRegistros.Location = new System.Drawing.Point(12, 505);
            this.LblTotalRegistros.Name = "LblTotalRegistros";
            this.LblTotalRegistros.Size = new System.Drawing.Size(763, 20);
            this.LblTotalRegistros.TabIndex = 26;
            this.LblTotalRegistros.Text = "Página 1 de 14";
            this.LblTotalRegistros.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fproducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(795, 529);
            this.Controls.Add(this.LblTotalRegistros);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dtfechavencimiento);
            this.Controls.Add(this.txtprecio);
            this.Controls.Add(this.txtstock);
            this.Controls.Add(this.txtdecripcion);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.groupBox3);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.MaximizeBox = false;
            this.Name = "fproducto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registro de Productos ";
            this.Load += new System.EventHandler(this.fproducto_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgdatos)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panelbuscar.ResumeLayout(false);
            this.panelbuscar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.piclupa)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtdecripcion;
        private System.Windows.Forms.TextBox txtstock;
        private System.Windows.Forms.TextBox txtprecio;
        private System.Windows.Forms.DateTimePicker dtfechavencimiento;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem nguardar;
        private System.Windows.Forms.ToolStripMenuItem nmodificar;
        private System.Windows.Forms.ToolStripMenuItem neliminar;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem nsalir;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgdatos;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panelbuscar;
        private System.Windows.Forms.PictureBox piclupa;
        private System.Windows.Forms.TextBox txtbuscar;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbcantidad;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnbuscar;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnanterior;
        private System.Windows.Forms.Label lblpagina;
        private System.Windows.Forms.Button btnprimero;
        private System.Windows.Forms.Button btnultimo;
        private System.Windows.Forms.Button btnsiguiente;
        private System.Windows.Forms.Label LblTotalRegistros;
    }
}

