using Microsoft.Extensions.DependencyInjection;
using Mikrotik_Administrador.Class;
using Mikrotik_Administrador.Data;
using Mikrotik_Administrador.Model;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IdentityModel.Metadata;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mikrotik_Administrador.Items
{
    public partial class Servicio : Form
    {
        public int IdResponsable { get; set; }
        public int Id { get; set; }
        public string Tipo { get; set; }
        MK mikrotik;
        private int IdPlanSeleccionado;
        private int IdMikrotikSeleccionado;
        private int IdPlanOriginalSeleccionado;
        private int IdMikrotikOriginalSeleccionado;
        private string tipoPlanElegido;
        public Servicio()
        {
            InitializeComponent();
        }

        private void Servicio_Load(object sender, EventArgs e)
        {
            AppRepository obj = new AppRepository();

            var Servicio = obj.GetUsuariosMikrotiksById(Id).Result;
            txtNombreServicio.Text = Servicio.Nombre;
            txtIP.Text = Servicio.Address;
            var DatosPlan = obj.GetPlanById(Servicio.IdPlan).Result;
            string tipoPlan = DatosPlan.IsAntena ? "Antena" : "Cable";
            lblTipo.Text = "Tipo de plan: " + tipoPlan;
            lblPlan.Text = "Plan actual:" + DatosPlan.Nombre;
            IdPlanSeleccionado = Servicio.IdPlan;
            IdMikrotikSeleccionado = Servicio.IdMikrotik;
            IdPlanOriginalSeleccionado = Servicio.IdPlanOriginal;
            IdMikrotikOriginalSeleccionado = Servicio.IdMikrotikOriginal;
            DatosPlan = obj.GetPlanById(Servicio.IdPlanOriginal).Result;
            lblPlanOriginal.Text = "Plan origen:" + DatosPlan.Nombre;
            var DatosMirkotik = obj.GetMikrotikById(Servicio.IdMikrotik).Result;
            lblMikrotik.Text = "Mikrotik actual: " + DatosMirkotik.Nombre;
            DatosMirkotik = obj.GetMikrotikById(Servicio.IdMikrotikOriginal).Result;
            lblMikrotik.Text = "Mikrotik origen: " + DatosMirkotik.Nombre;

            if (DatosPlan.IsAntena)
            {
                CBCambiar.Text = "¿Cambiar comment?";
                tipoPlanElegido = "Antena";
            }
            else
            {
                CBCambiar.Text = "¿Cambiar contraseña?";
                tipoPlanElegido = "Fibra";
            }
        }

        private void txtIP_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite números, puntos y la tecla Backspace (borrar)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // No permite un punto si ya hay 3 puntos en la IP
            if (e.KeyChar == '.' && (sender as TextBox).Text.Count(c => c == '.') >= 3)
            {
                e.Handled = true;
            }
        }

        private void txtIP_Validating(object sender, CancelEventArgs e)
        {
            string input = txtIP.Text.Trim();

            // Si el campo es obligatorio y está vacío
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("La dirección IP es obligatoria.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true; // No deja salir del TextBox
                return;
            }

            // Validar si el formato es de una IP real (0.0.0.0 a 255.255.255.255)
            if (!System.Net.IPAddress.TryParse(input, out System.Net.IPAddress address) || address.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            {
                MessageBox.Show("El formato de IP no es válido. Ejemplo: 192.168.1.1", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true; // No deja salir hasta que se corrija
            }
        }

        private async void CBCambiar_CheckedChanged(object sender, EventArgs e)
        {
            txtContraseña.Text = string.Empty;
            if (CBCambiar.Checked && tipoPlanElegido == "Fibra")
            {
                txtContraseña.Enabled = true;
            }
            if (CBCambiar.Checked == false && tipoPlanElegido == "Fibra")
            {
                txtContraseña.Enabled = false;
            }
            if (CBCambiar.Checked && tipoPlanElegido == "Antena")
            {
                AppRepository obj = new AppRepository();
                var listacomments = await Task.Run(() => obj.GetCommentsbyIdMikrotik(IdMikrotikSeleccionado));
                if (listacomments.Where(x => x.Estatus == "Activo").ToList().Count == 0)
                {
                    MessageBox.Show("No se encontraron commments activos en el mikrotik seleccionado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Programar pr = new Programar();
                pr.listComments = listacomments.Where(x => x.Estatus == "Activo").ToList();
                pr.ShowDialog();
                if (pr.SePrograma == string.Empty)
                {
                    MessageBox.Show("No se selecciono un comment para el servicio, favor de seleccionar uno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    CBCambiar.Checked = false;
                    return;
                }
                txtContraseña.Text = pr.SePrograma;
            }
        }

        private void btnCambiarPlan_Click(object sender, EventArgs e)
        {
            CambiarPlan(true);
        }

        private void btnCambiarPlanOriginal_Click(object sender, EventArgs e)
        {
            CambiarPlan(false);
        }
        public void CambiarPlan(bool Actual)
        {
            PlanesyMikrotiks PM = new PlanesyMikrotiks();
            PM.ShowDialog();
            if (PM.IdMikrotik == 0)
            {
                MessageBox.Show("No se selecciono un plan de velocidad, favor de seleccionar uno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            tipoPlanElegido = PM.IsAntenaElegido ? "Antena" : "Cable";
            lblTipo.Text = "Tipo de plan: " + tipoPlanElegido;
            AppRepository obj = new AppRepository();
            var mikrotik = obj.GetMikrotikById(PM.IdMikrotik).Result;
            if (Actual)
            {
                IdPlanSeleccionado = PM.IdPlan;
                IdMikrotikSeleccionado = PM.IdMikrotik;
                lblPlan.Text = "Plan actual: " + PM.NombrePlanElegido;
                lblMikrotik.Text = "Mikrotik actual:" + mikrotik.Nombre;
            }
            else
            {
                IdPlanOriginalSeleccionado = PM.IdPlan;
                IdMikrotikOriginalSeleccionado = PM.IdMikrotik;
                lblPlanOriginal.Text = "Plan origen: " + PM.NombrePlanElegido;
                lblMikrotikOriginal.Text = "Mikrotik origen: " + mikrotik.Nombre;
            }

        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            //Primero revisamos en la base de datos del sistema
            AppRepository obj = new AppRepository();
            var DatosServicio = obj.GetUsuariosMikrotiksById(Id).Result;
            string IdInterno = DatosServicio.IdInterno;
            string EstatusActual = DatosServicio.Estatus;
            var buscarServicio = obj.GetUsuariosMikrotiksByName(txtNombreServicio.Text.Trim(), IdMikrotikSeleccionado,
                tipoPlanElegido == "Antena" ? true : false).Result.Where(x => x.Estatus != "Eliminado").FirstOrDefault();
            var DatosPlanActual = obj.GetPlanById(DatosServicio.IdPlan).Result;
            var DatosPlanNuevo = DatosServicio.IdPlan != IdPlanSeleccionado ? obj.GetPlanById(IdPlanSeleccionado).Result: DatosPlanActual;
            var DatosPlanOriginalActual = obj.GetPlanById(DatosServicio.IdPlanOriginal).Result;
            var DatosPlanOriginalNuevo = DatosServicio.IdPlanOriginal != IdPlanOriginalSeleccionado ? obj.GetPlanById(IdPlanOriginalSeleccionado).Result : DatosPlanOriginalActual;
            var DatosMikrotikActual = obj.GetMikrotikById(DatosServicio.IdMikrotik).Result;
            var DatosMikrotikNuevo = DatosServicio.IdMikrotik != IdMikrotikSeleccionado ? obj.GetMikrotikById(IdMikrotikSeleccionado).Result : DatosMikrotikActual;
            var DatosMikrotikOriginalActual = obj.GetMikrotikById(DatosServicio.IdMikrotikOriginal).Result;
            var DatosMikrotikOriginalNuevo = DatosServicio.IdMikrotikOriginal != IdMikrotikOriginalSeleccionado ? obj.GetMikrotikById(IdMikrotikOriginalSeleccionado).Result : DatosMikrotikOriginalActual;
            if (DatosServicio.Estatus == "Eliminado")
            {
                DialogResult resultado = MessageBox.Show("Este servicio se encuentra con estatus eliminado. Solo se afectara al sistema y no al mikrotik ¿Quiere continuar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
                if (resultado == DialogResult.No)
                {
                    return;
                }
                else
                    goto Continuar;
            }
            if (buscarServicio != null && buscarServicio.Id != Id)
            {
                MessageBox.Show("El nombre del servicio ya existe en el mikrotik seleccionado, favor de cambiarlo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            buscarServicio = obj.GetUsuariosMikrotiksByIP(txtIP.Text.Trim(), IdMikrotikSeleccionado,
               tipoPlanElegido == "Antena" ? true : false).Result.Where(x => x.Estatus != "Eliminado").FirstOrDefault();
            if (buscarServicio != null && buscarServicio.Id != Id)
            {
                MessageBox.Show("La IP del servicio ya existe en el mikrotik seleccionado, con el servicio:"+
                   buscarServicio.Usuario +", favor de cambiarlo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            if (mikrotik != null)
            {
                await Task.Run(() => mikrotik.Close());
                mikrotik = null;
            }
            mikrotik = new MK(DatosMikrotikNuevo.IP, Convert.ToInt32(DatosMikrotikNuevo.Port));
            bool login = await Task.Run(() =>
            {
                return mikrotik.ConectarYLogin(DatosMikrotikNuevo.Usuario, DatosMikrotikNuevo.Password);
            });
            if (login == false)
            {
                MessageBox.Show("Error en conexión, revisar que el firewall y nat no esten bloqueando " +
                    "los puertos, en el mikrotik " + DatosMikrotikNuevo.Nombre, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Primero vamos a checar con el destino
            if (DatosPlanNuevo.IsAntena)
            {               
                List<Antenas> ExisteEnAntenas = new List<Antenas>();
                ExisteEnAntenas = mikrotik.VerAntenasbyComment(txtNombreServicio.Text.Trim());
                
                if (ExisteEnAntenas.Count() <= 0)
                {
                    //Entonces esta libre para usar
                    List<Antenas> ExisteEnAntenasbyIP = new List<Antenas>();
                    ExisteEnAntenasbyIP = mikrotik.VerAntenasbyAddress(txtIP.Text.Trim());
                    if (ExisteEnAntenasbyIP.Count() > 0)
                    {
                        if (ExisteEnAntenasbyIP.FirstOrDefault().comment != DatosServicio.Nombre)
                        {
                            MessageBox.Show(
                           "Ya se encuentra registrado el ip " + txtIP.Text.Trim() +
                           ", con otro servicio: " + ExisteEnAntenasbyIP.FirstOrDefault().comment +
                           " para antena, en el mikrotik " + DatosMikrotikNuevo.Nombre +
                           " y no esta informado el sistema favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            mikrotik.ActualizarCommentdefirewall(ExisteEnAntenasbyIP.FirstOrDefault().id, txtNombreServicio.Text.Trim());
                            IdInterno = ExisteEnAntenasbyIP.FirstOrDefault().id;
                            EstatusActual = ExisteEnAntenasbyIP.FirstOrDefault().estatus;
                            string IdQueue = mikrotik.VerIdQueue(DatosServicio.Nombre);
                            mikrotik.ActualizarNombreQueue(IdQueue,txtNombreServicio.Text.Trim());
                        }
                    }
                    else
                    {
                        if (CBCambiar.Checked == false)
                        {
                            MessageBox.Show("Favor de seleccionar un comment para el servicio, ya que no se tiene uno asignado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        mikrotik.CrearSimpleQueue(txtNombreServicio.Text.Trim(), txtIP.Text.Trim(), DatosPlanNuevo.Velocidad, txtContraseña.Text.Trim());
                        mikrotik.AgregarAntena(txtContraseña.Text, txtIP.Text.Trim(), txtNombreServicio.Text.Trim(), DatosServicio.Estatus == "Activo" ? false : true);
                        ExisteEnAntenas = new List<Antenas>();
                        ExisteEnAntenas = mikrotik.VerAntenasbyAddress(txtIP.Text.Trim());
                        IdInterno = ExisteEnAntenas.FirstOrDefault().id;
                        EstatusActual = ExisteEnAntenas.FirstOrDefault().estatus;
                    }
                }
                else
                {
                    List<Antenas> ExisteEnAntenasbyIP = new List<Antenas>();
                    ExisteEnAntenasbyIP = mikrotik.VerAntenasbyAddress(txtIP.Text.Trim());
                    if (ExisteEnAntenasbyIP.Count() > 0 && ExisteEnAntenasbyIP.FirstOrDefault().comment != txtNombreServicio.Text.Trim())//No existe en firewall pero si en queue
                    {
                        MessageBox.Show(
                             "Ya se encuentra registrado el ip " + txtIP.Text.Trim() +
                             ", con otro servicio: " + ExisteEnAntenasbyIP.FirstOrDefault().comment +
                             " para antena, en el mikrotik " + DatosMikrotikNuevo.Nombre + " y no esta informado el sistema favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    //Si existes en antena solo actualizaremos datos que sean necesario
                    var Address = ExisteEnAntenas.FirstOrDefault().address;
                    var Velocidad = ExisteEnAntenas.FirstOrDefault().velocidad;
                    string IdQueue = mikrotik.VerIdQueuebyAddress(Address);
                    string IdFire = ExisteEnAntenas.FirstOrDefault().id;
                    EstatusActual = ExisteEnAntenas.FirstOrDefault().estatus;
                    IdInterno = IdFire;
                    if (Address == string.Empty || Velocidad == string.Empty)
                    {
                        MessageBox.Show("Error al actualizar el servicio, revisar que se tenga asignada " +
                            "una ip y velocidad previa, favor de revisar el mikrotik " + DatosMikrotikNuevo.Nombre +
                            ", con el servicio " + txtNombreServicio.Text.Trim()
                            , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (Address != txtIP.Text.Trim())
                    {
                        mikrotik.ActualizarAddressdefirewall(IdFire, txtIP.Text);
                        mikrotik.ActualizarAddressQueue(IdQueue, txtIP.Text);
                    }
                    if(Velocidad != DatosPlanNuevo.Velocidad)
                    {
                        mikrotik.ActualizarVelocidadQueue(IdQueue, DatosPlanNuevo.Velocidad);
                    }
                    if (CBCambiar.Checked)
                        mikrotik.ActualizarCommentdefirewall(IdFire, txtContraseña.Text);
                }
            }
            else
            {
                List<Fibra> ExisteEnFibra = new List<Fibra>();
                ExisteEnFibra = mikrotik.VerFibra(txtNombreServicio.Text.Trim());
                if (ExisteEnFibra.Count() <= 0)
                {
                    //Entonces esta libre para usar
                    List<Fibra> ExisteEnFibrasbyIP = new List<Fibra>();
                    ExisteEnFibrasbyIP = mikrotik.VerFibrabyAddress(txtIP.Text.Trim());
                    if (ExisteEnFibrasbyIP.Count() > 0)//No existe en firewall pero si en queue
                    {
                        if(ExisteEnFibrasbyIP.FirstOrDefault().comment != DatosServicio.Nombre)
                        {
                            MessageBox.Show(
                            "Ya se encuentra registrado el ip " + txtIP.Text.Trim() +
                            ", con otro servicio: " + ExisteEnFibrasbyIP.FirstOrDefault().comment +
                            " para fibra, en el mikrotik " + DatosMikrotikNuevo.Nombre +
                            " y no esta informado el sistema favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            mikrotik.CambiarNombreFibra(ExisteEnFibrasbyIP.FirstOrDefault().id,txtNombreServicio.Text.Trim());
                            IdInterno = ExisteEnFibrasbyIP.FirstOrDefault().id;
                            EstatusActual = ExisteEnFibrasbyIP.FirstOrDefault().estatus;
                        }
                    }
                    else
                    {
                        IdInterno = mikrotik.CrearFibra(txtNombreServicio.Text.Trim(), txtIP.Text.Trim(), DatosPlanNuevo.Nombre, txtContraseña.Text == string.Empty ? "1234" : txtContraseña.Text.Trim());
                        mikrotik.CambiarEstatusFibra(IdInterno, "Activo");
                        EstatusActual = "Inactivo";
                    }                
                }
                else
                {
                    List<Fibra> ExisteEnFibrasbyIP = new List<Fibra> ();
                    ExisteEnFibrasbyIP = mikrotik.VerFibrabyAddress(txtIP.Text.Trim());
                    if (ExisteEnFibrasbyIP.Count() > 0 && ExisteEnFibrasbyIP.FirstOrDefault().comment != txtNombreServicio.Text.Trim())//No existe en firewall pero si en queue
                    {
                        MessageBox.Show(
                             "Ya se encuentra registrado el ip " + txtIP.Text.Trim() +
                             ", con otro servicio: " + ExisteEnFibrasbyIP.FirstOrDefault().comment +
                             " para fibra, en el mikrotik " + DatosMikrotikNuevo.Nombre + 
                             " y no esta informado el sistema favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    //Existe en fibra , entonces actualizamos los datos que sean necesario
                    var IdFibra = ExisteEnFibra.FirstOrDefault().id;
                    IdInterno = IdFibra;
                    EstatusActual = ExisteEnFibra.FirstOrDefault().estatus;
                    var Address = ExisteEnFibra.FirstOrDefault().address;
                    var Velocidad = ExisteEnFibra.FirstOrDefault().velocidad;
                    if (Address == string.Empty || Velocidad == string.Empty)
                    {
                        MessageBox.Show("Error al actualizar el servicio, revisar que se tenga asignada una ip y velocidad previa, " + 
                            "favor de revisar el mikrotik " + DatosMikrotikNuevo.Nombre +
                            ", con el servicio " + txtNombreServicio.Text.Trim()
                            , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (Address != txtIP.Text.Trim())
                    {
                        mikrotik.CambiarIPFibra(IdFibra, txtIP.Text);
                    }
                    if (Velocidad != DatosPlanNuevo.Velocidad)
                    {
                        mikrotik.CambiarPerfilFibra(IdFibra, DatosPlanNuevo.Nombre, DatosPlanNuevo.Velocidad);
                    }
                    if (CBCambiar.Checked)
                        mikrotik.CambiarPasswordFibra(IdFibra, txtContraseña.Text);
                }
            }
            if(DatosServicio.IdMikrotik != IdMikrotikSeleccionado ||
                DatosPlanActual.IsAntena != DatosPlanNuevo.IsAntena)
            {
                if(DatosServicio.IdMikrotik != IdMikrotikSeleccionado)
                {
                    //Si el mikrotik es diferente, entonces eliminamos el servicio del mikrotik original
                    if (mikrotik != null)
                    {
                        await Task.Run(() => mikrotik.Close());
                        mikrotik = null;
                    }
                    mikrotik = new MK(DatosMikrotikActual.IP, Convert.ToInt32(DatosMikrotikActual.Port));
                    bool loginOriginal = await Task.Run(() =>
                    {
                        return mikrotik.ConectarYLogin(DatosMikrotikActual.Usuario, DatosMikrotikActual.Password);
                    });
                    if (loginOriginal == false)
                    {
                        MessageBox.Show("Error en conexión, revisar que el firewall y nat no esten bloqueando " +
                            "los puertos, en el mikrotik " + DatosMikrotikActual.Nombre, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (DatosPlanActual.IsAntena)
                    {
                        List<Antenas> ExisteEnAntenas = new List<Antenas>();
                        ExisteEnAntenas = mikrotik.VerAntenasbyComment(DatosServicio.Nombre.Trim());
                        if(ExisteEnAntenas.Count() > 0)
                        {
                            await mikrotik.EliminarAntena(ExisteEnAntenas.FirstOrDefault().id);
                            //await mikrotik.EliminarAntenabyTarjet(ExisteEnAntenas.FirstOrDefault().address);
                            await mikrotik.EliminarQueuePorNombre(ExisteEnAntenas.FirstOrDefault().comment);
                            //await mikrotik.EliminarQueuePorTarjet(ExisteEnAntenas.FirstOrDefault().address);
                        }
                      
                    }
                    else
                    {
                        List<Fibra> ExisteEnFibra = new List<Fibra>();
                        ExisteEnFibra = mikrotik.VerFibra(DatosServicio.Nombre.Trim());
                        if (ExisteEnFibra.Count() > 0)
                        {
                            await mikrotik.EliminarFibra(ExisteEnFibra.FirstOrDefault().id);
                            //await mikrotik.EliminarFibrabyTarjet(ExisteEnFibra.FirstOrDefault().address);
                        }                        
                    }
                }
            }
        Continuar:            
            ServicioModel usuario = new ServicioModel();
            usuario.Id = Id;
            usuario.IdInterno = IdInterno;
            usuario.Nombre = txtNombreServicio.Text.Trim();
            usuario.Address = txtIP.Text.Trim();
            usuario.IdPlan = IdPlanSeleccionado;
            usuario.IdMikrotik = IdMikrotikSeleccionado;
            usuario.IdPlanOriginal = IdPlanOriginalSeleccionado;
            usuario.IdMikrotikOriginal = IdMikrotikOriginalSeleccionado;
            usuario.Estatus = EstatusActual;
            var r = obj.SaveServicio(usuario).Result;
            if (r)
            {
                if (DatosServicio.IdMikrotik != IdMikrotikSeleccionado
                || DatosServicio.IdPlan != IdPlanSeleccionado
                || CBCambiar.Checked == true
                || txtIP.Text.Trim() != DatosServicio.Address
                || DatosServicio.IdPlanOriginal != IdPlanOriginalSeleccionado
                || DatosServicio.IdMikrotikOriginal != IdMikrotikOriginalSeleccionado)
                {
                    HistorialMovimientosModel H = new HistorialMovimientosModel
                    {
                        Id = 0,
                        Descripcion = "Se realizo una modificación sobre el servicio " + DatosServicio.Nombre +
                        Environment.NewLine +
                        "-Resumen-" + Environment.NewLine +
                        "Datos anteriores:" + Environment.NewLine +
                        "Servicio:" + DatosServicio.Nombre + Environment.NewLine +
                        "IP:" + DatosServicio.Address + Environment.NewLine +
                        "Plan:" + DatosPlanActual.Nombre + Environment.NewLine +
                        "Mikrotik:" + DatosMikrotikActual.Nombre + Environment.NewLine +
                        "Plan Original:" + DatosPlanOriginalActual.Nombre + Environment.NewLine +
                        "Mikrotik Original:" + DatosMikrotikOriginalActual.Nombre + Environment.NewLine +
                        "Datos nuevos:" + Environment.NewLine +
                        "Servicio:" + txtNombreServicio.Text.Trim() + Environment.NewLine +
                        "IP:" + txtIP.Text.Trim() + Environment.NewLine +
                        "Plan:" + DatosPlanNuevo.Nombre + Environment.NewLine +
                        "Mikrotik:" + DatosMikrotikNuevo.Nombre + Environment.NewLine +
                        "Plan Original:" + DatosPlanOriginalNuevo.Nombre + Environment.NewLine +
                        "Mikrotik Original:" + DatosMikrotikOriginalNuevo.Nombre + Environment.NewLine
                        ,
                        Pagina = "Servicio",
                        IdUsuario = IdResponsable,
                        Estatus = false
                    };
                    await obj.SaveHistorialMovimientos(H);
                }
                MessageBox.Show("Servicio actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error al actualizar el servicio, favor de revisar la información.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}