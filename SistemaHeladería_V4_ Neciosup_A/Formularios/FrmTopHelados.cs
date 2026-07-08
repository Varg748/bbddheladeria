using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SistemaHeladería_V4__Neciosup_A.DataClases; 

namespace SistemaHeladería_V4__Neciosup_A.Formularios
{
    public partial class FrmTopHelados : Form
    {
        private DataClassesSPDataContext dc = new DataClassesSPDataContext();

        public FrmTopHelados()
        {
            InitializeComponent();
        }

        private void FrmTopHelados_Load(object sender, EventArgs e)
        {
            try
            {
                var topHelados = dc.SP_TopHeladosMasVendidos().ToList();

                dgvTop.DataSource = topHelados;

               
                dgvTop.Columns["Ingresos"].DefaultCellStyle.Format = "C2";

                dgvTop.Columns["Porcentaje"].DefaultCellStyle.Format = "0.00'%'";

                chartTop.Series["Ventas"].IsValueShownAsLabel = true;
                chartTop.Series["Ventas"].Points.Clear();

                foreach (var item in topHelados)
                {
                    double vendidos = Convert.ToDouble(item.Vendidos);

                    chartTop.Series["Ventas"].Points.AddXY(item.Helado, vendidos);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el Top de Helados: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
