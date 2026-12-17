using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace TiendaRopa.Forms
{
    partial class FrmMenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnProductos;
        private Button btnClientes;
        private Button btnEmpleados;
        private Button btnVentas;
        private Button btnReporteVentas;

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
            btnProductos = new Button();
            btnClientes = new Button();
            btnEmpleados = new Button();
            btnVentas = new Button();
            btnReporteVentas = new Button();

            var lblTitulo = new Label
            {
                Text = "Tienda de Ropa - Sistema de Ventas",
                Location = new Point(30, 20),
                Size = new Size(280, 28)
            };

            btnProductos.Text = "Productos";
            btnProductos.Location = new Point(30, 65);
            btnProductos.Size = new Size(260, 38);
            btnProductos.Click += btnProductos_Click;

            btnClientes.Text = "Clientes";
            btnClientes.Location = new Point(30, 113);
            btnClientes.Size = new Size(260, 38);
            btnClientes.Click += btnClientes_Click;

            btnEmpleados.Text = "Empleados";
            btnEmpleados.Location = new Point(30, 161);
            btnEmpleados.Size = new Size(260, 38);
            btnEmpleados.Click += btnEmpleados_Click;

            btnVentas.Text = "Registrar Venta";
            btnVentas.Location = new Point(30, 209);
            btnVentas.Size = new Size(260, 38);
            btnVentas.Click += btnVentas_Click;

            btnReporteVentas.Text = "Reporte Mensual de Ventas";
            btnReporteVentas.Location = new Point(30, 257);
            btnReporteVentas.Size = new Size(260, 38);
            btnReporteVentas.Click += btnReporteVentas_Click;

            ClientSize = new Size(320, 325);
            Text = "Menú Principal";
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(lblTitulo);
            Controls.Add(btnProductos);
            Controls.Add(btnClientes);
            Controls.Add(btnEmpleados);
            Controls.Add(btnVentas);
            Controls.Add(btnReporteVentas);
        }
    }
}