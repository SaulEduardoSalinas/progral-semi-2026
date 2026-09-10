namespace ModuloEstadisticaPOO
{
    partial class FrmModuloEstadistica
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblEtiqueta = new System.Windows.Forms.Label();
            this.txtValores = new System.Windows.Forms.TextBox();
            this.btnEjecutar = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.lstMedidas = new System.Windows.Forms.ListBox();
            this.SuspendLayout();

            this.lblEtiqueta.AutoSize = true;
            this.lblEtiqueta.Location = new System.Drawing.Point(22, 20);
            this.lblEtiqueta.Text = "Muestra de datos (separados por coma):";

            this.txtValores.Location = new System.Drawing.Point(22, 44);
            this.txtValores.Size = new System.Drawing.Size(336, 20);

            this.btnEjecutar.Location = new System.Drawing.Point(22, 74);
            this.btnEjecutar.Size = new System.Drawing.Size(162, 28);
            this.btnEjecutar.Text = "Procesar muestra";
            this.btnEjecutar.Click += new System.EventHandler(this.btnEjecutar_Click);

            this.btnReiniciar.Location = new System.Drawing.Point(196, 74);
            this.btnReiniciar.Size = new System.Drawing.Size(162, 28);
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);

            this.lstMedidas.Location = new System.Drawing.Point(22, 114);
            this.lstMedidas.Size = new System.Drawing.Size(336, 152);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 288);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblEtiqueta, this.txtValores, this.btnEjecutar, this.btnReiniciar, this.lstMedidas
            });
            this.Name = "FrmModuloEstadistica";
            this.Text = "Módulo de Estadística POO";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblEtiqueta;
        private System.Windows.Forms.TextBox txtValores;
        private System.Windows.Forms.Button btnEjecutar;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.ListBox lstMedidas;
    }
}
