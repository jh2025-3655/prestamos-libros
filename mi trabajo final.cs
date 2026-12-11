using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Regristro_de_calificaciones
{
    public partial class frmPrestamos : Form
    {
        private const decimal MORA_POR_DIA = 25m;
        private decimal moraAcumulada = 0m;   // acumulador
        private bool prestamoActivo = false;
        private DateTime fechaLimite;

        public frmPrestamos()
        {
            InitializeComponent();
        }

        private void frmPrestamos_Load(object sender, EventArgs e)
        {
            dtpPrestamo.Value = DateTime.Today;
            dtpDevolucion.Value = DateTime.Today;
            lblFechaLimite.Text = "Fecha límite: --/--/----";
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valido = true;

            string estudiante = txtEstudiante.Text.Trim();
            if (string.IsNullOrWhiteSpace(estudiante) ||
                !Regex.IsMatch(estudiante, @"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü ]+$"))
            {
                errorProvider1.SetError(txtEstudiante, "No puede estar vacío ni tener números o símbolos.");
                valido = false;
            }

            if (!Regex.IsMatch(txtCodigo.Text.Trim(), @"^\d{4}$"))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener 4 dígitos.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                errorProvider1.SetError(txtTitulo, "El título no puede estar vacío.");
                valido = false;
            }

            int dias;
            if (!int.TryParse(txtDias.Text.Trim(), out dias) || dias < 1 || dias > 15)
            {
                errorProvider1.SetError(txtDias, "Debe ser un entero entre 1 y 15.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            fechaLimite = dtpPrestamo.Value.Date.AddDays(dias);
            lblFechaLimite.Text = "Fecha límite: " + fechaLimite.ToString("dd/MM/yyyy");

            prestamoActivo = true;
            BloquearCampos(true);
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (!prestamoActivo)
            {
                MessageBox.Show("No hay un préstamo registrado para devolver.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            errorProvider1.SetError(dtpDevolucion, "");
            DateTime fechaDevolucion = dtpDevolucion.Value.Date;
            if (fechaDevolucion < dtpPrestamo.Value.Date)
            {
                errorProvider1.SetError(dtpDevolucion, "No puede ser anterior a la fecha del préstamo.");
                MessageBox.Show("Hay campos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("¿Desea confirmar la devolución del libro?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int diasRetraso = (fechaDevolucion - fechaLimite).Days;
            if (diasRetraso < 0) diasRetraso = 0;
            decimal mora = diasRetraso * MORA_POR_DIA;
            moraAcumulada += mora;

            lblResultado.Text = "Retraso: " + diasRetraso + " días   Mora: RD$ " + Formato(mora);
            lblTotalMora.Text = "Total mora cobrada: RD$ " + Formato(moraAcumulada);

            if (diasRetraso > 0)
                MessageBox.Show("El libro se entregó con retraso.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

            MessageBox.Show("Días de retraso: " + diasRetraso +
                            "\nMora a pagar: RD$ " + Formato(mora) +
                            "\nTotal mora cobrada: RD$ " + Formato(moraAcumulada),
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            prestamoActivo = false;
            BloquearCampos(false);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir de la aplicación?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

        private void BloquearCampos(bool bloquear)
        {
            txtEstudiante.ReadOnly = bloquear;
            txtCodigo.ReadOnly = bloquear;
            txtTitulo.ReadOnly = bloquear;
            txtDias.ReadOnly = bloquear;
            dtpPrestamo.Enabled = !bloquear;
            btnPrestar.Enabled = !bloquear;
        }

        private string Formato(decimal valor)
        {
            return valor.ToString("0.00", CultureInfo.InvariantCulture);
        }

        private void dtpPrestamo_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}