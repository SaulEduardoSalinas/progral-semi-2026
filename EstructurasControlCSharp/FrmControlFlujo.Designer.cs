namespace EstructurasControlCSharp
{
    partial class FrmControlFlujo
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
            this.lblEdadPersona = new System.Windows.Forms.Label();
            this.txtEdadPersona = new System.Windows.Forms.TextBox();
            this.btnVerificarEdad = new System.Windows.Forms.Button();
            this.lblEstadoEdad = new System.Windows.Forms.Label();
            this.lblFactor = new System.Windows.Forms.Label();
            this.txtFactor = new System.Windows.Forms.TextBox();
            this.cmbBucle = new System.Windows.Forms.ComboBox();
            this.btnEjecutarBucle = new System.Windows.Forms.Button();
            this.lstSalidaBucle = new System.Windows.Forms.ListBox();
            this.SuspendLayout();

            this.lblEdadPersona.AutoSize = true;
            this.lblEdadPersona.Location = new System.Drawing.Point(22, 22);
            this.lblEdadPersona.Text = "Edad:";

            this.txtEdadPersona.Location = new System.Drawing.Point(85, 19);
            this.txtEdadPersona.Size = new System.Drawing.Size(90, 20);

            this.btnVerificarEdad.Location = new System.Drawing.Point(190, 17);
            this.btnVerificarEdad.Size = new System.Drawing.Size(160, 25);
            this.btnVerificarEdad.Text = "Verificar (if / ternario)";
            this.btnVerificarEdad.Click += new System.EventHandler(this.btnVerificarEdad_Click);

            this.lblEstadoEdad.AutoSize = true;
            this.lblEstadoEdad.Location = new System.Drawing.Point(22, 54);
            this.lblEstadoEdad.Text = "Resultado: -";

            this.lblFactor.AutoSize = true;
            this.lblFactor.Location = new System.Drawing.Point(22, 92);
            this.lblFactor.Text = "Número:";

            this.txtFactor.Location = new System.Drawing.Point(85, 89);
            this.txtFactor.Size = new System.Drawing.Size(65, 20);

            this.cmbBucle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBucle.Location = new System.Drawing.Point(160, 89);
            this.cmbBucle.Size = new System.Drawing.Size(105, 21);

            this.btnEjecutarBucle.Location = new System.Drawing.Point(272, 87);
            this.btnEjecutarBucle.Size = new System.Drawing.Size(78, 25);
            this.btnEjecutarBucle.Text = "Mostrar";
            this.btnEjecutarBucle.Click += new System.EventHandler(this.btnEjecutarBucle_Click);

            this.lstSalidaBucle.Location = new System.Drawing.Point(22, 126);
            this.lstSalidaBucle.Size = new System.Drawing.Size(328, 200);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(374, 348);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblEdadPersona, this.txtEdadPersona, this.btnVerificarEdad, this.lblEstadoEdad,
                this.lblFactor, this.txtFactor, this.cmbBucle, this.btnEjecutarBucle, this.lstSalidaBucle
            });
            this.Name = "FrmControlFlujo";
            this.Text = "Estructuras de Control en C#";
            this.Load += new System.EventHandler(this.FrmControlFlujo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblEdadPersona;
        private System.Windows.Forms.TextBox txtEdadPersona;
        private System.Windows.Forms.Button btnVerificarEdad;
        private System.Windows.Forms.Label lblEstadoEdad;
        private System.Windows.Forms.Label lblFactor;
        private System.Windows.Forms.TextBox txtFactor;
        private System.Windows.Forms.ComboBox cmbBucle;
        private System.Windows.Forms.Button btnEjecutarBucle;
        private System.Windows.Forms.ListBox lstSalidaBucle;
    }
}
