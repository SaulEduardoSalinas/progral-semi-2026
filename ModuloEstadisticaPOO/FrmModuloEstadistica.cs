using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ModuloEstadisticaPOO
{
    public partial class FrmModuloEstadistica : Form
    {
        private readonly EstadisticaService _servicio = new EstadisticaService();

        public FrmModuloEstadistica()
        {
            InitializeComponent();
        }

        private void btnEjecutar_Click(object sender, EventArgs e)
        {
            try
            {
                double[] muestra = txtValores.Text
                    .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(v => double.Parse(v.Trim(), CultureInfo.InvariantCulture))
                    .ToArray();

                if (muestra.Length == 0)
                {
                    MessageBox.Show("Ingresa los valores numéricos separados por coma.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                lstMedidas.Items.Clear();
                lstMedidas.Items.Add($"Promedio (Media): {_servicio.MediaAritmetica(muestra):N4}");
                lstMedidas.Items.Add($"Varianza: {_servicio.VarianzaPoblacional(muestra):N4}");
                lstMedidas.Items.Add($"Desviación estándar: {_servicio.DesviacionEstandar(muestra):N4}");
                lstMedidas.Items.Add($"Media armónica: {_servicio.MediaArmonica(muestra):N4}");
            }
            catch (FormatException)
            {
                MessageBox.Show("Uno de los valores ingresados no es un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            txtValores.Clear();
            lstMedidas.Items.Clear();
            txtValores.Focus();
        }
    }
}
