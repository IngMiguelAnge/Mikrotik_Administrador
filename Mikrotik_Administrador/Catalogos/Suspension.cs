using Microsoft.Identity.Client.Extensibility;
using Mikrotik_Administrador.Data;
using Mikrotik_Administrador.Items;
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

namespace Mikrotik_Administrador.Catalogos
{
    public partial class Suspension : Form
    {
        public SuspensionModel SuspensionporExcel { get; set; }
        public int Id { get; set; }
        public int IdResponsable { get; set; }
        public int IdUsuarioM { get; set; }
        public Suspension()
        {
            InitializeComponent();
        }

        private void Suspension_Load(object sender, EventArgs e)
        {
            if (Id == 0)
            return;
            AppRepository obj = new AppRepository();
            var Suspension = SuspensionporExcel != null ?
               SuspensionporExcel : obj.GetSuspensionById(Id).Result;
            dtpFecha.Value = Suspension.Fecha ?? DateTime.Now;
            txtNota.Text = Suspension.Nota;
            cbFecha.Checked = Suspension.Fecha == null ? false: true;
            if (cbFecha.Checked)
                dtpFecha.Enabled = true;
            else
                dtpFecha.Enabled = false;
            if (SuspensionporExcel != null)
                btnGuardar.Visible = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            AppRepository obj = new AppRepository();
            SuspensionModel sus = new SuspensionModel()
            {
                Id = Id,
                Fecha = cbFecha.Checked == true ? dtpFecha.Value : (DateTime?)null,
                Nota = txtNota.Text.Trim(),
                Estatus = true,
                IdUsuario = IdResponsable,
                IdUsuarioM = IdUsuarioM,
            };
            var Suspension = obj.SaveSuspension(sus).Result;
            if(Suspension > 0)
            {
                MessageBox.Show("Registro guardado correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al guardar el registro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbFecha_CheckedChanged(object sender, EventArgs e)
        {
            if (cbFecha.Checked == false)
            {
                dtpFecha.Enabled = false;
            }
            else
            {
                dtpFecha.Enabled = true;
            }
        }
    }
}
