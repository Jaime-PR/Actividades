using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App3A.Maquina_Expendedora
{
    public partial class frmMaquinaExpendedora : Form
    {
        private Producto producto1 = new Producto("Coca-Cola", 20f, 100);
        private Producto producto2 = new Producto("Agua", 12f, 12);
        private Producto producto3 = new Producto("Galletas", 18f, 25);
        private Producto producto4 = new Producto("Papas", 22f, 30);

        public frmMaquinaExpendedora()
        {
            InitializeComponent();
        }

        private void rdbComprar_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbComprar.Checked == true)
            {
                btnAccion.Text = "Comprar";
            }
            else
            {
                btnAccion.Text = "Agregar";
            }
        }

        private void btnAccion_Click(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecciona un producto válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            switch(cmbProducto.SelectedItem)
            {
                case "Coca-Cola":
                    EjecutarAccion(producto1);
                    break;
                case "Agua":
                    EjecutarAccion(producto2);
                    break;
                case "Galletas":
                    EjecutarAccion(producto3);
                    break;
                case "Papas":
                    EjecutarAccion(producto4);
                    break;
            }

        }

        private void EjecutarAccion(Producto seleccionado)
        {
            int cantidad = int.Parse(nmbCantidad.Text);
            string mensajeResultado = "";

            if (rdbComprar.Checked == true)
            {
                mensajeResultado = seleccionado.Comprar(cantidad);
                LimpiarDatos();
            }
            else
            {
                mensajeResultado = seleccionado.Agregar(cantidad);
                LimpiarDatos();
            }

            if (mensajeResultado.Contains("Compra realizada") || mensajeResultado.Contains("Existencia actualizada"))
            {
                MessageBox.Show(mensajeResultado, "Operación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(mensajeResultado, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            InventarioActualizad0();
        }

        private void LimpiarDatos()
        {
            cmbProducto.SelectedItem = null;
            nmbCantidad.Value = 0;
        }

        private void InventarioActualizad0()
        {
            lblStock1.Text = "Stock: " + producto1.existencia;
            lblStock2.Text = "Stock: " + producto2.existencia;
            lblStock3.Text = "Stock: " + producto3.existencia;
            lblStock4.Text = "Stock: " + producto4.existencia;
        }

    }
}
