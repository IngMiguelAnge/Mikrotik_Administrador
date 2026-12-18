using GMap.NET.MapProviders;
using Mikrotik_Administrador.Catalogos;
using Mikrotik_Administrador.Class;
using Mikrotik_Administrador.Data;
using Mikrotik_Administrador.Items;
using Mikrotik_Administrador.Model;
using Mikrotik_Administrador.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace Mikrotik_Administrador
{
    public partial class ServiciosCliente : Form
    {
        MK mikrotik;
        public int IdCliente { get; set; }
        public int IdResponsable { get; set; }
        public string NombreCliente { get; set; }
        public ServiciosCliente()
        {
            InitializeComponent();
        }

        private void ServiciosCliente_Load(object sender, EventArgs e)
        {
            BuscarServicios();
        }
        public void CrearGridView()
        {
            DGVServicios.Columns.Clear();
            DGVServicios.AutoGenerateColumns = false;
            DGVServicios.EnableHeadersVisualStyles = false;
            // --- ESTILO DE LOS TÍTULOS (HEADERS) CON TU AZUL LOGO ---
            DGVServicios.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            DGVServicios.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGVServicios.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            // --- ESTILO GENERAL DE LAS CELDAS DE TEXTO ---
            DGVServicios.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            DGVServicios.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(194, 196, 205);
            DGVServicios.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            // --- ESTILO EXCLUSIVO PARA LOS BOTONES DENTRO DEL GRID ---
            System.Windows.Forms.DataGridViewCellStyle estiloBotones = new System.Windows.Forms.DataGridViewCellStyle();
            estiloBotones.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            estiloBotones.ForeColor = System.Drawing.Color.White;
            estiloBotones.SelectionBackColor = System.Drawing.Color.FromArgb(20, 34, 110);
            estiloBotones.SelectionForeColor = System.Drawing.Color.White;
            estiloBotones.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "Id",
                DataPropertyName = "Id",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdInterno",
                HeaderText = "IdInterno",
                DataPropertyName = "IdInterno",
                Visible = false,
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
                HeaderText = "Servicio",
                DataPropertyName = "Usuario",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Address",
                HeaderText = "IP",
                DataPropertyName = "Address",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estatus",
                HeaderText = "Estatus",
                DataPropertyName = "Estatus",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdPlan",
                HeaderText = "IdPlan",
                DataPropertyName = "IdPlan",
                ReadOnly = true,
                Visible = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdPlanOriginal",
                HeaderText = "IdPlanOriginal",
                DataPropertyName = "IdPlanOriginal",
                ReadOnly = true,
                Visible = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Plan",
                HeaderText = "Plan",
                DataPropertyName = "Plan",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UploadDownload",
                HeaderText = "UploadDownload",
                DataPropertyName = "UploadDownload",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdMikrotik",
                HeaderText = "IdMikrotik",
                DataPropertyName = "IdMikrotik",
                ReadOnly = true,
                Visible = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Mikrotik",
                HeaderText = "Mikrotik",
                DataPropertyName = "Mikrotik",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IdCliente",
                HeaderText = "IdCliente",
                DataPropertyName = "IdCliente",
                ReadOnly = true,
                Visible = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Titular",
                HeaderText = "Titular",
                DataPropertyName = "Titular",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DGVServicios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Tipo",
                HeaderText = "Tipo",
                DataPropertyName = "Tipo",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
            DataGridViewButtonColumn btnOpciones = new DataGridViewButtonColumn
            {
                Name = "btnOpciones",
                HeaderText = "Acción",
                Text = "Opciones",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = estiloBotones
            };
            DGVServicios.Columns.Add(btnOpciones);
            DGVServicios.AllowUserToAddRows = false;
        }
        public void BuscarServicios()
        {
            CrearGridView();
            progressBar1.Style = ProgressBarStyle.Marquee; // La barra empieza a moverse sola
            progressBar1.MarqueeAnimationSpeed = 30; // Velocidad de la animación

            try
            {
                AppRepository obj = new AppRepository();
                var lista = obj.GetUsuariosMikrotiksByIdCliente(IdCliente).Result;
                var listaFinal = lista?.ToList() ?? new List<ListUsuariosGeneralModel>();
                DGVServicios.DataSource = new SortableBindingList<ListUsuariosGeneralModel>(listaFinal);

                if (DGVServicios.Columns["IdPlan"] != null)
                {
                    DGVServicios.Columns["IdPlan"].Visible = false;
                }
                if (DGVServicios.Columns["IdPlanOriginal"] != null)
                {
                    DGVServicios.Columns["IdPlanOriginal"].Visible = false;
                }
                if (DGVServicios.Columns["IdMikrotik"] != null)
                {
                    DGVServicios.Columns["IdMikrotik"].Visible = false;
                }
                if (DGVServicios.Columns["IdCliente"] != null)
                {
                    DGVServicios.Columns["IdCliente"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar1.Style = ProgressBarStyle.Blocks;
                progressBar1.Value = 0;
            }
        }

        private async void DGVServicios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evitar errores si hacen click en el encabezado
            if (e.RowIndex < 0) return;
            int Id = (int)DGVServicios.Rows[e.RowIndex].Cells["Id"].Value;
            string Estatus = (string)DGVServicios.Rows[e.RowIndex].Cells["Estatus"].Value;
            int IdMikrotik = (int)DGVServicios.Rows[e.RowIndex].Cells["IdMikrotik"].Value;

            string IPAddress = (string)DGVServicios.Rows[e.RowIndex].Cells["Address"].Value;
            switch (DGVServicios.Columns[e.ColumnIndex].Name)
            {
                case "btnOpciones":
                    Programar pr = new Programar();
                    pr.Buscar = "ServiciosCliente";
                    pr.ShowDialog();
                    switch (pr.SePrograma)
                    {
                        case "Eliminar":
                            DialogResult resultado = MessageBox.Show("Esta por eliminar al servicio, esto afectara directamente al mikrotik, pero quedara registrado en el sistema. ¿Quiere continuar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
                            if (resultado == DialogResult.No)
                            {
                                return;
                            }
                            AppRepository obje = new AppRepository();
                            var DatosServicioe = obje.GetUsuariosMikrotiksById(Id).Result;
                            var DatosMikrotikActuale = obje.GetMikrotikById(DatosServicioe.IdMikrotik).Result;
                            var DatosPlanActuale = obje.GetPlanById(DatosServicioe.IdPlan).Result;
                            if (mikrotik != null)
                            {
                                await Task.Run(() => mikrotik.Close());
                                mikrotik = null;
                            }
                            mikrotik = new MK(DatosMikrotikActuale.IP, Convert.ToInt32(DatosMikrotikActuale.Port));
                            bool logine = await Task.Run(() =>
                            {
                                return mikrotik.ConectarYLogin(DatosMikrotikActuale.Usuario, DatosMikrotikActuale.Password);
                            });
                            if (logine == false)
                            {
                                MessageBox.Show("Error en conexión, revisar que el firewall y nat no esten bloqueando " +
                                    "los puertos, en el mikrotik " + DatosMikrotikActuale.Nombre, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            string IdInternoe = DatosServicioe.IdInterno;
                            string EstatusActuale = DatosServicioe.Estatus;
                            if (DatosPlanActuale.IsAntena)
                            {
                                List<Antenas> ExisteEnAntenase = new List<Antenas>();
                                ExisteEnAntenase = mikrotik.VerAntenasbyComment(DatosServicioe.Nombre);
                                if (ExisteEnAntenase.Count() > 0)
                                {
                                    //Si existe solo hay que desactivarlo
                                    IdInternoe = ExisteEnAntenase.FirstOrDefault().id;
                                    EstatusActuale = "Eliminado";
                                    await mikrotik.EliminarAntena(ExisteEnAntenase.FirstOrDefault().id);
                                    await mikrotik.EliminarQueuePorNombre(ExisteEnAntenase.FirstOrDefault().comment);
                                }
                            }
                            else
                            {
                                List<Fibra> ExisteEnFibrae = new List<Fibra>();
                                ExisteEnFibrae = mikrotik.VerFibra(DatosServicioe.Nombre.Trim());
                                if (ExisteEnFibrae.Count() > 0)
                                {
                                    //Si existe solo hay que eliminarlo
                                    IdInternoe = ExisteEnFibrae.FirstOrDefault().id;
                                    EstatusActuale = "Eliminado";
                                    await mikrotik.EliminarFibra(ExisteEnFibrae.FirstOrDefault().id);
                                }
                            }
                            ServicioModel usuarioe = new ServicioModel();
                            usuarioe.Id = Id;
                            usuarioe.IdInterno = IdInternoe;
                            usuarioe.Nombre = DatosServicioe.Nombre.Trim();
                            usuarioe.Address = DatosServicioe.Address.Trim();
                            usuarioe.IdPlan = DatosServicioe.IdPlan;
                            usuarioe.IdMikrotik = DatosServicioe.IdMikrotik;
                            usuarioe.IdPlanOriginal = DatosServicioe.IdPlanOriginal;
                            usuarioe.IdMikrotikOriginal = DatosServicioe.IdMikrotikOriginal;
                            usuarioe.Estatus = EstatusActuale;
                            var re = obje.SaveServicio(usuarioe).Result;
                            if (re)
                            {
                                HistorialMovimientosModel H = new HistorialMovimientosModel
                                {
                                    Id = 0,
                                    Descripcion = "Se elimino el servicio con los datos" +
                                    Environment.NewLine +
                                    "Servicio:" + DatosServicioe.Nombre + Environment.NewLine +
                                    "IP:" + DatosServicioe.Address + Environment.NewLine +
                                    "Plan:" + DatosPlanActuale.Nombre + Environment.NewLine +
                                    "Mikrotik:" + DatosMikrotikActuale.Nombre + Environment.NewLine
                                    ,
                                    Pagina = "ServiciosCliente",
                                    IdUsuario = IdResponsable,
                                    Estatus = false
                                };
                                await obje.SaveHistorialMovimientos(H);

                                MessageBox.Show("Servicio actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                BuscarServicios();
                            }
                            else
                            {
                                MessageBox.Show("Error al actualizar el servicio, favor de revisar la información.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            break;
                        case "Desactivar":
                            AppRepository objd = new AppRepository();
                            var DatosServiciod = objd.GetUsuariosMikrotiksById(Id).Result;
                            var DatosMikrotikActuald = objd.GetMikrotikById(DatosServiciod.IdMikrotik).Result;
                            var DatosPlanActuald = objd.GetPlanById(DatosServiciod.IdPlan).Result;
                            if (mikrotik != null)
                            {
                                await Task.Run(() => mikrotik.Close());
                                mikrotik = null;
                            }
                            mikrotik = new MK(DatosMikrotikActuald.IP, Convert.ToInt32(DatosMikrotikActuald.Port));
                            bool logind = await Task.Run(() =>
                            {
                                return mikrotik.ConectarYLogin(DatosMikrotikActuald.Usuario, DatosMikrotikActuald.Password);
                            });
                            if (logind == false)
                            {
                                MessageBox.Show("Error en conexión, revisar que el firewall y nat no esten bloqueando " +
                                    "los puertos, en el mikrotik " + DatosMikrotikActuald.Nombre, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            string IdInternod = DatosServiciod.IdInterno;
                            string EstatusActuald = DatosServiciod.Estatus;
                            if (DatosPlanActuald.IsAntena)
                            {
                                List<Antenas> ExisteEnAntenasd = new List<Antenas>();
                                ExisteEnAntenasd = mikrotik.VerAntenasbyComment(DatosServiciod.Nombre);
                                if (ExisteEnAntenasd.Count() <= 0)
                                {
                                    //No existe entonces hay que informar al usuario                                  
                                    MessageBox.Show(
                                         "No se encuentra registrado el servicio " + DatosServiciod.Nombre.Trim() +
                                         " para antena, en el mikrotik " + DatosMikrotikActuald.Nombre +
                                         " y no esta informado el sistema favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                else
                                {
                                    //Si existe solo hay que desactivarlo
                                    IdInternod = ExisteEnAntenasd.FirstOrDefault().id;
                                    EstatusActuald = "Inactivo";
                                    mikrotik.CambiarEstatusAntena(IdInternod, "Activo");
                                    mikrotik.CambiarEstatusQueues(DatosServiciod.Nombre, "Activo");
                                }
                            }
                            else
                            {
                                List<Fibra> ExisteEnFibrad = new List<Fibra>();
                                ExisteEnFibrad = mikrotik.VerFibra(DatosServiciod.Nombre.Trim());
                                if (ExisteEnFibrad.Count() <= 0)
                                {
                                    MessageBox.Show(
                                         "No se encuentra registrado el servicio" + DatosServiciod.Nombre.Trim() +
                                         " para fibra, en el mikrotik " + DatosMikrotikActuald.Nombre +
                                         " y no esta informado el sistema favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                else
                                {
                                    //Si existe solo hay que desactivarlo
                                    IdInternod = ExisteEnFibrad.FirstOrDefault().id;
                                    EstatusActuald = "Inactivo";
                                    mikrotik.CambiarEstatusFibra(IdInternod, "Activo");
                                }
                            }
                            ServicioModel usuariod = new ServicioModel();
                            usuariod.Id = Id;
                            usuariod.IdInterno = IdInternod;
                            usuariod.Nombre = DatosServiciod.Nombre.Trim();
                            usuariod.Address = DatosServiciod.Address.Trim();
                            usuariod.IdPlan = DatosServiciod.IdPlan;
                            usuariod.IdMikrotik = DatosServiciod.IdMikrotik;
                            usuariod.IdPlanOriginal = DatosServiciod.IdPlanOriginal;
                            usuariod.IdMikrotikOriginal = DatosServiciod.IdMikrotikOriginal;
                            usuariod.Estatus = EstatusActuald;
                            var rd = objd.SaveServicio(usuariod).Result;
                            if (rd)
                            {
                                HistorialMovimientosModel H = new HistorialMovimientosModel
                                {
                                    Id = 0,
                                    Descripcion = "Se desactivo el servicio con los datos" +
                                 Environment.NewLine +
                                 "Servicio:" + DatosServiciod.Nombre + Environment.NewLine +
                                 "IP:" + DatosServiciod.Address + Environment.NewLine +
                                 "Plan:" + DatosPlanActuald.Nombre + Environment.NewLine +
                                 "Mikrotik:" + DatosMikrotikActuald.Nombre + Environment.NewLine
                                 ,
                                    Pagina = "ServiciosCliente",
                                    IdUsuario = IdResponsable,
                                    Estatus = false
                                };
                                await objd.SaveHistorialMovimientos(H);

                                MessageBox.Show("Servicio actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                BuscarServicios();
                            }
                            else
                            {
                                MessageBox.Show("Error al actualizar el servicio, favor de revisar la información.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            break;
                        case "Activar/Reactivar":
                            AppRepository objs = new AppRepository();
                            var list = objs.GetExistMensualidadesbyUserM(Id).Result;
                            if (list == null || list.Count() <= 0)
                            {
                                IniciarPagos ini = new IniciarPagos();
                                ini.IdMensualidad = 0;
                                ini.IdUsuarioM = Id;
                                ini.IdResponsable = IdResponsable;
                                if (ini.ShowDialog() != DialogResult.OK)
                                { return; }
                            }
                            var DatosServicio = objs.GetUsuariosMikrotiksById(Id).Result;
                            var DatosMikrotikActual = objs.GetMikrotikById(DatosServicio.IdMikrotik).Result;
                            var DatosPlanActual = objs.GetPlanById(DatosServicio.IdPlan).Result;
                            string Comment = string.Empty;
                            if (DatosPlanActual.IsAntena)
                            {
                                var listacomments = await Task.Run(() => objs.GetCommentsbyIdMikrotik(DatosServicio.IdMikrotik));
                                if (listacomments.Where(x => x.Estatus == "Activo").ToList().Count == 0)
                                {
                                    MessageBox.Show("No se encontraron commments activos en el mikrotik seleccionado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                Programar pro = new Programar();
                                pro.listComments = listacomments.Where(x => x.Estatus == "Activo").ToList();
                                pro.ShowDialog();
                                if (pr.SePrograma == string.Empty)
                                {
                                    MessageBox.Show("No se selecciono un comment para el servicio a crear, favor de seleccionar uno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                Comment = pro.SePrograma;
                            }
                            if (mikrotik != null)
                            {
                                await Task.Run(() => mikrotik.Close());
                                mikrotik = null;
                            }
                            mikrotik = new MK(DatosMikrotikActual.IP, Convert.ToInt32(DatosMikrotikActual.Port));
                            bool login = await Task.Run(() =>
                            {
                                return mikrotik.ConectarYLogin(DatosMikrotikActual.Usuario, DatosMikrotikActual.Password);
                            });
                            if (login == false)
                            {
                                MessageBox.Show("Error en conexión, revisar que el firewall y nat no esten bloqueando " +
                                    "los puertos, en el mikrotik " + DatosMikrotikActual.Nombre, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            var buscarServicio = objs.GetUsuariosMikrotiksByIP(DatosServicio.Address, DatosServicio.IdMikrotik,
                            DatosPlanActual.IsAntena).Result.Where(x => x.Estatus != "Eliminado").FirstOrDefault();
                            if (buscarServicio != null && buscarServicio.Id != Id)
                            {
                                MessageBox.Show("La IP del servicio ya existe en el mikrotik seleccionado con el servicio:"
                                    + buscarServicio.Usuario +
                                    ", favor de cambiarlo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            string IdInterno = DatosServicio.IdInterno;
                            string EstatusActual = DatosServicio.Estatus;
                            if (DatosPlanActual.IsAntena)
                            {
                                List<Antenas> ExisteEnAntenas = new List<Antenas>();
                                ExisteEnAntenas = mikrotik.VerAntenasbyComment(DatosServicio.Nombre);
                                if (ExisteEnAntenas.Count() <= 0)
                                {
                                    //No existe entonces hay que reactivarlo
                                    List<Antenas> ExisteEnAntenasbyIP = new List<Antenas>();
                                    ExisteEnAntenasbyIP = mikrotik.VerAntenasbyAddress(DatosServicio.Address);
                                    if (ExisteEnAntenasbyIP.Count() > 0)//No existe en firewall pero si en queue
                                    {
                                        MessageBox.Show(
                                             "Ya se encuentra registrado el ip " + DatosServicio.Address.Trim() +
                                             ", con otro servicio: " + ExisteEnAntenasbyIP.FirstOrDefault().comment +
                                             " para antena, en el mikrotik " + DatosMikrotikActual.Nombre +
                                             " y no esta informado el sistema favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }
                                    mikrotik.CrearSimpleQueue(DatosServicio.Nombre.Trim(), DatosServicio.Address.Trim(), DatosPlanActual.Velocidad, Comment.Trim());
                                    mikrotik.AgregarAntena(Comment.Trim(), DatosServicio.Address.Trim(), DatosServicio.Nombre.Trim(), false);
                                    ExisteEnAntenas = new List<Antenas>();
                                    ExisteEnAntenas = mikrotik.VerAntenasbyAddress(DatosServicio.Address.Trim());
                                    IdInterno = ExisteEnAntenas.FirstOrDefault().id;
                                    EstatusActual = ExisteEnAntenas.FirstOrDefault().estatus;
                                }
                                else
                                {
                                    //Si existe solo hay que activarlo
                                    IdInterno = ExisteEnAntenas.FirstOrDefault().id;
                                    EstatusActual = "Activo";
                                    mikrotik.CambiarEstatusAntena(IdInterno, "Inactivo");
                                    mikrotik.CambiarEstatusQueues(DatosServicio.Nombre, "Inactivo");
                                }
                            }
                            else
                            {
                                List<Fibra> ExisteEnFibra = new List<Fibra>();
                                ExisteEnFibra = mikrotik.VerFibra(DatosServicio.Nombre.Trim());
                                if (ExisteEnFibra.Count() <= 0)
                                {
                                    //No existe entonces hay que reactivarlo;
                                    List<Fibra> ExisteEnFibrasbyIP = new List<Fibra>();
                                    ExisteEnFibrasbyIP = mikrotik.VerFibrabyAddress(DatosServicio.Address.Trim());
                                    if (ExisteEnFibrasbyIP.Count() > 0)
                                    {
                                        MessageBox.Show(
                                             "Ya se encuentra registrado el ip " + DatosServicio.Address.Trim() +
                                             ", con otro servicio: " + ExisteEnFibrasbyIP.FirstOrDefault().comment +
                                             " para fibra, en el mikrotik " + DatosMikrotikActual.Nombre +
                                             " y no esta informado el sistema favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }
                                    IdInterno = mikrotik.CrearFibra(DatosServicio.Nombre.Trim(), DatosServicio.Address.Trim(),
                                        DatosPlanActual.Nombre, "1234");
                                    mikrotik.CambiarEstatusFibra(IdInterno, "Inactivo");
                                    EstatusActual = "Activo";
                                }
                                else
                                {
                                    //Si existe solo hay que activarlo
                                    IdInterno = ExisteEnFibra.FirstOrDefault().id;
                                    EstatusActual = "Activo";
                                    mikrotik.CambiarEstatusFibra(IdInterno, "Inactivo");
                                }
                            }
                            ServicioModel usuario = new ServicioModel();
                            usuario.Id = Id;
                            usuario.IdInterno = IdInterno;
                            usuario.Nombre = DatosServicio.Nombre.Trim();
                            usuario.Address = DatosServicio.Address.Trim();
                            usuario.IdPlan = DatosServicio.IdPlan;
                            usuario.IdMikrotik = DatosServicio.IdMikrotik;
                            usuario.IdPlanOriginal = DatosServicio.IdPlanOriginal;
                            usuario.IdMikrotikOriginal = DatosServicio.IdMikrotikOriginal;
                            usuario.Estatus = EstatusActual;
                            var r = objs.SaveServicio(usuario).Result;
                            if (r)
                            {
                                HistorialMovimientosModel H = new HistorialMovimientosModel
                                {
                                    Id = 0,
                                    Descripcion = "Se activo/reactivo el servicio con los datos" +
                                 Environment.NewLine +
                                 "Servicio:" + DatosServicio.Nombre + Environment.NewLine +
                                 "IP:" + DatosServicio.Address + Environment.NewLine +
                                 "Plan:" + DatosPlanActual.Nombre + Environment.NewLine +
                                 "Mikrotik:" + DatosMikrotikActual.Nombre + Environment.NewLine
                                 ,
                                    Pagina = "ServiciosCliente",
                                    IdUsuario = IdResponsable,
                                    Estatus = false
                                };
                                await objs.SaveHistorialMovimientos(H);

                                MessageBox.Show("Servicio actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                BuscarServicios();
                            }
                            else
                            {
                                MessageBox.Show("Error al actualizar el servicio, favor de revisar la información.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            break;
                        case "Suspensiones":
                            Suspensiones sus = new Suspensiones();
                            sus.IdUsuarioM = Id;
                            sus.IdResponsable = IdResponsable;
                            sus.ShowDialog();
                            break;
                        case "Instalaciones":
                            Instalaciones inst = new Instalaciones();
                            inst.IdUsuarioM = Id;
                            inst.IP = IPAddress;
                            inst.ShowDialog();
                            break;
                        case "Extras":
                            Extras ext = new Extras();
                            ext.IdUsuarioM = Id;
                            ext.IdResponsable = IdResponsable;
                            ext.Ocultar = false;
                            ext.ShowDialog();
                            break;
                        case "Cambios":
                            TiempoDefinido TD = new TiempoDefinido();
                            TD.Id = 0;
                            TD.IdUsuarioM = Id;
                            TD.ShowDialog();
                            if (TD.DialogResult == DialogResult.OK)
                            {
                                AppRepository obj = new AppRepository();
                                var mensualidadAfectadas = await obj.GetMensualidadesAfectadas(Id, TD.FechaInicio, TD.FechaFin);
                                foreach (var mens in mensualidadAfectadas)
                                {
                                    // Para CADA mensualidad afectada (ej. su propio FechaInicio y FechaLimite), 
                                    // recalculamos sus tramos limpios
                                    var tramosCalculados = await CalcularTramosMensualidadAsync(Id, mens.FechaInicio, mens.FechaLimite);

                                    // Sumamos el costo total de los tramos que cayeron dentro de esta mensualidad
                                    decimal costoTotalMensualidad = tramosCalculados.Sum(t => t.Costo);

                                    // Actualizamos el costo final de ESTA mensualidad en la base de datos
                                    mens.Mensualidad = costoTotalMensualidad;
                                    await obj.SaveMensualidad(mens);
                                }
                                BuscarServicios();
                            }
                            break;
                        case "Domicilio":
                            Ubicacion u = new Ubicacion();
                            u.IdUsuario = Id;
                            u.IdMikrotik = IdMikrotik;
                            u.Show();
                            break;
                        case "Editar":
                            Servicio servicio = new Servicio();
                            servicio.IdResponsable = IdResponsable;
                            servicio.Id = Id;
                            servicio.Tipo = (string)DGVServicios.Rows[e.RowIndex].Cells["Tipo"].Value;
                            servicio.Show();
                            BuscarServicios();
                            break;
                    }
                    break;
            }
        }
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            PreregistroCliente m = new PreregistroCliente();
            m.IdCliente = IdCliente;
            m.IdResponsable = IdResponsable;
            m.ShowDialog();
            BuscarServicios();
        }
        public async Task<List<ListDetallesMensualidadModel>> CalcularTramosMensualidadAsync(int idUsuarioM, DateTime desde, DateTime hasta)
        {
            AppRepository obj = new AppRepository();
            var Detalles = await obj.GetTiempoCambioforDetalles(idUsuarioM, desde, hasta);
            if (Detalles == null || !Detalles.Any())
            {
                return new List<ListDetallesMensualidadModel>();
            }

            List<ListDetallesMensualidadModel> ListDestalles = new List<ListDetallesMensualidadModel>();

            var usuarioMikrotik = await obj.GetUsuariosMikrotiksById(idUsuarioM);
            var planBasePeriodo = await obj.GetPlanById(usuarioMikrotik.IdPlanOriginal);
            string nombrePlanActual = planBasePeriodo != null ? planBasePeriodo.Nombre : "Plan Base";
            decimal precioPlanActual = planBasePeriodo != null ? planBasePeriodo.Precio : 0m;

            var cambioAnterior = Detalles
                .Where(x => x.FechaFin < desde && x.Estatus != "Cancelado")
                .OrderByDescending(x => x.FechaFin)
                .FirstOrDefault();

            if (cambioAnterior != null)
            {
                var planAnt = await obj.GetPlanById(cambioAnterior.IdPlanOriginal);
                if (planAnt != null)
                {
                    nombrePlanActual = planAnt.Nombre;
                    precioPlanActual = planAnt.Precio;
                }
            }

            var cambiosOrdenados = Detalles
                .Where(x => x.FechaInicio <= hasta && x.FechaFin >= desde && x.Estatus != "Cancelado")
                .OrderBy(x => x.FechaInicio)
                .ToList();

            DateTime cursor = desde;

            foreach (var cambio in cambiosOrdenados)
            {
                if (cursor < cambio.FechaInicio)
                {
                    DateTime finTramoBase = cambio.FechaInicio.AddDays(-1);
                    if (finTramoBase > hasta) finTramoBase = hasta;

                    if (cursor <= finTramoBase)
                    {
                        int diasBase = (int)(finTramoBase - cursor).TotalDays + 1;
                        decimal costoBase = RedondearMontoFinanciero(diasBase * (precioPlanActual / 30.0m));

                        ListDestalles.Add(new ListDetallesMensualidadModel
                        {
                            Id = 0, // O el Id de la mensualidad base correspondiente si lo manejas
                            FechaInicio = cursor,
                            FechaFin = finTramoBase,
                            Estatus = "Activo",
                            Plan = nombrePlanActual,
                            Costo = costoBase
                        });
                    }
                    cursor = cambio.FechaInicio;
                }

                DateTime inicioCambioEfectivo = cursor > cambio.FechaInicio ? cursor : cambio.FechaInicio;
                DateTime finCambioEfectivo = hasta < cambio.FechaFin ? hasta : cambio.FechaFin;

                if (inicioCambioEfectivo <= finCambioEfectivo)
                {
                    int diasCambio = (int)(finCambioEfectivo - inicioCambioEfectivo).TotalDays + 1;
                    var planNuevo = await obj.GetPlanById(cambio.IdPlan);
                    decimal precioPlanNuevo = planNuevo != null ? planNuevo.Precio : 0m;
                    decimal costoCambio = RedondearMontoFinanciero(diasCambio * (precioPlanNuevo / 30.0m));

                    ListDestalles.Add(new ListDetallesMensualidadModel
                    {
                        Id = cambio.Id, // ID del cambio / mensualidad a afectar
                        FechaInicio = inicioCambioEfectivo,
                        FechaFin = finCambioEfectivo,
                        Estatus = cambio.Estatus,
                        Plan = cambio.Plan,
                        Costo = costoCambio
                    });

                    cursor = finCambioEfectivo.AddDays(1);
                }

                var planOrigCambio = await obj.GetPlanById(cambio.IdPlanOriginal);
                if (planOrigCambio != null)
                {
                    nombrePlanActual = planOrigCambio.Nombre;
                    precioPlanActual = planOrigCambio.Precio;
                }
            }

            if (cursor <= hasta)
            {
                DateTime fechaFinTramoFinal = hasta;
                if (cursor <= fechaFinTramoFinal)
                {
                    int diasFinales = (int)(fechaFinTramoFinal - cursor).TotalDays + 1;
                    decimal costoFinal = RedondearMontoFinanciero(diasFinales * (precioPlanActual / 30.0m));

                    ListDestalles.Add(new ListDetallesMensualidadModel
                    {
                        Id = 0,
                        FechaInicio = cursor,
                        FechaFin = fechaFinTramoFinal,
                        Estatus = "Activo",
                        Plan = nombrePlanActual,
                        Costo = costoFinal
                    });
                }
            }

            return ListDestalles;
        }
        private decimal RedondearMontoFinanciero(decimal monto)
        {
            decimal parteEntera = Math.Floor(monto);
            decimal parteDecimal = monto - parteEntera;

            if (parteDecimal > 0.00m && parteDecimal < 0.30m)
                return parteEntera;
            else if (parteDecimal >= 0.30m && parteDecimal <= 0.50m)
                return parteEntera + 0.50m;
            else if (parteDecimal > 0.50m)
                return parteEntera + 1.00m;

            return parteEntera;
        }
    }
}
