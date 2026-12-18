using Mikrotik_Administrador.Class;
using Mikrotik_Administrador.Data;
using Mikrotik_Administrador.Model;
using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mikrotik_Administrador
{
    public partial class Plan : Form
    {
        public int Id { get; set; }
        public int IdResponsable { get; set; }
        MK mikrotik;
        private string VelocidadAnterior;
        private string NombreAnterior;
        public Plan()
        {
            InitializeComponent();
        }

        private async void Plan_Load(object sender, EventArgs e)
        {
            AppRepository obj = new AppRepository();
            var listaMikrotiks = await obj.GetMikrotiks();
            if (listaMikrotiks.Count() == 0)
            {
                MessageBox.Show("No hay Mikrotiks activos, por favor registre uno antes de crear un plan", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            listaMikrotiks.Insert(0, new ListMikrotikModel { Id = 0, Nombre = "Selecciona un Mikrotik", Estatus = "Activo" });

            // Configuramos el ComboBox
            CBMikrotik.DisplayMember = "Nombre"; // Lo que el usuario VE
            CBMikrotik.ValueMember = "Id";      // El dato que procesas por DETRÁS
            CBMikrotik.DataSource = listaMikrotiks.Where(x => x.Estatus == "Activo").ToList();
            CBMikrotik.SelectedIndex = 0;
            cbSubida.SelectedIndex = 0;
            CBDescarga.SelectedIndex = 0;
            CBPerteneceA.SelectedIndex = 0;
            NombreAnterior = string.Empty;
            VelocidadAnterior = string.Empty;
            if (Id != 0)
            {
                CBPerteneceA.Enabled = false;
                CBMikrotik.Enabled = false;
                //var conteo = await obj.GetCountUsuariosByPlan(Id);
                //if (conteo > 0)
                //{
                //    MessageBox.Show("Este plan cuenta con usuarios: \n " +
                //        "Al guardar se demorara en asignar la información a todos los usuarios", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //    lblCantidadenPlan.Text = conteo.ToString();
                //}
                var Plan = obj.GetPlanById(Id).Result;
                txtNombre.Text = Plan.Nombre;
                NombreAnterior = Plan.Nombre;
                NUDPrecio.Text = Convert.ToString(Plan.Precio);
                if (NUDPrecio.Value <= 0 && txtNombre.Text != string.Empty)
                    CBSinCosto.Checked = true;
                string[] Velocidad = Plan.Velocidad.Split('/');
                // Primera parte (ej. 12M)
                string num1 = Regex.Match(Velocidad[0], @"\d+").Value;
                string uni1 = Regex.Match(Velocidad[0], @"[a-zA-Z]+").Value;

                // Segunda parte (ej. 1k)
                string num2 = Regex.Match(Velocidad[1], @"\d+").Value;
                string uni2 = Regex.Match(Velocidad[1], @"[a-zA-Z]+").Value;

                NUDSubida.Text = num1;
                cbSubida.SelectedItem = uni1;
                NUDDescarga.Text = num2;
                CBDescarga.SelectedItem = uni2;
                if (Plan.IsAntena)
                {

                    CBPerteneceA.SelectedItem = "Antena";
                }
                else
                    CBPerteneceA.SelectedItem = "Fibra";
                CBMikrotik.SelectedValue = Plan.IdMikrotik;
                VelocidadAnterior = Plan.Velocidad;
            }
        }

        private async void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == string.Empty || CBPerteneceA.SelectedIndex == 0 ||
                cbSubida.SelectedIndex == 0 ||
                CBDescarga.SelectedIndex == 0 || CBMikrotik.SelectedIndex == 0)
            {
                MessageBox.Show("Datos incompletos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // 1. Convertimos la subida a una unidad base (kB)
            double totalSubida = (double)NUDSubida.Value;
            if (Convert.ToString(cbSubida.SelectedItem) == "M")
            {
                totalSubida *= 1024; // Convertimos MB a kB
            }

            // 2. Convertimos la descarga a la misma unidad base (kB)
            double totaldescarga = (double)NUDDescarga.Value;
            if (Convert.ToString(CBDescarga.SelectedItem) == "M")
            {
                totaldescarga *= 1024; // Convertimos MB a kB
            }

            // 3. Ahora sí, comparamos "manzanas con manzanas"
            if (totaldescarga < totalSubida)
            {
                MessageBox.Show("La descarga no puede ser inferior a la subida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            AppRepository obj = new AppRepository();

            var lista = await obj.GetMikrotiksActivos(Convert.ToString(CBPerteneceA.SelectedItem));
            if (lista.Count() == 0)
            {
                MessageBox.Show("No hay Mikrotiks que permita este plan, por favor registre uno antes de crear un plan", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var buscarmikrotikpermitido = lista.Where(x => x.Id == (int)CBMikrotik.SelectedValue).ToList();
            if (buscarmikrotikpermitido.Count() <= 0)
            {
                MessageBox.Show("El mikrotik seleccionado no permite conexión por: " + (string)CBPerteneceA.SelectedItem, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool IsAntena = (string)CBPerteneceA.SelectedItem == "Antena" ? true : false;
            string Velocidad = Convert.ToString(NUDSubida.Value) + cbSubida.SelectedItem +
                "/" + Convert.ToString(NUDDescarga.Value) + CBDescarga.SelectedItem;
            var existPlan = obj.GetPlanesbyName(txtNombre.Text.Trim(), IsAntena, false).Result.ToList();
            var datosPlan = existPlan.Where(x => x.Nombre == txtNombre.Text.Trim()
            && x.Mikrotik == (string)CBMikrotik.Text).FirstOrDefault();
            if (datosPlan != null && datosPlan.Id != Id)
            {
                MessageBox.Show("El nombre de este plan ya se encuentra registrada previamente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            PlanModel plan = new PlanModel();
            plan.Id = Id;
            plan.Nombre = txtNombre.Text.Trim();
            plan.IsAntena = IsAntena;
            plan.Precio = NUDPrecio.Value;
            plan.Velocidad = Velocidad;
            plan.IdMikrotik = (int)CBMikrotik.SelectedValue;
            plan.Id = obj.SavePlan(plan).Result;
            if (plan.Id != 0)
            {
                string Mensaje = await EmparejarPlan(plan);
                if (Mensaje == string.Empty)
                {
                    HistorialMovimientosModel H = new HistorialMovimientosModel
                    {
                        Id = 0,
                        Descripcion = "Se guarda el plan " + plan.Nombre + " con velocidad " + plan.Velocidad,
                        Pagina = "En la página de planes",
                        IdUsuario = IdResponsable,
                        Estatus = false
                    };
                    var r = obj.SaveHistorialMovimientos(H);
                    MessageBox.Show("Guardado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    return;
                }
                else
                {
                    MessageBox.Show("Se guardo el plan en base pero, " + Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            MessageBox.Show("Error al guardar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        public async Task<string> EmparejarPlan(PlanModel Plan)
        {
            progressBar1.Style = ProgressBarStyle.Marquee; // La barra empieza a moverse sola
            progressBar1.MarqueeAnimationSpeed = 30; // Velocidad de la animación
            BtnGuardar.Enabled = false;
            string MensajeError = string.Empty;
            AppRepository obj = new AppRepository();
            try
            {               
                if (mikrotik != null)
                {
                    await Task.Run(() => mikrotik.Close());
                    mikrotik = null;
                }
                var datosmikrotik = obj.GetMikrotikById(Plan.IdMikrotik).Result;
                mikrotik = new MK(datosmikrotik.IP, Convert.ToInt32(datosmikrotik.Port));
                bool login = await Task.Run(() =>
                {
                    return mikrotik.ConectarYLogin(datosmikrotik.Usuario, datosmikrotik.Password);
                });
                if (login == true)
                {
                    if ((string)CBPerteneceA.SelectedItem == "Fibra")
                    {
                        var Result1 = await Task.Run(() =>
                        {
                            return mikrotik.SavePerfil(Plan, VelocidadAnterior);
                        });
                        if (Result1 != string.Empty)
                        {
                            MensajeError += $"{Result1}\n";
                        }
                        else
                        {
                            var Result2 = await Task.Run(() =>
                            {
                                return mikrotik.DeleteInterfacebyPlan(NombreAnterior);
                            });
                        }
                    }
                    else
                    {
                            var listausuario = obj.GetUsuariosMikrotiksByPlan(Plan.Id, Plan.IdMikrotik).Result;
                            foreach (var Filausuario in listausuario)
                            {
                                var Result1 = mikrotik.ActualizarVelocidadQueue(Filausuario.Nombre, Plan.Velocidad);
                            }
                    }
                }
                else
                {
                    HistorialMovimientosModel H = new HistorialMovimientosModel
                    {
                        Id = 0,
                        Descripcion = "Se guarda el plan " + Plan.Nombre + " en base general, pero no se logro comunicar con el mikrotik",
                        Pagina = "En la página de planes",
                        IdUsuario = IdResponsable,
                        Estatus = true
                    };
                    var r = obj.SaveHistorialMovimientos(H);
                    MensajeError = MensajeError == string.Empty ? "No se puede comunicar con el mikrotik, revisar" :
                        MensajeError;
                }
            }
            catch (Exception ex)
            {
                HistorialMovimientosModel H = new HistorialMovimientosModel
                {
                    Id = 0,
                    Descripcion = "Se guarda el plan " + Plan.Nombre + " en base general, pero al emparejar se dio el error: " + ex.Message,
                    Pagina = "En la página de planes",
                    IdUsuario = IdResponsable,
                    Estatus = true
                };
                MensajeError = "No se pudo comunicar con algunos mikrotik, revisar";
            }
            finally
            {
                if (mikrotik != null)
                {
                    await Task.Run(() => mikrotik.Close());
                }
            }

            BtnGuardar.Enabled = true;
            progressBar1.Style = ProgressBarStyle.Blocks; // Detenemos el movimiento
            progressBar1.Value = 100;
            return MensajeError;
        }

        private void CBSinCosto_CheckedChanged(object sender, EventArgs e)
        {
            if (CBSinCosto.Checked)
            {
                NUDDescarga.Value = 1;
                NUDSubida.Value = 1;
                NUDDescarga.Enabled = false;
                NUDSubida.Enabled = false;
                cbSubida.Enabled = false;
                cbSubida.SelectedIndex = 2;
                CBDescarga.Enabled = false;
                CBDescarga.SelectedIndex = 2;
                NUDPrecio.Value = 0M;
            }
            else
            {
                NUDDescarga.Enabled = true;
                NUDSubida.Enabled = true;
                cbSubida.Enabled = true;
                CBDescarga.Enabled = true;
            }
        }
    }
}