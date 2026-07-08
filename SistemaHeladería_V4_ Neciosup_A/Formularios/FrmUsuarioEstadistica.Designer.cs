namespace SistemaHeladería_V4__Neciosup_A.Formularios
{
    partial class FrmUsuarioEstadistica
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.gbFiltros = new System.Windows.Forms.GroupBox();
            this.rbEstado = new System.Windows.Forms.RadioButton();
            this.rbNivel = new System.Windows.Forms.RadioButton();
            this.chartUsuarios = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.gbFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartUsuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(20, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(326, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "ESTADÍSTICAS DE USUARIOS";
            // 
            // gbFiltros
            // 
            this.gbFiltros.Controls.Add(this.rbEstado);
            this.gbFiltros.Controls.Add(this.rbNivel);
            this.gbFiltros.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbFiltros.Location = new System.Drawing.Point(25, 65);
            this.gbFiltros.Name = "gbFiltros";
            this.gbFiltros.Size = new System.Drawing.Size(540, 70);
            this.gbFiltros.TabIndex = 1;
            this.gbFiltros.TabStop = false;
            this.gbFiltros.Text = "Seleccione el Tipo de Gráfico";
            // 
            // rbEstado
            // 
            this.rbEstado.AutoSize = true;
            this.rbEstado.Location = new System.Drawing.Point(280, 30);
            this.rbEstado.Name = "rbEstado";
            this.rbEstado.Size = new System.Drawing.Size(203, 20);
            this.rbEstado.TabIndex = 1;
            this.rbEstado.Text = "Usuarios por Estado (A / I)";
            this.rbEstado.UseVisualStyleBackColor = true;
            this.rbEstado.CheckedChanged += new System.EventHandler(this.rbEstado_CheckedChanged);
            // 
            // rbNivel
            // 
            this.rbNivel.AutoSize = true;
            this.rbNivel.Checked = true;
            this.rbNivel.Location = new System.Drawing.Point(40, 30);
            this.rbNivel.Name = "rbNivel";
            this.rbNivel.Size = new System.Drawing.Size(182, 20);
            this.rbNivel.TabIndex = 0;
            this.rbNivel.TabStop = true;
            this.rbNivel.Text = "Usuarios por Nivel de Rol";
            this.rbNivel.UseVisualStyleBackColor = true;
            this.rbNivel.CheckedChanged += new System.EventHandler(this.rbNivel_CheckedChanged);
            // 
            // chartUsuarios
            // 
            chartArea1.Name = "ChartArea1";
            this.chartUsuarios.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartUsuarios.Legends.Add(legend1);
            this.chartUsuarios.Location = new System.Drawing.Point(25, 155);
            this.chartUsuarios.Name = "chartUsuarios";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Usuarios";
            this.chartUsuarios.Series.Add(series1);
            this.chartUsuarios.Size = new System.Drawing.Size(540, 300);
            this.chartUsuarios.TabIndex = 2;
            this.chartUsuarios.Text = "chart1";
            // 
            // FrmUsuarioEstadistica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(594, 481);
            this.Controls.Add(this.chartUsuarios);
            this.Controls.Add(this.gbFiltros);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmUsuarioEstadistica";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard Estadístico de Usuarios";
            this.Load += new System.EventHandler(this.FrmUsuarioEstadistica_Load);
            this.gbFiltros.ResumeLayout(false);
            this.gbFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox gbFiltros;
        private System.Windows.Forms.RadioButton rbEstado;
        private System.Windows.Forms.RadioButton rbNivel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartUsuarios;
    }
}