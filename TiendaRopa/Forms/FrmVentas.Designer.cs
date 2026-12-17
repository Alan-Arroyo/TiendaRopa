using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace TiendaRopa.Forms
{
    partial class FrmVentas
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbCliente;
        private ComboBox cmbEmpleado;
        private ComboBox cmbProducto;
        private TextBox txtCantidad;
        private Button btnAgregarDetalle;
        private Button btnRegistrarVenta;
        private Label lblTotal;
        private DataGridView dgvDetalle;
        private DataGridView dgvVentas;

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
            cmbCliente = new ComboBox();
            cmbEmpleado = new ComboBox();
            cmbProducto = new ComboBox();
            txtCantidad = new TextBox();
            btnAgregarDetalle = new Button();
            btnRegistrarVenta = new Button();
            lblTotal = new Label();
            dgvDetalle = new DataGridView();
            dgvVentas = new DataGridView();

            var lblCliente = new Label { Text = "Cliente", Location = new Point(20, 20), Size = new Size(80, 23) };
            cmbCliente.Location = new Point(110, 20);
            cmbCliente.Size = new Size(220, 23);
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblEmpleado = new Label { Text = "Empleado", Location = new Point(20, 52), Size = new Size(80, 23) };
            cmbEmpleado.Location = new Point(110, 52);
            cmbEmpleado.Size = new Size(220, 23);
            cmbEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblProducto = new Label { Text = "Producto", Location = new Point(20, 92), Size = new Size(80, 23) };
            cmbProducto.Location = new Point(110, 92);
            cmbProducto.Size = new Size(220, 23);
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblCantidad = new Label { Text = "Cantidad", Location = new Point(20, 124), Size = new Size(80, 23) };
            txtCantidad.Location = new Point(110, 124);
            txtCantidad.Size = new Size(100, 23);

            btnAgregarDetalle.Text = "Agregar item";
            btnAgregarDetalle.Location = new Point(220, 122);
            btnAgregarDetalle.Size = new Size(110, 28);
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;

            dgvDetalle.Location = new Point(20, 162);
            dgvDetalle.Size = new Size(540, 150);
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;

            lblTotal.Text = "Total: $0.00";
            lblTotal.Location = new Point(20, 325);
            lblTotal.Size = new Size(200, 25);

            btnRegistrarVenta.Text = "Registrar venta";
            btnRegistrarVenta.Location = new Point(410, 322);
            btnRegistrarVenta.Size = new Size(150, 34);
            btnRegistrarVenta.Click += btnRegistrarVenta_Click;

            var lblHistorial = new Label { Text = "Ventas registradas", Location = new Point(580, 20), Size = new Size(180, 23) };
            dgvVentas.Location = new Point(580, 48);
            dgvVentas.Size = new Size(420, 310);
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.ReadOnly = true;
            dgvVentas.AllowUserToAddRows = false;

            ClientSize = new Size(1020, 380);
            Text = "Ventas";
            Controls.Add(lblCliente);
            Controls.Add(cmbCliente);
            Controls.Add(lblEmpleado);
            Controls.Add(cmbEmpleado);
            Controls.Add(lblProducto);
            Controls.Add(cmbProducto);
            Controls.Add(lblCantidad);
            Controls.Add(txtCantidad);
            Controls.Add(btnAgregarDetalle);
            Controls.Add(dgvDetalle);
            Controls.Add(lblTotal);
            Controls.Add(btnRegistrarVenta);
            Controls.Add(lblHistorial);
            Controls.Add(dgvVentas);
        }
    }
}