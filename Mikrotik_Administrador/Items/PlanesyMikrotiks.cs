using DocumentFormat.OpenXml.Vml.Spreadsheet;
using Mikrotik_Administrador.Data;
using Mikrotik_Administrador.Model;
using Mikrotik_Administrador.Settings;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mikrotik_Administrador.Items
{
    public partial class PlanesyMikrotiks : Form
    {
        public int IdMikrotik { get; set; } = 0;
        public int IdPlan { get; set; } = 0;
        public string VelocidadElegida { get; set; } = string.Empty;
        public string NombrePlanElegido { get; set; } = string.Empty;
        public bool IsAntenaElegido { get; set; } = false;
        public PlanesyMikrotiks()
        {
            InitializeComponent();
        }
        private void btnContinuar_Click(object sender, EventArgs e)
        {
            if (CBMikrotiks.SelectedIndex == 0)
            {
                MessageBox.Show("Por favor, selecciona un Mikrotik antes de continuar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (CBPlanes.SelectedIndex == 0)
            {
                MessageBox.Show("Por favor, selecciona un Plan antes de continuar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            IdPlan = (int)CBPlanes.SelectedValue;
            IdMikrotik = (int)CBMikrotiks.SelectedValue;
            AppRepository obj = new AppRepository();
            var DatosPlan = obj.GetPlanById(IdPlan).Result;
            VelocidadElegida = DatosPlan.Velocidad;
            NombrePlanElegido = DatosPlan.Nombre;
            IsAntenaElegido = DatosPlan.IsAntena;
            this.Close();
        }

        private async void PlanesyMikrotiks_Load(object sender, EventArgs e)
        {
            AppRepository obj = new AppRepository();
            var listaMikrotiks = await obj.GetMikrotiks();

            // Insertamos un objeto "fantasma" al inicio para el placeholder
            listaMikrotiks.Insert(0, new ListMikrotikModel { Id = 0, Nombre = "Selecciona un Mikrotik", Estatus = "Activo" });

            // Configuramos el ComboBox
            CBMikrotiks.DisplayMember = "Nombre"; // Lo que el usuario VE
            CBMikrotiks.ValueMember = "Id";      // El dato que procesas por DETRÁS
            CBMikrotiks.DataSource = listaMikrotiks.Where(x => x.Estatus == "Activo").ToList();
            CBMikrotiks.SelectedIndex = 0;

        }

        private async void CBMikrotiks_SelectedIndexChanged(object sender, EventArgs e)
        {
            CBPlanes.DataSource = null;
            CBPlanes.Items.Clear();
            CBPlanes.Enabled = false;
            lblInfoPlan.Text = "Información de plan: Costo $0.00, Velocidad 0M/0M";
            if (CBMikrotiks.SelectedIndex > 0 && CBMikrotiks.SelectedValue is int idMikrotik)
            {
                AppRepository obj = new AppRepository();
                var listaPlanes = await obj.GetPlanesByIdMikrotik(idMikrotik);
                listaPlanes.Insert(0, new PlanModel { Id = 0, Nombre = "Selecciona un plan", Estatus = true, IsAntena = false });

                var planesActivos = listaPlanes.Where(x => x.Estatus == true).ToList();

                // Evitamos que dispare lógica a medias mientras cambiamos el DataSource
                CBPlanes.SelectedIndexChanged -= CBPlanes_SelectedIndexChanged;
                try
                {
                    CBPlanes.DisplayMember = "Nombre";
                    CBPlanes.ValueMember = "Id";
                    CBPlanes.DataSource = planesActivos;
                    CBPlanes.SelectedIndex = 0;
                    CBPlanes.Enabled = true;
                }
                finally
                {
                    CBPlanes.SelectedIndexChanged += CBPlanes_SelectedIndexChanged;
                }

            }
        }

        private void CBPlanes_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblInfoPlan.Text = "Información de plan: Costo $0.00, Velocidad 0M/0M";
            if (CBPlanes.SelectedIndex > 0 && CBPlanes.SelectedItem is PlanModel planSeleccionado && planSeleccionado.Id > 0)
            {
                bool esAntena = planSeleccionado.IsAntena;
                lblInfoPlan.Text = "Información de plan:" +
                    "Costo $" + planSeleccionado.Precio.ToString() +
                    ", Velocidad " + planSeleccionado.Velocidad;
            }
        }
    }
}