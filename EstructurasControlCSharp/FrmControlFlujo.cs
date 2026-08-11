using System;
using System.Windows.Forms;

namespace EstructurasControlCSharp
{
    public partial class FrmControlFlujo : Form
    {
        public FrmControlFlujo()
        {
            InitializeComponent();
        }

        private void FrmControlFlujo_Load(object sender, EventArgs e)
        {
            cmbBucle.Items.AddRange(new object[] { "Ciclo for", "Ciclo while", "Ciclo do-while" });
            cmbBucle.SelectedIndex = 0;
        }

        private void btnVerificarEdad_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtEdadPersona.Text, out int edad) || edad < 0 || edad > 120)
            {
                MessageBox.Show("Introduce una edad válida entre 0 y 120.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string rango;
            if (edad < 13) rango = "Niñez";
            else if (edad < 18) rango = "Juventud temprana";
            else if (edad < 65) rango = "Adulto";
            else rango = "Adulto mayor";

            string condicion = edad >= 18 ? "Acceso permitido (mayor de edad)" : "Acceso restringido (menor de edad)";
            lblEstadoEdad.Text = $"{rango} — {condicion}";
        }

        private void btnEjecutarBucle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtFactor.Text, out int factor))
            {
                MessageBox.Show("Introduce un número entero para la tabla.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstSalidaBucle.Items.Clear();
            switch (cmbBucle.SelectedIndex)
            {
                case 0:
                    for (int idx = 1; idx <= 10; idx++)
                        lstSalidaBucle.Items.Add($"(for) {factor} x {idx} = {factor * idx}");
                    break;
                case 1:
                    int w = 1;
                    while (w <= 10)
                    {
                        lstSalidaBucle.Items.Add($"(while) {factor} x {w} = {factor * w}");
                        w++;
                    }
                    break;
                case 2:
                    int d = 1;
                    do
                    {
                        lstSalidaBucle.Items.Add($"(do-while) {factor} x {d} = {factor * d}");
                        d++;
                    } while (d <= 10);
                    break;
            }
        }
    }
}
