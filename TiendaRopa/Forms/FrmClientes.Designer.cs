using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace TiendaRopa.Forms
{
    partial class FrmClientes
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtNombreCompleto;
        private TextBox txtCedula;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dgvClientes;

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
            txtNombreCompleto = new TextBox();
            txtCedula = new TextBox();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dgvClientes = new DataGridView();

            var lblNombre = new Label { Text = "Nombre", Location = new Point(20, 20), Size = new Size(80, 23) };
            txtNombreCompleto.Location = new Point(110, 20);
            txtNombreCompleto.Size = new Size(200, 23);

            var lblCedula = new Label { Text = "Cédula", Location = new Point(20, 52), Size = new Size(80, 23) };
            txtCedula.Location = new Point(110, 52);
            txtCedula.Size = new Size(200, 23);

            var lblTelefono = new Label { Text = "Teléfono", Location = new Point(20, 84), Size = new Size(80, 23) };
            txtTelefono.Location = new Point(110, 84);
            txtTelefono.Size = new Size(200, 23);

            var lblCorreo = new Label { Text = "Correo", Location = new Point(20, 116), Size = new Size(80, 23) };
            txtCorreo.Location = new Point(110, 116);
            txtCorreo.Size = new Size(200, 23);

            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(20, 160);
            btnGuardar.Size = new Size(90, 32);
            btnGuardar.Click += btnGuardar_Click;

            btnActualizar.Text = "Actualizar";
            btnActualizar.Location = new Point(120, 160);
            btnActualizar.Size = new Size(90, 32);
            btnActualizar.Click += btnActualizar_Click;

            btnEliminar.Text = "Eliminar";
            btnEliminar.Location = new Point(220, 160);
            btnEliminar.Size = new Size(90, 32);
            btnEliminar.Click += btnEliminar_Click;

            dgvClientes.Location = new Point(340, 20);
            dgvClientes.Size = new Size(520, 340);
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.CellClick += dgvClientes_CellClick;

            ClientSize = new Size(880, 385);
            Text = "Clientes";
            Controls.Add(lblNombre);
            Controls.Add(txtNombreCompleto);
            Controls.Add(lblCedula);
            Controls.Add(txtCedula);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(btnGuardar);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvClientes);
        }
    }
}