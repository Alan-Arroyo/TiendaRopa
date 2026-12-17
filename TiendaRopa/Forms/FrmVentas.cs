using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using TiendaRopa.Data;
using TiendaRopa.Models;

namespace TiendaRopa.Forms
{
    public partial class FrmVentas : Form
    {
        private readonly TiendaRopaContext _context = new TiendaRopaContext();
        private readonly List<ItemCarrito> _carrito = new List<ItemCarrito>();

        private class ItemCarrito
        {
            public int ProductoId { get; set; }
            public string Producto { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Subtotal { get; set; }
        }

        public FrmVentas()
        {
            InitializeComponent();
            CargarCombos();
            CargarVentas();
        }

        private void CargarCombos()
        {
            cmbCliente.DataSource = _context.Clientes.ToList();
            cmbCliente.DisplayMember = "NombreCompleto";
            cmbCliente.ValueMember = "ClienteId";

            cmbEmpleado.DataSource = _context.Empleados.ToList();
            cmbEmpleado.DisplayMember = "NombreCompleto";
            cmbEmpleado.ValueMember = "EmpleadoId";

            CargarProductosCombo();
        }

        private void CargarProductosCombo()
        {
            cmbProducto.DataSource = _context.Productos.ToList();
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "ProductoId";
        }

        private void RefrescarCarrito()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = _carrito.ToList();
            decimal total = _carrito.Sum(x => x.Subtotal);
            lblTotal.Text = $"Total: ${total:F2}";
        }

        private void CargarVentas()
        {
            dgvVentas.DataSource = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Empleado)
                .OrderByDescending(v => v.VentaId)
                .Select(v => new
                {
                    v.VentaId,
                    v.Fecha,
                    Cliente = v.Cliente.NombreCompleto,
                    Empleado = v.Empleado.NombreCompleto,
                    v.Total
                })
                .ToList();
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem is not Producto producto) return;

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingresa una cantidad válida.");
                return;
            }

            int cantidadEnCarrito = _carrito
                .Where(x => x.ProductoId == producto.ProductoId)
                .Sum(x => x.Cantidad);

            if (cantidad + cantidadEnCarrito > producto.Stock)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {producto.Stock}.");
                return;
            }

            var existente = _carrito.FirstOrDefault(x => x.ProductoId == producto.ProductoId);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
                existente.Subtotal = existente.Cantidad * existente.PrecioUnitario;
            }
            else
            {
                _carrito.Add(new ItemCarrito
                {
                    ProductoId = producto.ProductoId,
                    Producto = producto.Nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = cantidad * producto.Precio
                });
            }

            txtCantidad.Clear();
            RefrescarCarrito();
        }

        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null || cmbEmpleado.SelectedValue == null)
            {
                MessageBox.Show("Selecciona cliente y empleado.");
                return;
            }

            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agrega al menos un producto a la venta.");
                return;
            }

            int clienteId = (int)cmbCliente.SelectedValue;
            int empleadoId = (int)cmbEmpleado.SelectedValue;

            var venta = new Venta
            {
                Fecha = DateTime.Now,
                ClienteId = clienteId,
                EmpleadoId = empleadoId,
                Total = _carrito.Sum(x => x.Subtotal)
            };

            foreach (var item in _carrito)
            {
                var productoDb = _context.Productos.Find(item.ProductoId);
                if (productoDb == null || productoDb.Stock < item.Cantidad)
                {
                    MessageBox.Show($"Stock insuficiente para {item.Producto}.");
                    return;
                }

                productoDb.Stock -= item.Cantidad;

                venta.DetallesVenta.Add(new DetalleVenta
                {
                    ProductoId = item.ProductoId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario,
                    Subtotal = item.Subtotal
                });
            }

            _context.Ventas.Add(venta);
            _context.SaveChanges();

            _carrito.Clear();
            RefrescarCarrito();
            CargarProductosCombo();
            CargarVentas();
            MessageBox.Show("Venta registrada y stock actualizado.");
        }
    }
}