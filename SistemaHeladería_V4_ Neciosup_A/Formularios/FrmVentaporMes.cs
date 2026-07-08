using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SistemaHeladería_V4__Neciosup_A.DataClases;

namespace SistemaHeladería_V4__Neciosup_A.Formularios
{
    public partial class FrmVentaporMes : Form
    {
        private DataClassesSPDataContext dc = new DataClassesSPDataContext();

        public FrmVentaporMes()
        {
            InitializeComponent();
        }

        private void FrmVentaporMes_Load(object sender, EventArgs e)
        {
            try
            {
                var datosMeses = dc.SP_VentasPorMes().ToList();

                if (datosMeses.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros de pedidos para los meses evaluados.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dgvVentas.DataSource = datosMeses;

                dgvVentas.Columns["NumeroMes"].Visible = false;
                dgvVentas.Columns["TotalPedidos"].HeaderText = "Cantidad de Pedidos";

                var maxRegistro = datosMeses.OrderByDescending(x => x.TotalPedidos).First();
                var minRegistro = datosMeses.OrderBy(x => x.TotalPedidos).First();

                lblMasActivo.Text = $"Mes Más Activo: {maxRegistro.Mes} ({maxRegistro.TotalPedidos} pedidos)";
                lblMenosActivo.Text = $"Mes Menos Activo: {minRegistro.Mes} ({minRegistro.TotalPedidos} pedidos)";

                chartVentas.Series["Pedidos"].ChartType = SeriesChartType.Column;
                chartVentas.Series["Pedidos"].IsValueShownAsLabel = true; 
                chartVentas.Series["Pedidos"].Points.Clear();

                foreach (var item in datosMeses)
                {
                    chartVentas.Series["Pedidos"].Points.AddXY(item.Mes, item.TotalPedidos);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al procesar las estadísticas mensuales: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
