using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace TiendaRopa.Forms
{
    partial class FrmProductos
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtNombre;
        private TextBox txtTalla;
        private TextBox txtColor;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dgvProductos;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtNombre = new TextBox();
            txtTalla = new TextBox();
            txtColor = new TextBox();
            txtPrecio = new TextBox();
            txtStock = new TextBox();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dgvProductos = new DataGridView();

            var lblNombre = new Label { Text = "Nombre", Location = new Point(20, 20), Size = new Size(80, 23) };
            txtNombre.Location = new Point(110, 20);
            txtNombre.Size = new Size(200, 23);

            var lblTalla = new Label { Text = "Talla", Location = new Point(20, 52), Size = new Size(80, 23) };
            txtTalla.Location = new Point(110, 52);
            txtTalla.Size = new Size(200, 23);

            var lblColor = new Label { Text = "Color", Location = new Point(20, 84), Size = new Size(80, 23) };
            txtColor.Location = new Point(110, 84);
            txtColor.Size = new Size(200, 23);

            var lblPrecio = new Label { Text = "Precio", Location = new Point(20, 116), Size = new Size(80, 23) };
            txtPrecio.Location = new Point(110, 116);
            txtPrecio.Size = new Size(200, 23);

            var lblStock = new Label { Text = "Stock", Location = new Point(20, 148), Size = new Size(80, 23) };
            txtStock.Location = new Point(110, 148);
            txtStock.Size = new Size(200, 23);

            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(20, 190);
            btnGuardar.Size = new Size(90, 32);
            btnGuardar.Click += btnGuardar_Click;

            btnActualizar.Text = "Actualizar";
            btnActualizar.Location = new Point(120, 190);
            btnActualizar.Size = new Size(90, 32);
            btnActualizar.Click += btnActualizar_Click;

            btnEliminar.Text = "Eliminar";
            btnEliminar.Location = new Point(220, 190);
            btnEliminar.Size = new Size(90, 32);
            btnEliminar.Click += btnEliminar_Click;

            dgvProductos.Location = new Point(340, 20);
            dgvProductos.Size = new Size(520, 360);
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.CellClick += dgvProductos_CellClick;

            ClientSize = new Size(880, 405);
            Text = "Productos";
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblTalla);
            Controls.Add(txtTalla);
            Controls.Add(lblColor);
            Controls.Add(txtColor);
            Controls.Add(lblPrecio);
            Controls.Add(txtPrecio);
            Controls.Add(lblStock);
            Controls.Add(txtStock);
            Controls.Add(btnGuardar);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvProductos);
        }
    }
}