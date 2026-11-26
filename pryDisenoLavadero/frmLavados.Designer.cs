namespace pryDisenoLavadero
{
    partial class frmLavados
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblPatente = new System.Windows.Forms.Label();
            this.lblTipoServicio = new System.Windows.Forms.Label();
            this.lblDatosCliente = new System.Windows.Forms.Label();
            this.chkClienteFrecuente = new System.Windows.Forms.CheckBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtPatente = new System.Windows.Forms.TextBox();
            this.gpbDatosCliente = new System.Windows.Forms.GroupBox();
            this.lblTipoDeEntrega = new System.Windows.Forms.Label();
            this.lblCantidadVehiculos = new System.Windows.Forms.Label();
            this.lblServicio = new System.Windows.Forms.Label();
            this.lblPreciosTotales = new System.Windows.Forms.Label();
            this.cmbServicio = new System.Windows.Forms.ComboBox();
            this.cmbCantidadVehiculos = new System.Windows.Forms.ComboBox();
            this.rdbExpress = new System.Windows.Forms.RadioButton();
            this.rdbNormal = new System.Windows.Forms.RadioButton();
            this.gpTipoServicio = new System.Windows.Forms.GroupBox();
            this.lblTextoSubtotal = new System.Windows.Forms.Label();
            this.lblTextoRecargo = new System.Windows.Forms.Label();
            this.lblTextoTotal = new System.Windows.Forms.Label();
            this.lblTextoDescuento = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.gpbDatosPago = new System.Windows.Forms.GroupBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.lstRegistro = new System.Windows.Forms.ListBox();
            this.lblRegistro = new System.Windows.Forms.Label();
            this.gpbRegistro = new System.Windows.Forms.GroupBox();
            this.gpbDatosCliente.SuspendLayout();
            this.gpTipoServicio.SuspendLayout();
            this.gpbDatosPago.SuspendLayout();
            this.gpbRegistro.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(21, 23);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(145, 15);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Lavadero - Los Andes";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(6, 35);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(47, 13);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblPatente
            // 
            this.lblPatente.AutoSize = true;
            this.lblPatente.Location = new System.Drawing.Point(6, 57);
            this.lblPatente.Name = "lblPatente";
            this.lblPatente.Size = new System.Drawing.Size(47, 13);
            this.lblPatente.TabIndex = 2;
            this.lblPatente.Text = "Patente:";
            // 
            // lblTipoServicio
            // 
            this.lblTipoServicio.AutoSize = true;
            this.lblTipoServicio.Location = new System.Drawing.Point(6, 16);
            this.lblTipoServicio.Name = "lblTipoServicio";
            this.lblTipoServicio.Size = new System.Drawing.Size(85, 13);
            this.lblTipoServicio.TabIndex = 3;
            this.lblTipoServicio.Text = "Tipo de servicio:";
            // 
            // lblDatosCliente
            // 
            this.lblDatosCliente.Location = new System.Drawing.Point(6, 10);
            this.lblDatosCliente.Name = "lblDatosCliente";
            this.lblDatosCliente.Size = new System.Drawing.Size(94, 19);
            this.lblDatosCliente.TabIndex = 0;
            this.lblDatosCliente.Text = "Datos del cliente:";
            // 
            // chkClienteFrecuente
            // 
            this.chkClienteFrecuente.AutoSize = true;
            this.chkClienteFrecuente.Location = new System.Drawing.Point(9, 83);
            this.chkClienteFrecuente.Name = "chkClienteFrecuente";
            this.chkClienteFrecuente.Size = new System.Drawing.Size(106, 17);
            this.chkClienteFrecuente.TabIndex = 5;
            this.chkClienteFrecuente.Text = "Cliente frecuente";
            this.chkClienteFrecuente.UseVisualStyleBackColor = true;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(59, 32);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 20);
            this.txtNombre.TabIndex = 6;
            // 
            // txtPatente
            // 
            this.txtPatente.Location = new System.Drawing.Point(59, 57);
            this.txtPatente.Name = "txtPatente";
            this.txtPatente.Size = new System.Drawing.Size(100, 20);
            this.txtPatente.TabIndex = 7;
            this.txtPatente.TextChanged += new System.EventHandler(this.txtPatente_TextChanged);
            this.txtPatente.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPatente_KeyPress);
            // 
            // gpbDatosCliente
            // 
            this.gpbDatosCliente.Controls.Add(this.txtPatente);
            this.gpbDatosCliente.Controls.Add(this.lblDatosCliente);
            this.gpbDatosCliente.Controls.Add(this.txtNombre);
            this.gpbDatosCliente.Controls.Add(this.chkClienteFrecuente);
            this.gpbDatosCliente.Controls.Add(this.lblPatente);
            this.gpbDatosCliente.Controls.Add(this.lblNombre);
            this.gpbDatosCliente.Location = new System.Drawing.Point(12, 50);
            this.gpbDatosCliente.Name = "gpbDatosCliente";
            this.gpbDatosCliente.Size = new System.Drawing.Size(185, 112);
            this.gpbDatosCliente.TabIndex = 8;
            this.gpbDatosCliente.TabStop = false;
            // 
            // lblTipoDeEntrega
            // 
            this.lblTipoDeEntrega.AutoSize = true;
            this.lblTipoDeEntrega.Location = new System.Drawing.Point(8, 97);
            this.lblTipoDeEntrega.Name = "lblTipoDeEntrega";
            this.lblTipoDeEntrega.Size = new System.Drawing.Size(85, 13);
            this.lblTipoDeEntrega.TabIndex = 9;
            this.lblTipoDeEntrega.Text = "Tipo de entrega:";
            // 
            // lblCantidadVehiculos
            // 
            this.lblCantidadVehiculos.AutoSize = true;
            this.lblCantidadVehiculos.Location = new System.Drawing.Point(8, 69);
            this.lblCantidadVehiculos.Name = "lblCantidadVehiculos";
            this.lblCantidadVehiculos.Size = new System.Drawing.Size(117, 13);
            this.lblCantidadVehiculos.TabIndex = 10;
            this.lblCantidadVehiculos.Text = "Cantidad de vehículos:";
            this.lblCantidadVehiculos.Click += new System.EventHandler(this.lblCantidadVehiculos_Click);
            // 
            // lblServicio
            // 
            this.lblServicio.AutoSize = true;
            this.lblServicio.Location = new System.Drawing.Point(8, 40);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(48, 13);
            this.lblServicio.TabIndex = 11;
            this.lblServicio.Text = "Servicio:";
            // 
            // lblPreciosTotales
            // 
            this.lblPreciosTotales.AutoSize = true;
            this.lblPreciosTotales.Location = new System.Drawing.Point(6, 16);
            this.lblPreciosTotales.Name = "lblPreciosTotales";
            this.lblPreciosTotales.Size = new System.Drawing.Size(87, 13);
            this.lblPreciosTotales.TabIndex = 12;
            this.lblPreciosTotales.Text = "Detalle del pago:";
            // 
            // cmbServicio
            // 
            this.cmbServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServicio.FormattingEnabled = true;
            this.cmbServicio.Location = new System.Drawing.Point(59, 37);
            this.cmbServicio.Name = "cmbServicio";
            this.cmbServicio.Size = new System.Drawing.Size(121, 21);
            this.cmbServicio.TabIndex = 13;
            this.cmbServicio.SelectedIndexChanged += new System.EventHandler(this.cmbServicio_SelectedIndexChanged);
            // 
            // cmbCantidadVehiculos
            // 
            this.cmbCantidadVehiculos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCantidadVehiculos.FormattingEnabled = true;
            this.cmbCantidadVehiculos.Location = new System.Drawing.Point(131, 64);
            this.cmbCantidadVehiculos.Name = "cmbCantidadVehiculos";
            this.cmbCantidadVehiculos.Size = new System.Drawing.Size(39, 21);
            this.cmbCantidadVehiculos.TabIndex = 14;
            // 
            // rdbExpress
            // 
            this.rdbExpress.AutoSize = true;
            this.rdbExpress.Location = new System.Drawing.Point(160, 95);
            this.rdbExpress.Name = "rdbExpress";
            this.rdbExpress.Size = new System.Drawing.Size(62, 17);
            this.rdbExpress.TabIndex = 15;
            this.rdbExpress.TabStop = true;
            this.rdbExpress.Text = "Express";
            this.rdbExpress.UseVisualStyleBackColor = true;
            // 
            // rdbNormal
            // 
            this.rdbNormal.AutoSize = true;
            this.rdbNormal.Location = new System.Drawing.Point(99, 95);
            this.rdbNormal.Name = "rdbNormal";
            this.rdbNormal.Size = new System.Drawing.Size(58, 17);
            this.rdbNormal.TabIndex = 16;
            this.rdbNormal.TabStop = true;
            this.rdbNormal.Text = "Normal";
            this.rdbNormal.UseVisualStyleBackColor = true;
            // 
            // gpTipoServicio
            // 
            this.gpTipoServicio.Controls.Add(this.rdbNormal);
            this.gpTipoServicio.Controls.Add(this.rdbExpress);
            this.gpTipoServicio.Controls.Add(this.cmbCantidadVehiculos);
            this.gpTipoServicio.Controls.Add(this.lblTipoServicio);
            this.gpTipoServicio.Controls.Add(this.cmbServicio);
            this.gpTipoServicio.Controls.Add(this.lblServicio);
            this.gpTipoServicio.Controls.Add(this.lblCantidadVehiculos);
            this.gpTipoServicio.Controls.Add(this.lblTipoDeEntrega);
            this.gpTipoServicio.Location = new System.Drawing.Point(10, 187);
            this.gpTipoServicio.Name = "gpTipoServicio";
            this.gpTipoServicio.Size = new System.Drawing.Size(228, 130);
            this.gpTipoServicio.TabIndex = 17;
            this.gpTipoServicio.TabStop = false;
            // 
            // lblTextoSubtotal
            // 
            this.lblTextoSubtotal.AutoSize = true;
            this.lblTextoSubtotal.Location = new System.Drawing.Point(6, 36);
            this.lblTextoSubtotal.Name = "lblTextoSubtotal";
            this.lblTextoSubtotal.Size = new System.Drawing.Size(49, 13);
            this.lblTextoSubtotal.TabIndex = 18;
            this.lblTextoSubtotal.Text = "Subtotal:";
            // 
            // lblTextoRecargo
            // 
            this.lblTextoRecargo.AutoSize = true;
            this.lblTextoRecargo.Location = new System.Drawing.Point(6, 54);
            this.lblTextoRecargo.Name = "lblTextoRecargo";
            this.lblTextoRecargo.Size = new System.Drawing.Size(51, 13);
            this.lblTextoRecargo.TabIndex = 19;
            this.lblTextoRecargo.Text = "Recargo:";
            // 
            // lblTextoTotal
            // 
            this.lblTextoTotal.AutoSize = true;
            this.lblTextoTotal.Location = new System.Drawing.Point(6, 95);
            this.lblTextoTotal.Name = "lblTextoTotal";
            this.lblTextoTotal.Size = new System.Drawing.Size(34, 13);
            this.lblTextoTotal.TabIndex = 20;
            this.lblTextoTotal.Text = "Total:";
            // 
            // lblTextoDescuento
            // 
            this.lblTextoDescuento.AutoSize = true;
            this.lblTextoDescuento.Location = new System.Drawing.Point(6, 75);
            this.lblTextoDescuento.Name = "lblTextoDescuento";
            this.lblTextoDescuento.Size = new System.Drawing.Size(62, 13);
            this.lblTextoDescuento.TabIndex = 21;
            this.lblTextoDescuento.Text = "Descuento:";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(101, 36);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(40, 13);
            this.lblSubtotal.TabIndex = 22;
            this.lblSubtotal.Text = "$00,00";
            // 
            // lblRecargo
            // 
            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Location = new System.Drawing.Point(101, 54);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Size = new System.Drawing.Size(40, 13);
            this.lblRecargo.TabIndex = 23;
            this.lblRecargo.Text = "$00,00";
            // 
            // lblDescuento
            // 
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Location = new System.Drawing.Point(101, 75);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(21, 13);
            this.lblDescuento.TabIndex = 24;
            this.lblDescuento.Text = "0%";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(101, 95);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(40, 13);
            this.lblTotal.TabIndex = 25;
            this.lblTotal.Text = "$00,00";
            // 
            // gpbDatosPago
            // 
            this.gpbDatosPago.Controls.Add(this.lblTotal);
            this.gpbDatosPago.Controls.Add(this.lblDescuento);
            this.gpbDatosPago.Controls.Add(this.lblPreciosTotales);
            this.gpbDatosPago.Controls.Add(this.lblRecargo);
            this.gpbDatosPago.Controls.Add(this.lblSubtotal);
            this.gpbDatosPago.Controls.Add(this.lblTextoDescuento);
            this.gpbDatosPago.Controls.Add(this.lblTextoTotal);
            this.gpbDatosPago.Controls.Add(this.lblTextoRecargo);
            this.gpbDatosPago.Controls.Add(this.lblTextoSubtotal);
            this.gpbDatosPago.Location = new System.Drawing.Point(10, 333);
            this.gpbDatosPago.Name = "gpbDatosPago";
            this.gpbDatosPago.Size = new System.Drawing.Size(193, 139);
            this.gpbDatosPago.TabIndex = 26;
            this.gpbDatosPago.TabStop = false;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(12, 487);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(89, 44);
            this.btnCalcular.TabIndex = 27;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(62, 537);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(89, 44);
            this.btnLimpiar.TabIndex = 28;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(114, 487);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(89, 44);
            this.btnRegistrar.TabIndex = 29;
            this.btnRegistrar.Text = "REGISTRAR";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // lstRegistro
            // 
            this.lstRegistro.FormattingEnabled = true;
            this.lstRegistro.Location = new System.Drawing.Point(6, 32);
            this.lstRegistro.Name = "lstRegistro";
            this.lstRegistro.Size = new System.Drawing.Size(251, 95);
            this.lstRegistro.TabIndex = 30;
            this.lstRegistro.SelectedIndexChanged += new System.EventHandler(this.lstRegistro_SelectedIndexChanged);
            // 
            // lblRegistro
            // 
            this.lblRegistro.AutoSize = true;
            this.lblRegistro.Location = new System.Drawing.Point(6, 16);
            this.lblRegistro.Name = "lblRegistro";
            this.lblRegistro.Size = new System.Drawing.Size(49, 13);
            this.lblRegistro.TabIndex = 31;
            this.lblRegistro.Text = "Registro:";
            // 
            // gpbRegistro
            // 
            this.gpbRegistro.Controls.Add(this.lstRegistro);
            this.gpbRegistro.Controls.Add(this.lblRegistro);
            this.gpbRegistro.Location = new System.Drawing.Point(10, 605);
            this.gpbRegistro.Name = "gpbRegistro";
            this.gpbRegistro.Size = new System.Drawing.Size(263, 139);
            this.gpbRegistro.TabIndex = 32;
            this.gpbRegistro.TabStop = false;
            // 
            // frmLavados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(310, 756);
            this.Controls.Add(this.gpbRegistro);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.gpbDatosPago);
            this.Controls.Add(this.gpTipoServicio);
            this.Controls.Add(this.gpbDatosCliente);
            this.Controls.Add(this.lblTitulo);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLavados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lavado de vehículos - Los Andes";
            this.Load += new System.EventHandler(this.frmLavados_Load);
            this.gpbDatosCliente.ResumeLayout(false);
            this.gpbDatosCliente.PerformLayout();
            this.gpTipoServicio.ResumeLayout(false);
            this.gpTipoServicio.PerformLayout();
            this.gpbDatosPago.ResumeLayout(false);
            this.gpbDatosPago.PerformLayout();
            this.gpbRegistro.ResumeLayout(false);
            this.gpbRegistro.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblPatente;
        private System.Windows.Forms.Label lblTipoServicio;
        private System.Windows.Forms.Label lblDatosCliente;
        private System.Windows.Forms.CheckBox chkClienteFrecuente;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtPatente;
        private System.Windows.Forms.GroupBox gpbDatosCliente;
        private System.Windows.Forms.Label lblTipoDeEntrega;
        private System.Windows.Forms.Label lblCantidadVehiculos;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.Label lblPreciosTotales;
        private System.Windows.Forms.ComboBox cmbServicio;
        private System.Windows.Forms.ComboBox cmbCantidadVehiculos;
        private System.Windows.Forms.RadioButton rdbExpress;
        private System.Windows.Forms.RadioButton rdbNormal;
        private System.Windows.Forms.GroupBox gpTipoServicio;
        private System.Windows.Forms.Label lblTextoSubtotal;
        private System.Windows.Forms.Label lblTextoRecargo;
        private System.Windows.Forms.Label lblTextoTotal;
        private System.Windows.Forms.Label lblTextoDescuento;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.GroupBox gpbDatosPago;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.ListBox lstRegistro;
        private System.Windows.Forms.Label lblRegistro;
        private System.Windows.Forms.GroupBox gpbRegistro;
    }
}

