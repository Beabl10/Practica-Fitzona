namespace FitZonaInscripcion
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.NumericUpDown nudEdad;
        private System.Windows.Forms.GroupBox grpPlan;
        private System.Windows.Forms.RadioButton rbBasico;
        private System.Windows.Forms.RadioButton rbEstandar;
        private System.Windows.Forms.RadioButton rbPremium;
        private System.Windows.Forms.GroupBox grpServicios;
        private System.Windows.Forms.CheckBox chkEntrenador;
        private System.Windows.Forms.CheckBox chkCasillero;
        private System.Windows.Forms.CheckBox chkSpinning;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.RadioButton rbEfectivo;
        private System.Windows.Forms.RadioButton rbTarjeta;
        private System.Windows.Forms.RadioButton rbTransferencia;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblSubtotalTexto;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDescuentoTexto;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblRecargoTexto;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblTotalTexto;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlEncabezado = new System.Windows.Forms.Panel();
            lblSubtitulo = new System.Windows.Forms.Label();
            lblTitulo = new System.Windows.Forms.Label();
            grpCliente = new System.Windows.Forms.GroupBox();
            nudEdad = new System.Windows.Forms.NumericUpDown();
            lblEdad = new System.Windows.Forms.Label();
            txtTelefono = new System.Windows.Forms.TextBox();
            lblTelefono = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblNombre = new System.Windows.Forms.Label();
            grpPlan = new System.Windows.Forms.GroupBox();
            rbPremium = new System.Windows.Forms.RadioButton();
            rbEstandar = new System.Windows.Forms.RadioButton();
            rbBasico = new System.Windows.Forms.RadioButton();
            grpServicios = new System.Windows.Forms.GroupBox();
            chkSpinning = new System.Windows.Forms.CheckBox();
            chkCasillero = new System.Windows.Forms.CheckBox();
            chkEntrenador = new System.Windows.Forms.CheckBox();
            grpPago = new System.Windows.Forms.GroupBox();
            rbTransferencia = new System.Windows.Forms.RadioButton();
            rbTarjeta = new System.Windows.Forms.RadioButton();
            rbEfectivo = new System.Windows.Forms.RadioButton();
            pnlResumen = new System.Windows.Forms.Panel();
            lblTotal = new System.Windows.Forms.Label();
            lblTotalTexto = new System.Windows.Forms.Label();
            lblRecargo = new System.Windows.Forms.Label();
            lblRecargoTexto = new System.Windows.Forms.Label();
            lblDescuento = new System.Windows.Forms.Label();
            lblDescuentoTexto = new System.Windows.Forms.Label();
            lblSubtotal = new System.Windows.Forms.Label();
            lblSubtotalTexto = new System.Windows.Forms.Label();
            pnlBotones = new System.Windows.Forms.Panel();
            btnSalir = new System.Windows.Forms.Button();
            btnLimpiar = new System.Windows.Forms.Button();
            btnCalcular = new System.Windows.Forms.Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpServicios.SuspendLayout();
            grpPago.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(255, 192, 192);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new System.Drawing.Point(15, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new System.Drawing.Size(640, 70);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            lblSubtitulo.ForeColor = System.Drawing.Color.IndianRed;
            lblSubtitulo.Location = new System.Drawing.Point(215, 42);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new System.Drawing.Size(208, 17);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Formulario de inscripción mensual";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.IndianRed;
            lblTitulo.Location = new System.Drawing.Point(218, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(219, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GIMNASIO FITZONA";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Controls.Add(lblEdad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Location = new System.Drawing.Point(15, 92);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new System.Drawing.Size(640, 87);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // nudEdad
            // 
            nudEdad.Location = new System.Drawing.Point(450, 57);
            nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new System.Drawing.Size(80, 23);
            nudEdad.TabIndex = 5;
            nudEdad.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new System.Drawing.Point(400, 60);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new System.Drawing.Size(36, 15);
            lblEdad.TabIndex = 4;
            lblEdad.Text = "Edad:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new System.Drawing.Point(135, 57);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new System.Drawing.Size(210, 23);
            txtTelefono.TabIndex = 3;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new System.Drawing.Point(18, 60);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new System.Drawing.Size(56, 15);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new System.Drawing.Point(135, 25);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(485, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new System.Drawing.Point(18, 28);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new System.Drawing.Size(108, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo:";
            // 
            // grpPlan
            // 
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Location = new System.Drawing.Point(15, 198);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new System.Drawing.Size(200, 125);
            grpPlan.TabIndex = 2;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbPremium
            // 
            rbPremium.AutoSize = true;
            rbPremium.Location = new System.Drawing.Point(18, 86);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new System.Drawing.Size(74, 19);
            rbPremium.TabIndex = 2;
            rbPremium.TabStop = true;
            rbPremium.Text = "Premium";
            rbPremium.UseVisualStyleBackColor = true;
            rbPremium.CheckedChanged += rbBasico_CheckedChanged;
            // 
            // rbEstandar
            // 
            rbEstandar.AutoSize = true;
            rbEstandar.Location = new System.Drawing.Point(18, 57);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Size = new System.Drawing.Size(70, 19);
            rbEstandar.TabIndex = 1;
            rbEstandar.TabStop = true;
            rbEstandar.Text = "Estándar";
            rbEstandar.UseVisualStyleBackColor = true;
            rbEstandar.CheckedChanged += rbBasico_CheckedChanged;
            // 
            // rbBasico
            // 
            rbBasico.AutoSize = true;
            rbBasico.Location = new System.Drawing.Point(18, 28);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new System.Drawing.Size(59, 19);
            rbBasico.TabIndex = 0;
            rbBasico.TabStop = true;
            rbBasico.Text = "Básico";
            rbBasico.UseVisualStyleBackColor = true;
            rbBasico.CheckedChanged += rbBasico_CheckedChanged;
            // 
            // grpServicios
            // 
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Enabled = false;
            grpServicios.Location = new System.Drawing.Point(225, 198);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new System.Drawing.Size(220, 125);
            grpServicios.TabIndex = 3;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Location = new System.Drawing.Point(18, 86);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new System.Drawing.Size(124, 19);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de spinning";
            chkSpinning.UseVisualStyleBackColor = true;
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Location = new System.Drawing.Point(18, 57);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new System.Drawing.Size(71, 19);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            chkCasillero.UseVisualStyleBackColor = true;
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.Location = new System.Drawing.Point(18, 28);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new System.Drawing.Size(132, 19);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador personal";
            chkEntrenador.UseVisualStyleBackColor = true;
            // 
            // grpPago
            // 
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Location = new System.Drawing.Point(455, 198);
            grpPago.Name = "grpPago";
            grpPago.Size = new System.Drawing.Size(200, 125);
            grpPago.TabIndex = 4;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";
            // 
            // rbTransferencia
            // 
            rbTransferencia.AutoSize = true;
            rbTransferencia.Location = new System.Drawing.Point(18, 86);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new System.Drawing.Size(95, 19);
            rbTransferencia.TabIndex = 2;
            rbTransferencia.TabStop = true;
            rbTransferencia.Text = "Transferencia";
            rbTransferencia.UseVisualStyleBackColor = true;
            // 
            // rbTarjeta
            // 
            rbTarjeta.AutoSize = true;
            rbTarjeta.Location = new System.Drawing.Point(18, 57);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new System.Drawing.Size(60, 19);
            rbTarjeta.TabIndex = 1;
            rbTarjeta.TabStop = true;
            rbTarjeta.Text = "Tarjeta";
            rbTarjeta.UseVisualStyleBackColor = true;
            // 
            // rbEfectivo
            // 
            rbEfectivo.AutoSize = true;
            rbEfectivo.Location = new System.Drawing.Point(18, 28);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new System.Drawing.Size(67, 19);
            rbEfectivo.TabIndex = 0;
            rbEfectivo.TabStop = true;
            rbEfectivo.Text = "Efectivo";
            rbEfectivo.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = System.Drawing.Color.AliceBlue;
            pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblTotalTexto);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblRecargoTexto);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblDescuentoTexto);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblSubtotalTexto);
            pnlResumen.Location = new System.Drawing.Point(15, 336);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new System.Drawing.Size(640, 120);
            pnlResumen.TabIndex = 5;
            pnlResumen.Visible = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            lblTotal.ForeColor = System.Drawing.Color.Crimson;
            lblTotal.Location = new System.Drawing.Point(155, 86);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new System.Drawing.Size(74, 20);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "RD$ 0.00";
            // 
            // lblTotalTexto
            // 
            lblTotalTexto.AutoSize = true;
            lblTotalTexto.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            lblTotalTexto.ForeColor = System.Drawing.Color.Crimson;
            lblTotalTexto.Location = new System.Drawing.Point(18, 86);
            lblTotalTexto.Name = "lblTotalTexto";
            lblTotalTexto.Size = new System.Drawing.Size(128, 20);
            lblTotalTexto.TabIndex = 6;
            lblTotalTexto.Text = "TOTAL A PAGAR:";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new System.Drawing.Point(135, 60);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new System.Drawing.Size(52, 15);
            lblRecargo.TabIndex = 5;
            lblRecargo.Text = "RD$ 0.00";
            // 
            // lblRecargoTexto
            // 
            lblRecargoTexto.AutoSize = true;
            lblRecargoTexto.Location = new System.Drawing.Point(18, 60);
            lblRecargoTexto.Name = "lblRecargoTexto";
            lblRecargoTexto.Size = new System.Drawing.Size(53, 15);
            lblRecargoTexto.TabIndex = 4;
            lblRecargoTexto.Text = "Recargo:";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new System.Drawing.Point(135, 36);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new System.Drawing.Size(52, 15);
            lblDescuento.TabIndex = 3;
            lblDescuento.Text = "RD$ 0.00";
            // 
            // lblDescuentoTexto
            // 
            lblDescuentoTexto.AutoSize = true;
            lblDescuentoTexto.Location = new System.Drawing.Point(18, 36);
            lblDescuentoTexto.Name = "lblDescuentoTexto";
            lblDescuentoTexto.Size = new System.Drawing.Size(66, 15);
            lblDescuentoTexto.TabIndex = 2;
            lblDescuentoTexto.Text = "Descuento:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new System.Drawing.Point(135, 12);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new System.Drawing.Size(52, 15);
            lblSubtotal.TabIndex = 1;
            lblSubtotal.Text = "RD$ 0.00";
            // 
            // lblSubtotalTexto
            // 
            lblSubtotalTexto.AutoSize = true;
            lblSubtotalTexto.Location = new System.Drawing.Point(18, 12);
            lblSubtotalTexto.Name = "lblSubtotalTexto";
            lblSubtotalTexto.Size = new System.Drawing.Size(54, 15);
            lblSubtotalTexto.TabIndex = 0;
            lblSubtotalTexto.Text = "Subtotal:";
            // 
            // pnlBotones
            // 
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new System.Drawing.Point(15, 466);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new System.Drawing.Size(640, 48);
            pnlBotones.TabIndex = 6;
            // 
            // btnSalir
            // 
            btnSalir.Location = new System.Drawing.Point(435, 8);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new System.Drawing.Size(140, 32);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new System.Drawing.Point(250, 8);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new System.Drawing.Size(140, 32);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new System.Drawing.Point(65, 8);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new System.Drawing.Size(140, 32);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(670, 526);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpPago);
            Controls.Add(grpServicios);
            Controls.Add(grpPlan);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "FitZona - Inscripción";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            grpServicios.ResumeLayout(false);
            grpServicios.PerformLayout();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
