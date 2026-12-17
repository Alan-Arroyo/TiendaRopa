using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace TiendaRopa.Forms
{
    partial class FrmReporteVentas
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbMes;
        private NumericUpDown numAnio;
        private Button btnConsultar;
        private DataGridView dgvReporte;
        private Label lblCantidadVentas;
        private Label lblTotalMes;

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
            cmbMes = new ComboBox();
            numAnio = new NumericUpDown();
            btnConsultar = new Button();
            dgvReporte = new DataGridView();
            lblCantidadVentas = new Label();
            lblTotalMes = new Label();

            var lblMes = new Label { Text = "Mes", Location = new Point(20, 22), Size = new Size(45, 23) };
            cmbMes.Location = new Point(70, 20);
            cmbMes.Size = new Size(140, 23);
            cmbMes.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblAnio = new Label { Text = "Año", Location = new Point(230, 22), Size = new Size(45, 23) };
            numAnio.Location = new Point(280, 20);
            numAnio.Size = new Size(90, 23);
            numAnio.Minimum = 2000;
            numAnio.Maximum = 2100;

            btnConsultar.Text = "Consultar";
            btnConsultar.Location = new Point(390, 18);
            btnConsultar.Size = new Size(110, 28);
            btnConsultar.Click += btnConsultar_Click;

            dgvReporte.Location = new Point(20, 60);
            dgvReporte.Size = new Size(780, 290);
            dgvReporte.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReporte.ReadOnly = true;
            dgvReporte.AllowUserToAddRows = false;

            lblCantidadVentas.Text = "Ventas: 0";
            lblCantidadVentas.Location = new Point(20, 365);
            lblCantidadVentas.Size = new Size(180, 25);

            lblTotalMes.Text = "Total del mes: $0.00";
            lblTotalMes.Location = new Point(580, 365);
            lblTotalMes.Size = new Size(220, 25);

            ClientSize = new Size(820, 405);
            Text = "Reporte Mensual de Ventas";
            Controls.Add(lblMes);
            Controls.Add(cmbMes);
            Controls.Add(lblAnio);
            Controls.Add(numAnio);
            Controls.Add(btnConsultar);
            Controls.Add(dgvReporte);
            Controls.Add(lblCantidadVentas);
            Controls.Add(lblTotalMes);
        }
    }
}