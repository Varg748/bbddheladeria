namespace SistemaHeladería_V4__Neciosup_A.Formularios
{
    partial class FrmVentaporMes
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.chartVentas = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.lblMasActivo = new System.Windows.Forms.Label();
            this.lblMenosActivo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartVentas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(27, 25);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(390, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "REPORTE DE VENTAS (ENERO - MAYO)";
            // 
            // chartVentas
            // 
            chartArea3.Name = "ChartArea1";
            this.chartVentas.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartVentas.Legends.Add(legend3);
            this.chartVentas.Location = new System.Drawing.Point(453, 86);
            this.chartVentas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chartVentas.Name = "chartVentas";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Pedidos";
            this.chartVentas.Series.Add(series3);
            this.chartVentas.Size = new System.Drawing.Size(560, 345);
            this.chartVentas.TabIndex = 1;
            this.chartVentas.Text = "chart1";
            // 
            // dgvVentas
            // 
            this.dgvVentas.AllowUserToAddRows = false;
            this.dgvVentas.AllowUserToDeleteRows = false;
            this.dgvVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVentas.Location = new System.Drawing.Point(33, 86);
            this.dgvVentas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvVentas.Name = "dgvVentas";
            this.dgvVentas.ReadOnly = true;
            this.dgvVentas.RowHeadersWidth = 51;
            this.dgvVentas.Size = new System.Drawing.Size(387, 222);
            this.dgvVentas.TabIndex = 2;
            // 
            // lblMasActivo
            // 
            this.lblMasActivo.AutoSize = true;
            this.lblMasActivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMasActivo.ForeColor = System.Drawing.Color.Black;
            this.lblMasActivo.Location = new System.Drawing.Point(33, 338);
            this.lblMasActivo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMasActivo.Name = "lblMasActivo";
            this.lblMasActivo.Size = new System.Drawing.Size(145, 22);
            this.lblMasActivo.TabIndex = 3;
            this.lblMasActivo.Text = "Mes Más Activo: ";
            // 
            // lblMenosActivo
            // 
            this.lblMenosActivo.AutoSize = true;
            this.lblMenosActivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenosActivo.ForeColor = System.Drawing.Color.Black;
            this.lblMenosActivo.Location = new System.Drawing.Point(33, 388);
            this.lblMenosActivo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMenosActivo.Name = "lblMenosActivo";
            this.lblMenosActivo.Size = new System.Drawing.Size(165, 22);
            this.lblMenosActivo.TabIndex = 4;
            this.lblMenosActivo.Text = "Mes Menos Activo: ";
            // 
            // FrmVentaporMes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1053, 468);
            this.Controls.Add(this.lblMenosActivo);
            this.Controls.Add(this.lblMasActivo);
            this.Controls.Add(this.dgvVentas);
            this.Controls.Add(this.chartVentas);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "FrmVentaporMes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Estadística Mensual de Ventas";
            this.Load += new System.EventHandler(this.FrmVentaporMes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartVentas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartVentas;
        private System.Windows.Forms.DataGridView dgvVentas;
        private System.Windows.Forms.Label lblMasActivo;
        private System.Windows.Forms.Label lblMenosActivo;
    }
}