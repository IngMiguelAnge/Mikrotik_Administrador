using Mikrotik_Administrador.Data;
using Mikrotik_Administrador.Items;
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

namespace Mikrotik_Administrador.Catalogos
{
    public partial class Suspensiones : Form
    {
        public int IdUsuarioM { get; set; }
        public int IdResponsable { get; set; }
        public Suspensiones()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }
        private async void Buscar()
        {
            CrearGridView();
            AppRepository obj = new AppRepository();
            try
            {
                var ListSuspensiones = await obj.GetSuspensionesbyIdUsuarioM(IdUsuarioM, txtNota.Text.Trim());
                var listaFinal = ListSuspensiones?.ToList() ?? new List<ListSuspensionesModel>();
                DGVSuspensiones.DataSource = new SortableBindingList<ListSuspensionesModel>(listaFinal);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar: {ex.Message}", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
            }
        }
        public void CrearGridView()
        {
            DGVSuspensiones.Columns.Clear();
            DGVSuspensiones.AutoGenerateColumns = false;
            DGVSuspensiones.EnableHeadersVisualStyles = false;
            // --- ESTILO DE LOS TÍTULOS (HEADERS) CON TU AZUL LOGO ---
            DGVSuspensiones.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            DGVSuspensiones.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGVSuspensiones.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            // --- ESTILO GENERAL DE LAS CELDAS DE TEXTO ---
            DGVSuspensiones.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            DGVSuspensiones.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(194, 196, 205);
            DGVSuspensiones.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            // --- ESTILO EXCLUSIVO PARA LOS BOTONES DENTRO DEL GRID ---
            System.Windows.Forms.DataGridViewCellStyle estiloBotones = new System.Windows.Forms.DataGridViewCellStyle();
            estiloBotones.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            estiloBotones.ForeColor = System.Drawing.Color.White;
            estiloBotones.SelectionBackColor = System.Drawing.Color.FromArgb(20, 34, 110);
            estiloBotones.SelectionForeColor = System.Drawing.Color.White;
            estiloBotones.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            DGVSuspensiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "Id",
                DataPropertyName = "Id",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVSuspensiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                DataPropertyName = "Fecha",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVSuspensiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nota",
                HeaderText = "Nota",
                DataPropertyName = "Nota",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None, // Mejor control de ancho
                Width = 200,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVSuspensiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estatus",
                HeaderText = "Estatus",
                DataPropertyName = "Estatus",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DataGridViewButtonColumn btnStatus = new DataGridViewButtonColumn
            {
                Name = "btnStatus",
                HeaderText = "Acción",
                Text = "Cambiar Estatus",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = estiloBotones
            };
            DGVSuspensiones.Columns.Add(btnStatus);
            DataGridViewButtonColumn btnModificar = new DataGridViewButtonColumn
            {
                Name = "btnModificar",
                HeaderText = "Acción",
                Text = "Modificar",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = estiloBotones
            };
            DGVSuspensiones.Columns.Add(btnModificar);
            DGVSuspensiones.AllowUserToAddRows = false;
        }

        private async void DGVSuspensiones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DGVSuspensiones.Enabled = false;
                AppRepository r = new AppRepository();
                var Id = (int)DGVSuspensiones.Rows[e.RowIndex].Cells["Id"].Value;
                switch (DGVSuspensiones.Columns[e.ColumnIndex].Name)
                {
                    case "btnStatus":
                        AppRepository obj = new AppRepository();
                        await obj.UpdateEstatusSuspension(Id);
                        Buscar();
                        break;
                    case "btnModificar":
                        Suspension ini = new Suspension();
                        ini.Id = Id;
                        ini.IdResponsable = IdResponsable;
                        ini.IdUsuarioM = IdUsuarioM;
                        ini.ShowDialog();
                        Buscar();
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}");
            }
            finally
            {
                DGVSuspensiones.Enabled = true;
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Suspension sus = new Suspension();
            sus.Id = 0;
            sus.IdResponsable = IdResponsable;
            sus.IdUsuarioM = IdUsuarioM;
            sus.ShowDialog();
            Buscar();
        }

        private void DGVSuspensiones_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            int maxCaracteres = 30;

            if (DGVSuspensiones.Columns[e.ColumnIndex].Name == "Nota" && e.Value is string texto)
            {
                if (texto.Length > maxCaracteres)
                {
                    e.Value = texto.Substring(0, maxCaracteres) + "...";
                    e.FormattingApplied = true;
                }
            }
        }

        private void Suspensiones_Load(object sender, EventArgs e)
        {
            Buscar();
        }
    }
}
