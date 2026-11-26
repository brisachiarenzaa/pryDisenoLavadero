using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryDisenoLavadero
{
    public partial class frmLavados : Form
    {
        public frmLavados()
        {
            InitializeComponent();
        }

        private void frmLavados_Load(object sender, EventArgs e)
        {
            // Agrego elementos a combobox.

            // Servicio:
            cmbServicio.Items.Add("Lavado Exterior");
            cmbServicio.Items.Add("Lavado Completo");
            cmbServicio.Items.Add("Lavado y Encerado");

            // Cantidad de Vehiculos:
            cmbCantidadVehiculos.Items.Add("1");
            cmbCantidadVehiculos.Items.Add("2");
            cmbCantidadVehiculos.Items.Add("3");    
            cmbCantidadVehiculos.Items.Add("4");
            cmbCantidadVehiculos.Items.Add("5");
        }

        private void cmbServicio_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblCantidadVehiculos_Click(object sender, EventArgs e)
        {

        }

        private void lstRegistro_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtPatente_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPatente_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite ingresar solo letras y números en el campo de texto de la patente.
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (txtNombre.Text == " ")
            {
                MessageBox.Show("Debe ingresar un nombre");
                return;
            }

            if (txtPatente.Text == " ")
            {
                MessageBox.Show("Debe ingresar una patente");
                return;
            }
            
            if (cmbServicio.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un servicio");
                return;
            }   

            if(cmbCantidadVehiculos.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar la cantidad de vehículos");
                return;
            }
            // Obtengo la cantidad de vehículos seleccionada en el ComboBox
            int cantidad = int.Parse(cmbCantidadVehiculos.Text);

            // Validación de la cantidad de vehículos
            if (cantidad < 1 || cantidad > 5)
            {
                MessageBox.Show("La cantidad de vehículos debe estar entre 1 y 5.");
                cmbCantidadVehiculos.Focus();
                return;
            }

            if (!rdbNormal.Checked && !rdbExpress.Checked)
            {
                MessageBox.Show("Debe seleccionar un tipo de entrega");
                rdbNormal.Focus();
                return;
            }

            // Precio por vehiculo - Switch
            decimal precio = 0;
            switch (cmbServicio.SelectedIndex)
            {
                case 0: // Lavado Exterior
                    precio = 8000;
                    break;

                case 1: // Lavado Completo
                    precio = 14000;
                    break;

                case 2: // Lavado y Encerado
                    precio = 20000;
                    break;
            }

            decimal subtotal = precio * cantidad;

            // Recargo
            decimal recargo = 0;
            if (rdbExpress.Checked)
            {
                recargo = subtotal * 0.25m; // 25% de recargo
            }

            // Descuento por cantidad de vehículos y cliente frecuente
            decimal pDescuento = 0;
            if (cantidad >= 4)
            {
                pDescuento = 15; // 15% de descuento
            }
            else if (cantidad >= 2)
            {
                pDescuento = 10; // 10% de descuento
            }
            if (chkClienteFrecuente.Checked)
            {
                pDescuento += 5; // 5% de descuento adicional
            }

            // Cálculo del descuento y total
            decimal descuento = subtotal * pDescuento / 100;
            decimal total = subtotal + recargo - descuento;

            lblSubtotal.Text = "$" + subtotal.ToString("N2");
            lblRecargo.Text = "$" + recargo.ToString("N2");
            lblDescuento.Text = pDescuento + "% = $" + descuento.ToString("N2");
            lblTotal.Text = "$" + total.ToString("N2");

        }
    }
}
