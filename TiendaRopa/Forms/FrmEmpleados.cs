using System;
using System.Linq;
using System.Windows.Forms;
using TiendaRopa.Data;
using TiendaRopa.Models;

namespace TiendaRopa.Forms
{
    public partial class FrmEmpleados : Form
    {
        private readonly TiendaRopaContext _context = new TiendaRopaContext();
        private int _empleadoIdSeleccionado = 0;

        public FrmEmpleados()
        {
            InitializeComponent();
            CargarEmpleados();
        }

        private void CargarEmpleados()
        {
            dgvEmpleados.DataSource = _context.Empleados
                .Select(e => new
                {
                    e.EmpleadoId,
                    e.NombreCompleto,
                    e.Cargo,
                    e.Usuario
                })
                .ToList();
        }

        private void LimpiarCampos()
        {
            _empleadoIdSeleccionado = 0;
            txtNombreCompleto.Clear();
            txtCargo.Clear();
            txtUsuario.Clear();
            txtClave.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var empleado = new Empleado
            {
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                Cargo = txtCargo.Text.Trim(),
                Usuario = txtUsuario.Text.Trim(),
                Clave = txtClave.Text
            };

            _context.Empleados.Add(empleado);
            _context.SaveChanges();
            LimpiarCampos();
            CargarEmpleados();
            MessageBox.Show("Empleado registrado.");
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_empleadoIdSeleccionado == 0) return;

            var empleado = _context.Empleados.Find(_empleadoIdSeleccionado);
            if (empleado != null)
            {
                empleado.NombreCompleto = txtNombreCompleto.Text.Trim();
                empleado.Cargo = txtCargo.Text.Trim();
                empleado.Usuario = txtUsuario.Text.Trim();
                if (!string.IsNullOrEmpty(txtClave.Text))
                {
                    empleado.Clave = txtClave.Text;
                }

                _context.SaveChanges();
                LimpiarCampos();
                CargarEmpleados();
                MessageBox.Show("Empleado actualizado.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_empleadoIdSeleccionado == 0) return;

            var empleado = _context.Empleados.Find(_empleadoIdSeleccionado);
            if (empleado != null)
            {
                _context.Empleados.Remove(empleado);
                _context.SaveChanges();
                LimpiarCampos();
                CargarEmpleados();
                MessageBox.Show("Empleado eliminado.");
            }
        }

        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvEmpleados.Rows[e.RowIndex];
                _empleadoIdSeleccionado = Convert.ToInt32(row.Cells["EmpleadoId"].Value);
                txtNombreCompleto.Text = row.Cells["NombreCompleto"].Value.ToString();
                txtCargo.Text = row.Cells["Cargo"].Value.ToString();
                txtUsuario.Text = row.Cells["Usuario"].Value.ToString();
                txtClave.Clear();
            }
        }
    }
}