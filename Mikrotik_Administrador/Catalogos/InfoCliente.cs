using Mikrotik_Administrador.Data;
using Mikrotik_Administrador.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.XPath;

namespace Mikrotik_Administrador
{
    public partial class InfoCliente : Form
    {
        public int IdCliente { get; set; }
        public InfoCliente()
        {
            InitializeComponent();
        }

        private void InfoCliente_Load(object sender, EventArgs e)
        {
            if (IdCliente != 0)
            {
                AppRepository obj = new AppRepository();
                var cliente = obj.GetClienteById(IdCliente).Result;
                txtNegocio.Text = cliente.Negocio;
                txtTitular.Text = cliente.Titular;
                txtCorreo.Text = cliente.Correo;
                txtTelefono1.Text = cliente.Telefono1;
                txtTelefono2.Text = cliente.Telefono2;
                txtTitular2.Text = cliente.TitularAnterior;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNegocio.Text.Trim() == string.Empty ||
                txtTitular.Text.Trim() == string.Empty || 
                txtTitular2.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Datos incompletos, favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AppRepository obj = new AppRepository();
            var result = obj.GetClientesbyNegocio(txtNegocio.Text.Trim(),0).Result;
            if(result.Count > 0 && IdCliente != result.FirstOrDefault().Id)
            {
                MessageBox.Show("Ya existe un negocio con el mismo nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ClienteModel cliente = new ClienteModel();
            cliente.Id = IdCliente;
            cliente.Negocio = txtNegocio.Text.Trim();
            cliente.Titular = txtTitular.Text.Trim();
            cliente.Correo = txtCorreo.Text.Trim() ;
            cliente.Telefono1 = txtTelefono1.Text.Trim();
            cliente.Telefono2 = txtTelefono2.Text.Trim();
            cliente.TitularAnterior = txtTitular2.Text.Trim();
            if (obj.SaveCliente(cliente).Result != 0)
            {
                MessageBox.Show("Guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                return;
            }

            MessageBox.Show("Error al guardar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
    }
}
