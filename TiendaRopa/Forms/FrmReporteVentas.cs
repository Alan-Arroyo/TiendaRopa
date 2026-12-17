using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using TiendaRopa.Data;

namespace TiendaRopa.Forms
{
    public partial class FrmReporteVentas : Form
    {
        private readonly TiendaRopaContext _context = new TiendaRopaContext();

        private class OpcionMes
        {
            public int Numero { get; set; }
            public string Nombre { get; set; } = string.Empty;
        }

        public FrmReporteVentas()
        {
            InitializeComponent();
            CargarFiltros();
            ConsultarReporte();
        }

        private void CargarFiltros()
        {
            var cultura = new CultureInfo("es-ES");
            var meses = Enumerable.Range(1, 12)
                .Select(m => new OpcionMes
                {
                    Numero = m,
                    Nombre = cultura.DateTimeFormat.GetMonthName(m)
                })
                .ToList();

            cmbMes.DataSource = meses;
            cmbMes.DisplayMember = "Nombre";
            cmbMes.ValueMember = "Numero";
            cmbMes.SelectedValue = DateTime.Now.Month;
            numAnio.Value = DateTime.Now.Year;
        }

        private void ConsultarReporte()
        {
            if (cmbMes.SelectedValue == null) return;

            int mes = (int)cmbMes.SelectedValue;
            int anio = (int)numAnio.Value;

            var ventasFiltradas = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Empleado)
                .Where(v => v.Fecha.Month == mes && v.Fecha.Year == anio)
                .OrderByDescending(v => v.Fecha)
                .Select(v => new
                {
                    v.VentaId,
                    v.Fecha,
                    Cliente = v.Cliente.NombreCompleto,
                    Empleado = v.Empleado.NombreCompleto,
                    v.Total
                })
                .ToList();

            dgvReporte.DataSource = ventasFiltradas;
            lblCantidadVentas.Text = $"Ventas: {ventasFiltradas.Count}";
            decimal totalMes = ventasFiltradas.Sum(v => v.Total);
            lblTotalMes.Text = $"Total del mes: ${totalMes:F2}";
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            ConsultarReporte();
        }
    }
}