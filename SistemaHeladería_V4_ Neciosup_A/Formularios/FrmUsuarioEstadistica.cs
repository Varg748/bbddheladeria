using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SistemaHeladería_V4__Neciosup_A.DataClases; // Ajusta según tu namespace

namespace SistemaHeladería_V4__Neciosup_A.Formularios
{
    public partial class FrmUsuarioEstadistica : Form
    {
        // Instanciamos el contexto de los Procedimientos Almacenados
        private DataClassesSPDataContext dc = new DataClassesSPDataContext();

        public FrmUsuarioEstadistica()
        {
            InitializeComponent();
        }

        // Se ejecuta al cargar la ventana por primera vez
        private void FrmUsuarioEstadistica_Load(object sender, EventArgs e)
        {
            // Configuramos el diseño inicial del gráfico
            chartUsuarios.Series["Usuarios"].ChartType = SeriesChartType.Column; // Tipo Barras/Columnas
            chartUsuarios.Series["Usuarios"].IsValueShownAsLabel = true; // Muestra el número sobre la barra

            // Cargamos la primera estadística por defecto
            CargarGraficoNivel();
        }

        // Método para procesar y cargar la estadística de Niveles
        private void CargarGraficoNivel()
        {
            try
            {
                // Limpiamos los datos anteriores del gráfico
                chartUsuarios.Series["Usuarios"].Points.Clear();
                chartUsuarios.Titles.Clear();
                chartUsuarios.Titles.Add("Distribución de Usuarios por Rol de Acceso");

                // Llamamos al SP correspondiente de tu archivo .dbml
                var datos = dc.SP_Estadistica_UsuariosPorNivel().ToList();

                // Recorremos los registros devueltos por SQL Server y los añadimos al gráfico
                foreach (var registro in datos)
                {
                    chartUsuarios.Series["Usuarios"].Points.AddXY(registro.Categoria, registro.Cantidad);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar estadísticas de nivel: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para procesar y cargar la estadística de Estados
        private void CargarGraficoEstado()
        {
            try
            {
                chartUsuarios.Series["Usuarios"].Points.Clear();
                chartUsuarios.Titles.Clear();
                chartUsuarios.Titles.Add("Estado Actual de los Usuarios del Sistema");

                // Llamamos al segundo SP de tu archivo .dbml
                var datos = dc.SP_Estadistica_UsuariosPorEstado().ToList();

                foreach (var registro in datos)
                {
                    chartUsuarios.Series["Usuarios"].Points.AddXY(registro.Categoria, registro.Cantidad);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar estadísticas de estado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento que se dispara al cambiar el RadioButton de Nivel
        private void rbNivel_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNivel.Checked)
            {
                CargarGraficoNivel();
            }
        }

        // Evento que se dispara al cambiar el RadioButton de Estado
        private void rbEstado_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEstado.Checked)
            {
                CargarGraficoEstado();
            }
        }
    }
}