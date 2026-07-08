using System;
using System.Windows.Forms;
using SistemaHeladería_V4__Neciosup_A.Classes;

namespace SistemaHeladería_V4__Neciosup_A.Formularios
{
    public partial class FrmConsultaCategoria : Form
    {
        
        private ClsCategoria cat = new ClsCategoria();

        public FrmConsultaCategoria()
        {
            InitializeComponent();
        }

        
        private void FrmConsultaCategoria_Load(object sender, EventArgs e)
        {
            
            cat.Listar3(dgvResultados);
        }

        
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            
            cat.Buscar(dgvResultados, txtBuscar.Text.Trim());
        }
    }
}