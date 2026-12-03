using System;
using System.Windows.Forms;

namespace FitZonaInscripcion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void rbBasico_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked)
            {
                grpServicios.Enabled = true;
            }
            else
            {
                grpServicios.Enabled = false;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validar que el nombre no esté vacío
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Por favor ingrese el nombre completo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            // Validar que el teléfono no esté vacío
            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Por favor ingrese el teléfono.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            // Validar que se haya seleccionado un plan
            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Por favor seleccione un plan.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que se haya seleccionado una forma de pago
            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Por favor seleccione una forma de pago.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Calcular precio del plan
            double plan = 0;
            if (rbBasico.Checked)
            {
                plan = 1200;
            }
            else if (rbEstandar.Checked)
            {
                plan = 1800;
            }
            else if (rbPremium.Checked)
            {
                plan = 2500;
            }

            // Calcular servicios adicionales
            double servicios = 0;
            if (chkEntrenador.Checked)
            {
                servicios = servicios + 1000;
            }
            if (chkCasillero.Checked)
            {
                servicios = servicios + 300;
            }
            if (chkSpinning.Checked)
            {
                servicios = servicios + 500;
            }

            // Calcular subtotal
            double subtotal = plan + servicios;

            // Calcular descuento o recargo según la forma de pago
            double descuento = 0;
            double recargo = 0;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03;
            }

            // Calcular total a pagar
            double total = subtotal - descuento + recargo;

            // Mostrar los resultados en los labels con dos decimales
            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "RD$ " + recargo.ToString("N2");
            lblTotal.Text = "RD$ " + total.ToString("N2");

            // Mostrar el panel de resumen
            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtTelefono.Text = "";
            nudEdad.Value = 14;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;
            grpServicios.Enabled = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult opcion = MessageBox.Show("¿Está seguro de que desea salir?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (opcion == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
