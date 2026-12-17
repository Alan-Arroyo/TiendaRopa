using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace TiendaRopa.Forms
{
    partial class FrmEmpleados
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtNombreCompleto;
        private TextBox txtCargo;
        private TextBox txtUsuario;
        private TextBox txtClave;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private DataGridView dgvEmpleados;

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
            txtCargo = new TextBox();
            txtUsuario = new TextBox();
            txtClave = new TextBox();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            dgvEmpleados = new DataGridView();

            var lblNombre = new Label { Text = "Nombre", Location = new Point(20, 20), Size = new Size(80, 23) };
            txtNombreCompleto.Location = new Point(110, 20);
            txtNombreCompleto.Size = new Size(200, 23);

            var lblCargo = new Label { Text = "Cargo", Location = new Point(20, 52), Size = new Size(80, 23) };
            txtCargo.Location = new Point(110, 52);
            txtCargo.Size = new Size(200, 23);

            var lblUsuario = new Label { Text = "Usuario", Location = new Point(20, 84), Size = new Size(80, 23) };
            txtUsuario.Location = new Point(110, 84);
            txtUsuario.Size = new Size(200, 23);

            var lblClave = new Label { Text = "Clave", Location = new Point(20, 116), Size = new Size(80, 23) };
            txtClave.Location = new Point(110, 116);
            txtClave.Size = new Size(200, 23);
            txtClave.UseSystemPasswordChar = true;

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

            dgvEmpleados.Location = new Point(340, 20);
            dgvEmpleados.Size = new Size(520, 340);
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.AllowUserToAddRows = false;
            dgvEmpleados.CellClick += dgvEmpleados_CellClick;

            ClientSize = new Size(880, 385);
            Text = "Empleados";
            Controls.Add(lblNombre);
            Controls.Add(txtNombreCompleto);
            Controls.Add(lblCargo);
            Controls.Add(txtCargo);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(lblClave);
            Controls.Add(txtClave);
            Controls.Add(btnGuardar);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvEmpleados);
        }
    }
}