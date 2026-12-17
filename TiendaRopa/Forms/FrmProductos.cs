using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using TiendaRopa.Data;
using TiendaRopa.Models;

namespace TiendaRopa.Forms
{
    public partial class FrmProductos : Form
    {
        private readonly TiendaRopaContext _context = new TiendaRopaContext();
        private int _productoIdSeleccionado = 0;

        public FrmProductos()
        {
            InitializeComponent();
            CargarProductos();
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = _context.Productos.ToList();
        }

        private void LimpiarCampos()
        {
            _productoIdSeleccionado = 0;
            txtNombre.Clear();
            txtTalla.Clear();
            txtColor.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }

        private decimal ParsearPrecio(string texto)
        {
            string normalizado = texto.Trim().Replace(',', '.');
            return decimal.Parse(normalizado, NumberStyles.Any, CultureInfo.InvariantCulture);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var producto = new Producto
                {
                    Nombre = txtNombre.Text.Trim(),
                    Talla = txtTalla.Text.Trim(),
                    Color = txtColor.Text.Trim(),
                    Precio = ParsearPrecio(txtPrecio.Text),
                    Stock = int.Parse(txtStock.Text)
                };

                _context.Productos.Add(producto);
                _context.SaveChanges();
                LimpiarCampos();
                CargarProductos();
                MessageBox.Show("Producto registrado.");
            }
            catch (Exception ex)
            {
                _context.ChangeTracker.Clear();
                MessageBox.Show($"Error al guardar: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (_productoIdSeleccionado == 0) return;

            try
            {
                var producto = _context.Productos.Find(_productoIdSeleccionado);
                if (producto != null)
                {
                    producto.Nombre = txtNombre.Text.Trim();
                    producto.Talla = txtTalla.Text.Trim();
                    producto.Color = txtColor.Text.Trim();
                    producto.Precio = ParsearPrecio(txtPrecio.Text);
                    producto.Stock = int.Parse(txtStock.Text);

                    _context.SaveChanges();
                    LimpiarCampos();
                    CargarProductos();
                    MessageBox.Show("Producto actualizado.");
                }
            }
            catch (Exception ex)
            {
                _context.ChangeTracker.Clear();
                MessageBox.Show($"Error al actualizar: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_productoIdSeleccionado == 0) return;

            try
            {
                var producto = _context.Productos.Find(_productoIdSeleccionado);
                if (producto != null)
                {
                    _context.Productos.Remove(producto);
                    _context.SaveChanges();
                    LimpiarCampos();
                    CargarProductos();
                    MessageBox.Show("Producto eliminado.");
                }
            }
            catch (Exception)
            {
                _context.ChangeTracker.Clear();
                MessageBox.Show("No se puede eliminar porque ya tiene ventas asociadas.");
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProductos.Rows[e.RowIndex];
                _productoIdSeleccionado = Convert.ToInt32(row.Cells["ProductoId"].Value);
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtTalla.Text = row.Cells["Talla"].Value.ToString();
                txtColor.Text = row.Cells["Color"].Value.ToString();
                txtPrecio.Text = row.Cells["Precio"].Value.ToString();
                txtStock.Text = row.Cells["Stock"].Value.ToString();
            }
        }
    }
}