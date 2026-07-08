using SistemaHeladería_V4__Neciosup_A.Classes;
using SistemaHeladería_V4__Neciosup_A.DataClases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaHeladería_V4__Neciosup_A.Formularios
{
    public partial class FrmCategorias : Form
    {
        private int idSeleccionado = 0;

        private ClsCategoria cat = new ClsCategoria();

        public FrmCategorias()
        {
            InitializeComponent();
        }

       

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            dgvListar.AutoGenerateColumns = false;
            dgvListar.Columns["ColId"].DataPropertyName = "id_categ";
            dgvListar.Columns["ColNombre"].DataPropertyName = "nombre";
            dgvListar.Columns["ColDescripcion"].DataPropertyName = "descripcion";
            dgvListar.Columns["ColEstado"].DataPropertyName = "Estado";

            Listar();
            CargarCB(comboBox1);
            DesactivarCampos();
            textBox1.Enabled = false;
            ActivarBotones(true, false, false, false, true);
        }

        public void ActivarBotones(bool n, bool g, bool m, bool e, bool c)
        {
            btnNuevo.Enabled = n;
            btnGrabar.Enabled = g;
            btnModificar.Enabled = m;
            btnEliminar.Enabled = e;
            btnCancelar.Enabled = c;
        }

        public void ActivarCampos()
        {
            textBox2.Enabled = true;
            textBox3.Enabled = true;
            comboBox1.Enabled = true;
        }

        public void DesactivarCampos()
        {
            textBox2.Enabled = false;
            textBox3.Enabled = false;
            comboBox1.Enabled = false;
        }

        public void Limpiar()
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            idSeleccionado = 0;
            comboBox1.SelectedIndex = -1;
        }

        public void CargarCB(ComboBox a)
        {
            a.Items.Clear();
            var estado = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("A", "Activo"),
                new KeyValuePair<string, string>("I", "Inactivo")
            };
            a.DataSource = estado;
            a.DisplayMember = "Value";
            a.ValueMember = "Key";
            a.SelectedIndex = -1;
        }

        private void Listar()
        {
            cat.Listar3(dgvListar);
        }

       

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            ActivarCampos();
            Limpiar();
            ActivarBotones(false, true, false, false, true); 
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            DesactivarCampos();
            ActivarBotones(true, false, false, false, true); 
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(textBox2.Text))
    {
                MessageBox.Show("El nombre no puede estar vacío", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Categoria obj = new Categoria();
            obj.nombre = textBox2.Text.Trim();
            obj.descripcion = textBox3.Text.Trim();

            if (comboBox1.SelectedValue != null)
            {
                obj.estado = Convert.ToChar(comboBox1.SelectedValue.ToString());
            }
            else
            {
                MessageBox.Show("Debe seleccionar un estado", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cat.Agregar(obj);

            MessageBox.Show("Registro Agregado Correctamente", "Sistema Heladería", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Limpiar();
            Listar();
            DesactivarCampos();
            ActivarBotones(true, false, false, false, true);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado != 0)
            {
                Categoria obj = new Categoria();

                obj.id_categ = idSeleccionado;
                obj.nombre = textBox2.Text.Trim();
                obj.descripcion = textBox3.Text.Trim();

                if (comboBox1.SelectedValue != null)
                {
                    obj.estado = Convert.ToChar(comboBox1.SelectedValue.ToString());
                }
                else
                {
                    MessageBox.Show("Debe seleccionar un estado", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                cat.Actualizar(obj);

                MessageBox.Show("Registro Modificado Correctamente", "Sistema Heladería", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listar();
                Limpiar();
                DesactivarCampos();
                ActivarBotones(true, false, false, false, true);
            }
            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado != 0)
            {
                if (MessageBox.Show("¿Quieres Borrar esto?", "Sistema Heladería", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    cat.Eliminar(idSeleccionado);

                    Limpiar();
                    Listar();
                    DesactivarCampos();
                    ActivarBotones(true, false, false, false, true);
                    MessageBox.Show("Registro Eliminado con Éxito", "Sistema Heladería", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

      

        private void dgvListar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvListar.Rows[e.RowIndex];

                idSeleccionado = int.Parse(row.Cells["ColId"].Value.ToString());
                textBox1.Text = idSeleccionado.ToString();
                textBox2.Text = row.Cells["ColNombre"].Value.ToString();

                if (row.Cells["ColDescripcion"].Value != null)
                {
                    textBox3.Text = row.Cells["ColDescripcion"].Value.ToString();
                }

                string estadoTexto = row.Cells["ColEstado"].Value.ToString();
                comboBox1.SelectedValue = estadoTexto == "Activo" ? "A" : "I";

                cat.Obtener(idSeleccionado);

                ActivarCampos();
                ActivarBotones(false, false, true, true, true);
            }
        }

    
        private void btnPrimero_Click(object sender, EventArgs e)
        {
            if (dgvListar.Rows.Count > 0)
            {
                dgvListar.CurrentCell = dgvListar.Rows[0].Cells[0];
                MostrarRegistroSeleccionado();
                MessageBox.Show("Esta seleccionado", " Sistema Heladeria", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }
        private void btnAnterior_Click(object sender, EventArgs e) 
        {
            if (dgvListar.CurrentRow != null && dgvListar.CurrentRow.Index > 0)
            {
                int IndiceAnterior = dgvListar.CurrentRow.Index - 1;
                dgvListar.CurrentCell = dgvListar.Rows[IndiceAnterior].Cells[0];

                MostrarRegistroSeleccionado();
                MessageBox.Show("Registro");
            }

            else
            {
                MessageBox.Show("No hay registro");
            }
        }
        
        
        private void btnSiguiente_Click(object sender, EventArgs e) 
        {
            if (dgvListar.CurrentRow != null && dgvListar.CurrentRow.Index > -1)
            {
                int IndiceSiguiente = dgvListar.CurrentRow.Index +1;
                dgvListar.CurrentCell = dgvListar.Rows[IndiceSiguiente].Cells[0];

                MostrarRegistroSeleccionado();
                MessageBox.Show("Registro");
            }

            else
            {
                MessageBox.Show("Ultimo registro");
            }
        }
        private void btnUltimo_Click(object sender, EventArgs e) 
        {

            int IndiceUltimo = dgvListar.Rows.Count - 1;

            if (dgvListar.Rows.Count > 0)
            {
                dgvListar.CurrentCell = dgvListar.Rows[IndiceUltimo].Cells[0];

                MostrarRegistroSeleccionado();
                MessageBox.Show(" Ultimo Registro");
            }
        }

        private void MostrarRegistroSeleccionado()
        {
            if ( dgvListar.CurrentRow !=null)
            {
                DataGridViewRow filaSeleccionada = dgvListar.CurrentRow;
                textBox1.Text = filaSeleccionada.Cells["ColId"].Value.ToString();
                textBox2.Text = filaSeleccionada.Cells["ColNombre"].Value.ToString();
               if ( filaSeleccionada.Cells["ColDescripcion"].Value != null)
                {
                    textBox3.Text = filaSeleccionada.Cells["ColDescripcion"].Value.ToString();

                }
                comboBox1.Text = filaSeleccionada.Cells["ColEstado"].Value.ToString();
            }
        }
    }

}
