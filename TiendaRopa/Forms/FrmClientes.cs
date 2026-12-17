using System;
using System.Linq;
using System.Windows.Forms;
using TiendaRopa.Data;
using TiendaRopa.Models;

namespace TiendaRopa.Forms
{
    public partial class FrmClientes : Form
    {
        private readonly TiendaRopaContext _context = new TiendaRopaContext();
        private int _clienteIdSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void CargarClientes()
        {
            dgvClientes.DataSource = _context.Clientes.ToList();
        }

        private void LimpiarCampos()
        {
            _clienteIdSeleccionado = 0;
            txtNombreCompleto.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var cliente = new Cliente
            {
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                Cedula = txtCedula.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim()
            };

            _context.Clientes.Add(cliente);
            _context.SaveChanges();
            LimpiarCampos();
            CargarClientes();
            MessageBox.Show("Cliente registrado.");
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_clienteIdSeleccionado == 0) return;

            var cliente = _context.Clientes.Find(_clienteIdSeleccionado);
            if (cliente != null)
            {
                cliente.NombreCompleto = txtNombreCompleto.Text.Trim();
                cliente.Cedula = txtCedula.Text.Trim();
                cliente.Telefono = txtTelefono.Text.Trim();
                cliente.Correo = txtCorreo.Text.Trim();

                _context.SaveChanges();
                LimpiarCampos();
                CargarClientes();
                MessageBox.Show("Cliente actualizado.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_clienteIdSeleccionado == 0) return;

            var cliente = _context.Clientes.Find(_clienteIdSeleccionado);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                _context.SaveChanges();
                LimpiarCampos();
                CargarClientes();
                MessageBox.Show("Cliente eliminado.");
            }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvClientes.Rows[e.RowIndex];
                _clienteIdSeleccionado = Convert.ToInt32(row.Cells["ClienteId"].Value);
                txtNombreCompleto.Text = row.Cells["NombreCompleto"].Value.ToString();
                txtCedula.Text = row.Cells["Cedula"].Value.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString() ?? string.Empty;
                txtCorreo.Text = row.Cells["Correo"].Value?.ToString() ?? string.Empty;
            }
        }
    }
}