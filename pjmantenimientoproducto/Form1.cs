using pjmantenimientoproducto.ProductosServiceRef;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace pjmantenimientoproducto
{

    public partial class fproducto : Form
    {
        private int paginaActual = 1;
        private int cantidadPorPagina = 50;
        private int totalRegistros = 0;
        private int totalPaginas = 0;
        private Color colorBorde = Color.Gray;
        private DataGridViewRow fila;
        public fproducto()
        {
            InitializeComponent();
        }

        private void fproducto_Load(object sender, EventArgs e)
        {
            //llenargrid();
            ConfigurarGrid();
            ConfigurarComboCantidad();
            ConfigurarEstiloBotones();

            panelbuscar.BorderStyle = BorderStyle.None;
            txtbuscar.BorderStyle = BorderStyle.None;
            CargarProductos();

        }
        private void ConfigurarComboCantidad()
        {

            cbcantidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cbcantidad.Items.Clear();
            cbcantidad.Items.Add("10");
            cbcantidad.Items.Add("25");
            cbcantidad.Items.Add("50");
            cbcantidad.Items.Add("100");
            cbcantidad.SelectedItem = "50";
        }

        private void ConfigurarEstiloBotones()
        {
            FormatearBoton(btnbuscar);
            FormatearBoton(btnprimero);
            FormatearBoton(btnanterior);
            FormatearBoton(btnsiguiente);
            FormatearBoton(btnultimo);
        }




        private void FormatearBoton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(45, 125, 210);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }
        private void ConfigurarGrid()
        {
            dgdatos.ReadOnly = true;
            dgdatos.AllowUserToAddRows = false;
            dgdatos.AllowUserToDeleteRows = false;
            dgdatos.AllowUserToResizeRows = false;
            dgdatos.MultiSelect = false;
            dgdatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgdatos.RowHeadersVisible = false;
            dgdatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgdatos.BackgroundColor = Color.White;
            dgdatos.BorderStyle = BorderStyle.None;
            dgdatos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgdatos.EnableHeadersVisualStyles = false;

            dgdatos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 125, 210);
            dgdatos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgdatos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgdatos.ColumnHeadersHeight = 35;

            dgdatos.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgdatos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 252);
            dgdatos.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgdatos.DefaultCellStyle.BackColor = Color.White;
            dgdatos.DefaultCellStyle.ForeColor = Color.Black;

            dgdatos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 252);
        }

        private void ConfigurarEncabezadosGrid()
        {
            if (dgdatos.Columns.Contains("id"))
                dgdatos.Columns["id"].HeaderText = "ID";

            if (dgdatos.Columns.Contains("descripcion"))
                dgdatos.Columns["descripcion"].HeaderText = "Descripción";

            if (dgdatos.Columns.Contains("stock"))
                dgdatos.Columns["stock"].HeaderText = "Stock";

            if (dgdatos.Columns.Contains("precio"))
                dgdatos.Columns["precio"].HeaderText = "Precio";

            if (dgdatos.Columns.Contains("fechaven"))
                dgdatos.Columns["fechaven"].HeaderText = "Fecha Venc.";

            if (dgdatos.Columns.Contains("precio"))
                dgdatos.Columns["precio"].DefaultCellStyle.Format = "N2";

            if (dgdatos.Columns.Contains("fechaven"))
                dgdatos.Columns["fechaven"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void CargarProductos()
        {
            try
            {
                string filtro = string.IsNullOrWhiteSpace(txtbuscar.Text) ? null : txtbuscar.Text.Trim();
                if (filtro == "Buscar") filtro = "";

                using (ProductosServiceRef.ProductosServiceClient cliente = new ProductosServiceRef.ProductosServiceClient())
                {
                    DataSet ds = cliente.SP_BuscarProductopaginado(paginaActual, cantidadPorPagina, filtro);

                    if (ds != null && ds.Tables.Count >= 2)
                    {
                        totalRegistros = Convert.ToInt32(ds.Tables[0].Rows[0]["TotalRegistros"]);
                        totalPaginas = (int)Math.Ceiling((double)totalRegistros / cantidadPorPagina);

                        dgdatos.DataSource = ds.Tables[1];

                        ConfigurarEncabezadosGrid();

                        int desde = totalRegistros == 0 ? 0 : ((paginaActual - 1) * cantidadPorPagina) + 1;
                        int hasta = Math.Min(paginaActual * cantidadPorPagina, totalRegistros);

                        lblpagina.Text = "Página " + paginaActual + " de " + (totalPaginas == 0 ? 1 : totalPaginas);
                        LblTotalRegistros.Text = "Mostrando " + desde + " a " + hasta + " de " + totalRegistros + " registros";

                        ActualizarBotonesPaginacion();
                    }
                    else
                    {
                        dgdatos.DataSource = null;
                        lblpagina.Text = "Página 0 de 0";
                        LblTotalRegistros.Text = "Sin registros";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarBotonesPaginacion()
        {
            btnprimero.Enabled = paginaActual > 1;
            btnanterior.Enabled = paginaActual > 1;
            btnsiguiente.Enabled = paginaActual < totalPaginas;
            btnultimo.Enabled = paginaActual < totalPaginas;
        }



        private void llenargrid()
        {
            dgdatos.DataSource = null;
            using (ProductosServiceRef.ProductosServiceClient cliente = new ProductosServiceRef.ProductosServiceClient())
            {
                dgdatos.DataSource = cliente.SP_ListarProducto().Tables[0];

                dgdatos.Columns["id"].HeaderText = "ID";
                dgdatos.Columns["descripcion"].HeaderText = "Descripción";
                dgdatos.Columns["Stock"].HeaderText = "Stock";
                dgdatos.Columns["precio"].HeaderText = "Precio";
                dgdatos.Columns["fechaven"].HeaderText = "Fecha de Vencimiento";



            }
        }


        private void txtbuscar_Enter(object sender, EventArgs e)
        {
            if (txtbuscar.Text == "Buscar")
            {
                txtbuscar.Text = "";
                piclupa.Image = Properties.Resources.vaso;
                txtbuscar.ForeColor = Color.Black;
                colorBorde = Color.DodgerBlue; // azul
                panelbuscar.Invalidate(); // redibuja

            }
        }

        private void txtbuscar_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtbuscar.Text))
            {
                txtbuscar.Text = "Buscar";
                piclupa.Image = Properties.Resources.lupa;
                txtbuscar.ForeColor = Color.Gray;
                colorBorde = Color.Gray; // gris
                panelbuscar.Invalidate();
            }
        }

        private void panelbuscar_Paint(object sender, PaintEventArgs e)
        {

            int radio = 10;
            int grosor = 2;

            Rectangle rect = new Rectangle(0, 0, panelbuscar.Width - 1, panelbuscar.Height - 1);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, radio, radio, 180, 90);
                path.AddArc(rect.Right - radio, rect.Y, radio, radio, 270, 90);
                path.AddArc(rect.Right - radio, rect.Bottom - radio, radio, radio, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radio, radio, radio, 90, 90);
                path.CloseAllFigures();

                using (Pen pen = new Pen(colorBorde, grosor))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            paginaActual = 1;
            CargarProductos();

        }

        private void btnprimero_Click(object sender, EventArgs e)
        {
            paginaActual = 1;
            CargarProductos();

        }

        private void btnanterior_Click(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                CargarProductos();
            }
        }

        private void btnsiguiente_Click(object sender, EventArgs e)
        {
            if (paginaActual < totalPaginas)
            {
                paginaActual++;
                CargarProductos();
            }
        }

        private void btnultimo_Click(object sender, EventArgs e)
        {
            if (totalPaginas > 0)
            {
                paginaActual = totalPaginas;
                CargarProductos();
            }
        }

        private void cbcantidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbcantidad.SelectedItem != null)
            {
                cantidadPorPagina = Convert.ToInt32(cbcantidad.SelectedItem.ToString());
                paginaActual = 1;
                CargarProductos();
            }
        }

        private void txtbuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                paginaActual = 1;
                CargarProductos();
                e.SuppressKeyPress = true;
            }
        }

        private void txtstock_KeyPress(object sender, KeyPressEventArgs e)
        {
            //permitir solo numeros y tecla backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; //bloquea el carácter
            }
        }


        private void txtprecio_KeyPress(object sender, KeyPressEventArgs e)
        {


            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && !char.IsPunctuation(e.KeyChar))
                e.Handled = true;



        }

        private bool validarcontroles()
        {
            if (txtdecripcion.Text.Trim() == "")
            {
                MessageBox.Show("Error, el campo descripción es requerido", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else if (txtstock.Text.Trim() == "")
            {
                MessageBox.Show("Error, el campo Stock es requerido", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else if (txtprecio.Text.Trim() == "")
            {
                MessageBox.Show("Error, el campo Precio es requerido", "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else if (!esnumero(txtstock.Text.Trim(), "stock"))
                return false;
            else if (!EsDecimal(txtprecio.Text.Trim(), "precio"))
                return false;
            else
                return true;
        }

        private bool esnumero(string valor, string campo)
        {


            try
            {

                int numero = Convert.ToInt32(valor);
                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show("En el campo " + campo + " debe ingresar un valor numérico", "Valor incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private bool EsDecimal(String texto, string campo)
        {
            decimal valor;

            if (!decimal.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out valor))
            {
                MessageBox.Show("En el " + campo + " debe ingresar un número válido (ej: 10 ó 10.5)", "Valor incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;
            }

            return true;

        }




        private void txtdecripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtstock.Focus();
            }
        }

        private void limpiezatxtbox()
        {
            txtdecripcion.Text = "";
            txtdecripcion.Tag = ""; 
            txtstock.Text = "";
            txtprecio.Text = "";
            dtfechavencimiento.Value = DateTime.Now;

        }


        private void nguardar_Click(object sender, EventArgs e)
        {
            if (!validarcontroles())
            {
                return;

            }

            using (ProductosServiceClient cliente = new ProductosServiceClient())
            {
                cproducto producto = new cproducto();
                producto.descripcion = txtdecripcion.Text.Trim();
                producto.stock = Convert.ToInt32(txtstock.Text.Trim());
                producto.precio = Convert.ToDecimal(txtprecio.Text.Trim());
                producto.fechaven = Convert.ToDateTime(dtfechavencimiento.Value);

                cliente.SP_INSERTARPRODUCTO(producto);

                MessageBox.Show("Sus datos han sido ingresados sastifactoriamente", "Datos guardados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                limpiezatxtbox();
                nmodificar.Enabled = false;
                txtdecripcion.Focus();
                paginaActual = 1;
                CargarProductos();


            }
        }

        private void dgdatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            fila = dgdatos.Rows[e.RowIndex];

        }

        private void dgdatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtdecripcion.Text = fila.Cells["descripcion"].Value.ToString();
            txtdecripcion.Tag = fila.Cells["Id"].Value.ToString();
            txtstock.Text = fila.Cells["stock"].Value.ToString();
            txtprecio.Text = fila.Cells["precio"].Value.ToString();
            dtfechavencimiento.Value = Convert.ToDateTime(fila.Cells["fechaven"].Value);
            nmodificar.Enabled = true; 

        }

        private void neliminar_Click(object sender, EventArgs e)
        {
            if (fila == null)
            {
                MessageBox.Show("Por favor seleccione un elmento de la lista para poder eliminar", "Eliminación de Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cproducto producto = new cproducto(); 
           

            int id = Convert.ToInt32(fila.Cells["id"].Value.ToString());

            producto.id = id; 

            DialogResult repuesta = MessageBox.Show("¿Desea eliminar: \n Producto: " + fila.Cells["descripcion"].Value.ToString() + "\nId: " + fila.Cells["id"].Value.ToString() + " ?", "Eliminación de Registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


            if (repuesta == DialogResult.Yes)
            {
                using (ProductosServiceClient cliente = new ProductosServiceClient())
                {
                    cliente.SP_ELIMINARPRODUCTO(producto);
                    MessageBox.Show("El registro ha sido eliminado sastifactoriamente", "Eliminación de Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    limpiezatxtbox();
                    paginaActual = 1;
                    CargarProductos(); 
                    nmodificar.Enabled = false;
                    txtdecripcion.Focus(); 

                }
            }

        }

        private void nmodificar_Click(object sender, EventArgs e)
        {
            if (!validarcontroles())
            {
                return;

            }

            using (ProductosServiceClient cliente = new ProductosServiceClient())
            {
                cproducto producto = new cproducto();
                producto.id = Convert.ToInt32(txtdecripcion.Tag.ToString()); 
                producto.descripcion = txtdecripcion.Text.Trim();
                producto.stock = Convert.ToInt32(txtstock.Text.Trim());
                producto.precio = Convert.ToDecimal(txtprecio.Text.Trim());
                producto.fechaven = Convert.ToDateTime(dtfechavencimiento.Value);

                cliente.SP_ACTUALIZARPRODUCTO(producto);

                MessageBox.Show("Sus datos han sido actualizados sastifactoriamente", "Datos actualizados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                limpiezatxtbox();
                nmodificar.Enabled = false;
                txtdecripcion.Focus();
                paginaActual = 1;
                CargarProductos();


            }
        }
    }
}
