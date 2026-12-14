using GMap.NET;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Mikrotik_Administrador.Class;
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
using System.Net;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mikrotik_Administrador.Catalogos
{
    public partial class PreregistroCliente : Form
    {
        public int IdCliente { get; set; }
        public int IdResponsable { get; set; }
        MK mikrotik;
        private bool Confirmado = false;
        GMarkerGoogle marcador;
        GMapOverlay capaMarcadores;
        public PreregistroCliente()
        {
            InitializeComponent();
        }

        private void btnLupa_Click(object sender, EventArgs e)
        {
            Mapa m = new Mapa();
            if(txtLongitud.Text.Trim() == string.Empty 
               ||
               txtLatitud.Text.Trim() == string.Empty)
            {
                MessageBox.Show("Se requiere los datos de latitud y longitud", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            m.Latitud = txtLatitud.Text;
            m.Longitud = txtLongitud.Text;
            if (m.ShowDialog() == DialogResult.OK)
            {
                txtLatitud.Text = m.Latitud;
                txtLongitud.Text = m.Longitud;
                BuscarPorCoordenadas(Convert.ToDecimal(txtLatitud.Text), Convert.ToDecimal(txtLongitud.Text));
            }
        }
        private void btnBuscarCoordenadas_Click(object sender, EventArgs e)
        {
            if ((string.IsNullOrWhiteSpace(txtDireccionOficial.Text)
               && CBCoordendadas.Checked == false)
               || ((string.IsNullOrWhiteSpace(txtLatitud.Text) ||
               string.IsNullOrWhiteSpace(txtLongitud.Text))
               && CBCoordendadas.Checked == true)
               )
            {
                MessageBox.Show("Por favor, ingresa una dirección o coordenadas para buscar.", "Datos insuficientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 1. Cambiar cursor a espera
            this.Cursor = Cursors.WaitCursor;
            btnBuscarCoordenadas.Enabled = false;
            btnLupa.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelarDireccion.Enabled = false;
            btnAceptarUbicacion.Enabled = false;

            try
            {
                if (!string.IsNullOrWhiteSpace(txtDireccionOficial.Text) && CBCoordendadas.Checked == false)
                    BuscarPorDireccion(txtDireccionOficial.Text);
                if (!string.IsNullOrWhiteSpace(txtLatitud.Text) && !string.IsNullOrWhiteSpace(txtLongitud.Text) && CBCoordendadas.Checked == true)
                    BuscarPorCoordenadas(Convert.ToDecimal(txtLatitud.Text),
                    Convert.ToDecimal(txtLongitud.Text));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error revisar sus coordenadas " + ex.Message);
            }
            finally
            {
                // 2. Regresar cursor a la normalidad aunque haya error
                this.Cursor = Cursors.Default;
                if (txtLatitud.Text != string.Empty)
                {
                    btnAceptarUbicacion.Enabled = true;
                }
                else
                {
                    Confirmado = false;
                }
                btnBuscarCoordenadas.Enabled = true;
                btnLupa.Enabled = true;
                btnGuardar.Enabled = Confirmado;
                btnCancelarDireccion.Enabled = Confirmado;
            }
        }
        public void BuscarPorDireccion(string direccionBuscada)
        {
            PointLatLng? pos = BuscarEnOpenStreetMap(direccionBuscada);

            if (pos.HasValue)
            {
                if (marcador != null)
                {
                    marcador.Position = pos.Value;
                    Obtenerdireccion();
                }

                //Llenar tus cuadros de texto
                txtLatitud.Text = pos.Value.Lat.ToString();
                txtLongitud.Text = pos.Value.Lng.ToString();
            }
            else
            {
                MessageBox.Show("No se encontró: '" + direccionBuscada + "'. Intenta ser más específico (ej: Huixcolotla, Puebla, Mexico).", "Sin resultados");
            }
        }
        private PointLatLng? BuscarEnOpenStreetMap(string direccion)
        {
            try
            {
                // OpenStreetMap requiere un User-Agent para no bloquear la búsqueda
                WebClient client = new WebClient();
                client.Encoding = System.Text.Encoding.UTF8;
                client.Headers.Add("user-agent", "MiAppMikrotik/1.0 (administrador@correo.com)");

                // Creamos la URL de búsqueda (Nominatim)
                string url = $"https://nominatim.openstreetmap.org/search?format=json&q={Uri.EscapeDataString(direccion)}&limit=1";

                string json = client.DownloadString(url);

                // Si no hay resultados, el JSON viene como "[]"
                if (json.Length < 10) return null;

                // Para no instalar librerías de JSON extras, buscamos las coordenadas con texto (sucio pero efectivo)
                int latStart = json.IndexOf("\"lat\":\"") + 7;
                int latEnd = json.IndexOf("\"", latStart);
                string latStr = json.Substring(latStart, latEnd - latStart);

                int lonStart = json.IndexOf("\"lon\":\"") + 7;
                int lonEnd = json.IndexOf("\"", lonStart);
                string lonStr = json.Substring(lonStart, lonEnd - lonStart);

                double lat = double.Parse(latStr, System.Globalization.CultureInfo.InvariantCulture);
                double lon = double.Parse(lonStr, System.Globalization.CultureInfo.InvariantCulture);

                return new PointLatLng(lat, lon);
            }
            catch
            {
                return null;
            }
        }
        private void BuscarPorCoordenadas(decimal latitud, decimal longitud)
        {
            try
            {
                if (double.TryParse(txtLatitud.Text, out double lat) && double.TryParse(txtLongitud.Text, out double lng))
                {
                    PointLatLng pos = new PointLatLng(lat, lng);

                    if (marcador != null)
                    {
                        marcador.Position = pos;
                        Obtenerdireccion();
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, ingresa coordenadas numéricas válidas.", "Error de formato");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al posicionar las coordenadas: " + ex.Message);
            }
        }
        public void Obtenerdireccion()
        {
            // Obtenemos la dirección de la posición final del marcador
            string calleEncontrada = ObtenerCalleDesdeCoordenadas(marcador.Position.Lat, marcador.Position.Lng);

            // Lo ponemos en tu TextBox de dirección
            txtDireccionSugerida.Text = calleEncontrada;
            btnAceptarUbicacion.Enabled = true;
        }
        private string ObtenerCalleDesdeCoordenadas(double lat, double lon)
        {
            try
            {
                WebClient client = new WebClient();
                client.Encoding = System.Text.Encoding.UTF8;

                client.Headers.Add("user-agent", "MiAppMikrotik/1.0");

                string url = string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    "https://nominatim.openstreetmap.org/reverse?format=json&lat={0}&lon={1}&zoom=18&addressdetails=1", lat, lon);

                string json = client.DownloadString(url);

                if (json.Contains("\"display_name\":\""))
                {
                    int start = json.IndexOf("\"display_name\":\"") + 16;
                    int end = json.IndexOf("\"", start);
                    string direccionCompleta = json.Substring(start, end - start);

                    // Unescape para manejar los \u00f3 etc, y ahora con UTF8 se verá perfecto
                    return System.Text.RegularExpressions.Regex.Unescape(direccionCompleta);
                }
                return "Dirección no encontrada";
            }
            catch
            {
                return "Error al obtener dirección";
            }
        }

        private void btnAceptarUbicacion_Click(object sender, EventArgs e)
        {
            if (txtDireccionSugerida.Text.Trim() == string.Empty)
            {
                MessageBox.Show("No hay una dirección sugerida para aceptar, favor de mover el puntero del mapa.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Confirmado = true;
            btnGuardar.Enabled = true;
            txtDireccionOficial.Text = txtDireccionSugerida.Text;
            txtDireccionOficial.Enabled = false;
            btnCancelarDireccion.Enabled = true;
            btnAceptarUbicacion.Enabled = false;
        }

        private void btnCancelarDireccion_Click(object sender, EventArgs e)
        {
            Confirmado = false;
            btnGuardar.Enabled = false;
            txtDireccionOficial.Enabled = true;
            btnCancelarDireccion.Enabled = false;
            btnAceptarUbicacion.Enabled = true;
        }

        private async void PreregistroCliente_Load(object sender, EventArgs e)
        {
            if(IdCliente != 0)
            {
                gbDatosCliente.Visible = false;
            }
            AppRepository obj = new AppRepository();
            var listaMikrotiks = await obj.GetMikrotiks();

            // Insertamos un objeto "fantasma" al inicio para el placeholder
            listaMikrotiks.Insert(0, new ListMikrotikModel { Id = 0, Nombre = "Selecciona un Mikrotik", Estatus = "Activo" });

            // Configuramos el ComboBox
            CBMikrotiks.DisplayMember = "Nombre"; // Lo que el usuario VE
            CBMikrotiks.ValueMember = "Id";      // El dato que procesas por DETRÁS
            CBMikrotiks.DataSource = listaMikrotiks.Where(x => x.Estatus == "Activo").ToList();
            CBMikrotiks.SelectedIndex = 0;

            txtLatitud.Text = "18.68165869879";
            txtLongitud.Text = "-97.64837265014";
            // 1. Configurar el proveedor y modo (Internet)
            gMapOculto.MapProvider = GMap.NET.MapProviders.GoogleMapProvider.Instance;
            GMap.NET.GMaps.Instance.Mode = GMap.NET.AccessMode.ServerOnly;
            double latitude = double.Parse(txtLatitud.Text, System.Globalization.CultureInfo.InvariantCulture);
            double longitude = double.Parse(txtLongitud.Text, System.Globalization.CultureInfo.InvariantCulture);

            // 2. Posición inicial (puedes poner las de tu ciudad)
            gMapOculto.Position = new PointLatLng(latitude, longitude); //Ciudad inicial Mexico
            gMapOculto.MinZoom = 2;
            gMapOculto.MaxZoom = 20;
            gMapOculto.Zoom = 18;

            // 3. Permitir mover el mapa con el botón derecho y el marcador con el izquierdo
            gMapOculto.DragButton = MouseButtons.Right;

            // 4. Crear la capa para los marcadores
            capaMarcadores = new GMapOverlay("capa1");
            gMapOculto.Overlays.Add(capaMarcadores);

            // 5. Crear el marcador inicial
            marcador = new GMarkerGoogle(gMapOculto.Position, GMarkerGoogleType.red_pushpin);
            marcador.IsVisible = true;
            capaMarcadores.Markers.Add(marcador);
            //el zoom siga al mouse.
            gMapOculto.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionWithoutCenter;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            int IdUsuarioN = 0;
            btnBuscarCoordenadas.Enabled = false;
            btnLupa.Enabled = false;
            btnGuardar.Enabled = false;
            btnCancelarDireccion.Enabled = false;
            btnAceptarUbicacion.Enabled = false;
            progressBar1.Style = ProgressBarStyle.Marquee; // La barra empieza a moverse sola
            progressBar1.MarqueeAnimationSpeed = 30; // Velocidad de la animación
            try
            {
                if (gbDatosCliente.Visible == true && txtTitular.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Por favor, completa todos los campos antes de guardar.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtDireccionOficial.Text.Trim() == string.Empty || txtLatitud.Text.Trim() == string.Empty || txtLongitud.Text.Trim() == string.Empty
                || txtServicio.Text.Trim() == string.Empty || txtDireccion.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Por favor, completa todos los campos antes de guardar.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtLongitud.Text.Trim() == string.Empty
              ||
              txtLatitud.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Se requiere los datos de latitud y longitud", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                AppRepository obj = new AppRepository();
                if(gbDatosCliente.Visible == true)
                {
                    var result = obj.GetClienteExistente((int)CBMikrotiks.SelectedValue, 
                        txtNegocio.Text.Trim(),
                        txtTitular.Text.Trim(),
                        txtServicio.Text.Trim()).Result;
                    if (result.Id != 0)
                    {
                        string mensajeexistente = txtNegocio.Text.Trim() == result.Negocio ?
                            "negocio" : txtTitular.Text.Trim() == result.Titular ?
                            "titular" : "servicio";
                        MessageBox.Show("Ya existe un "+ mensajeexistente + " con el mismo nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            
                List<UbicacionesCercanas> listUbicaciones = obj.GetUbicacionesCercanas(txtLatitud.Text, txtLongitud.Text).Result.ToList();
                if (listUbicaciones.Count > 0)
                {
                    ListUbicacionesCercanas ubicacion = new ListUbicacionesCercanas();
                    ubicacion.listUbicaciones = listUbicaciones;
                    if (ubicacion.ShowDialog() != DialogResult.OK)
                    { return; }
                }
                if ((int)CBPlanes.SelectedValue == 0)
                {
                    MessageBox.Show("Por favor, selecciona un plan antes de guardar.", "Plan no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var DatosPlan = obj.GetPlanById((int)CBPlanes.SelectedValue).Result;
                
                string comment = string.Empty;
                if (DatosPlan.IsAntena)
                {
                    var listacomments = await Task.Run(() => obj.GetCommentsbyIdMikrotik(DatosPlan.IdMikrotik));
                    if (listacomments.Where(x => x.Estatus == "Activo").ToList().Count == 0)
                    {
                        MessageBox.Show("No se encontraron commments activos en el mikrotik seleccionado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    Programar pr = new Programar();
                    pr.listComments = listacomments.Where(x => x.Estatus == "Activo").ToList();
                    pr.ShowDialog();
                    if(pr.SePrograma == string.Empty)
                    {
                        MessageBox.Show("No se selecciono un comment para el servicio a crear, favor de seleccionar uno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    comment = pr.SePrograma;
                }
                if (mikrotik != null)
                {
                    await Task.Run(() => mikrotik.Close());
                    mikrotik = null;
                }
                MikrotikModel mikro = new MikrotikModel();
                mikro = obj.GetMikrotikById(DatosPlan.IdMikrotik).Result;
                if (mikro.Estatus == false)
                {
                    MessageBox.Show("El Mikrotik " + mikro.Nombre + " está desactivado, por favor activelo para continuar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                mikrotik = new MK(mikro.IP, Convert.ToInt32(mikro.Port));

                bool login = await Task.Run(() =>
                {
                    return mikrotik.ConectarYLogin(mikro.Usuario, mikro.Password);
                });
                if (login == false)
                {
                    MessageBox.Show("Error en conexión, revisar que el firewall y nat no esten bloqueando los puertos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (DatosPlan.IsAntena)
                {
                    //Procesos para introducir en antena
                    string ExisteEnQueue = mikrotik.VerIdQueue(txtServicio.Text.Trim());
                    if (ExisteEnQueue != string.Empty)
                    {
                        MessageBox.Show("Ya existe un servicio con el mismo nombre en el mikrotik seleccionado y no esta informado el sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    List<Antenas> ExisteEnAntenas = new List<Antenas>();
                    ExisteEnAntenas = mikrotik.VerAntenasbyComment(txtServicio.Text.Trim());
                    if (ExisteEnAntenas.Count() > 0)
                    {
                        MessageBox.Show("Ya existe un servicio con el mismo nombre en el mikrotik seleccionado y no esta informado el sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string IPDisponible = string.Empty;
                    var listwiriless = obj.GetWirelessbyIdMikrotik(DatosPlan.IdMikrotik, true).Result;
                    if (listwiriless.Count() == 0)
                    {
                        MessageBox.Show("Se han acompletado todos los addreslist disponibles para antena, crear más para confirmar el cambio en el mikrotik " + mikro.Nombre + " favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                buscaotraipAntena:
                     IPDisponible = obj.GetIPDisponible(DatosPlan.IdMikrotik, true, IPDisponible).Result;
                    if (IPDisponible != string.Empty)
                    {
                        //Checamos que no exista el ip que continua, si existe mandaremos una mensaje para que lo revisen
                        ExisteEnQueue = mikrotik.VerIdQueuebyAddress(IPDisponible);//Se extrae el id del queues
                        ExisteEnAntenas = mikrotik.VerAntenasbyAddress(IPDisponible);
                        
                        if (ExisteEnAntenas.Count() > 0 || ExisteEnQueue != string.Empty)
                        {
                            HistorialMovimientosModel H = new HistorialMovimientosModel
                            {
                                Id = 0,
                                Descripcion = "Ya se encuentra registrado el ip " + IPDisponible + " para antena, en el mikrotik " + CBMikrotiks.SelectedText + " y no esta informado el sistema favor de revisar",
                                Pagina = "PreRegistroCliente",
                                IdUsuario = IdResponsable,
                                Estatus = true
                            };
                            await obj.SaveHistorialMovimientos(H);
                            goto buscaotraipAntena;
                        }
                        else
                        {
                            if(gbDatosCliente.Visible == true)
                            {
                                ClienteModel cliente = new ClienteModel();
                                cliente.Id = 0;
                                cliente.Negocio = txtNegocio.Text.Trim();
                                cliente.Titular = txtTitular.Text.Trim();
                                cliente.Correo = txtCorreo.Text.Trim();
                                cliente.Telefono1 = txtTelefono1.Text.Trim();
                                cliente.Telefono2 = txtTelefono2.Text.Trim();
                                cliente.TitularAnterior = txtTitular.Text.Trim();
                                IdCliente = obj.SaveCliente(cliente).Result;
                                if (IdCliente == 0)
                                {
                                    MessageBox.Show("No se logro guardar el cliente para la solicitud asignada en la base de datos favor de revisar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                         
                            //No existe en firewall ni en queue, se procede a introducirlo
                            //Insertamos en mikrotik
                            bool r = mikrotik.CrearSimpleQueue(txtServicio.Text.Trim(), IPDisponible, DatosPlan.Velocidad, comment);
                            bool r2 = mikrotik.AgregarAntena(comment, IPDisponible, txtServicio.Text.Trim(), true);
                            ExisteEnAntenas = new List<Antenas>();
                            ExisteEnAntenas = mikrotik.VerAntenasbyAddress(IPDisponible);
                            UsuariosGeneralModel objuser = new UsuariosGeneralModel();
                            objuser.IdMikrotik = DatosPlan.IdMikrotik;
                            objuser.Nombre = txtServicio.Text.Trim();
                            objuser.Address = IPDisponible;
                            objuser.IdInterno = ExisteEnAntenas.First().id;
                            objuser.Estatus = "Inactivo";
                            objuser.Id = 0;
                            objuser.IdPlan = DatosPlan.Id;
                            IdUsuarioN = obj.SaveUsuariosNuevo(objuser, IdResponsable, IdCliente).Result;
                            mikrotik.CambiarEstatusAntena(objuser.IdInterno, "Activo");
                            mikrotik.CambiarEstatusQueues(objuser.Nombre, "Activo");
                            HistorialMovimientosModel H = new HistorialMovimientosModel
                            {
                                Id = 0,
                                Descripcion = "Se creo el usuario " + objuser.Nombre + " en antenas",
                                Pagina = "PreRegistroCliente",
                                IdUsuario = IdResponsable,
                                Estatus = false
                            };
                        }
                    }
                    else
                    {
                        listwiriless = obj.GetWirelessbyIdMikrotik(DatosPlan.IdMikrotik, true).Result;
                        if (listwiriless.Count() == 0)
                        {
                            MessageBox.Show("Se han acompletado todos los addreslist disponibles para antena, crear más para confirmar el cambio en el mikrotik " + mikro.Nombre + " favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Se continuara con la serie " + listwiriless.First().Address + " en el mikrotik " + mikro.Nombre + " favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            goto buscaotraipAntena;
                        }
                    }
                }
                else
                {
                    string IdPlanInterno = mikrotik.BuscarPerfil(DatosPlan.Nombre);
                    if (IdPlanInterno == string.Empty)
                    {
                        MessageBox.Show("No se logro extraer el perfil del plan " +
                            DatosPlan.Nombre
                            + " para la solicitud asignada en el mikrotik, es posible que lo hayan borrado fuera del sistema. Favor de revisar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    //Procesos para introducir en fibra
                    List<Fibra> ExisteEnFibra = mikrotik.VerFibra(txtServicio.Text.Trim());
                    if (ExisteEnFibra.Count() > 0)
                    {
                        MessageBox.Show("Ya existe un servicio con el mismo nombre en el mikrotik seleccionado y no esta informado el sistema", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string IPDisponibleFibra = string.Empty;
                buscaotraipFibra:
                     IPDisponibleFibra = obj.GetIPDisponible(DatosPlan.IdMikrotik, false, IPDisponibleFibra).Result;

                    if (IPDisponibleFibra != string.Empty)
                    {
                        ExisteEnFibra = mikrotik.VerFibrabyAddress(IPDisponibleFibra);
                        if (ExisteEnFibra.Count() > 0) //Ya existe en secret
                        {
                            HistorialMovimientosModel H = new HistorialMovimientosModel
                            {
                                Id = 0,
                                Descripcion = "Ya se encuentra registrado el ip " + IPDisponibleFibra + " para fibra, en el mikrotik " + CBMikrotiks.SelectedText + " y no esta informado el sistema favor de revisar",
                                Pagina = "Preregistro Cliente",
                                IdUsuario = IdResponsable,
                                Estatus = true
                            };
                            await obj.SaveHistorialMovimientos(H);
                            goto buscaotraipFibra;
                        }
                        else
                        {
                            //No existe en el mikrotik ahora si podemos meter el nuevo ip
                            //Insertamos en mikrotik
                         
                            if (gbDatosCliente.Visible == true)
                            {
                                ClienteModel cliente = new ClienteModel();
                                cliente.Id = 0;
                                cliente.Negocio = txtNegocio.Text.Trim();
                                cliente.Titular = txtTitular.Text.Trim();
                                cliente.Correo = txtCorreo.Text.Trim();
                                cliente.Telefono1 = txtTelefono1.Text.Trim();
                                cliente.Telefono2 = txtTelefono2.Text.Trim();
                                cliente.TitularAnterior = txtTitular.Text.Trim();
                                IdCliente = obj.SaveCliente(cliente).Result;
                                if (IdCliente == 0)
                                {
                                    MessageBox.Show("No se logro guardar el cliente para la solicitud asignada en la base de datos favor de revisar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                            
                            string idCreado = mikrotik.CrearFibra(txtServicio.Text, IPDisponibleFibra, DatosPlan.Nombre, txtClave.Text.Trim() == string.Empty ? "1234": txtClave.Text.Trim());
                            UsuariosGeneralModel objuser = new UsuariosGeneralModel();
                            objuser.IdMikrotik = DatosPlan.IdMikrotik;
                            objuser.Nombre = txtServicio.Text.Trim();
                            objuser.Address = IPDisponibleFibra;
                            objuser.IdInterno = idCreado;
                            objuser.Estatus = "Inactivo";
                            objuser.Id = 0;
                            objuser.IdPlan = DatosPlan.Id;
                            IdUsuarioN = obj.SaveUsuariosNuevo(objuser, IdResponsable, IdCliente).Result;
                            mikrotik.CambiarEstatusFibra(objuser.IdInterno, "Activo");
                            HistorialMovimientosModel H = new HistorialMovimientosModel
                            {
                                Id = 0,
                                Descripcion = "Se creo el usuario " + objuser.Nombre + " en fibras",
                                Pagina = "Preregistro Cliente",
                                IdUsuario = IdResponsable,
                                Estatus = false
                            };
                        }
                    }
                    else
                    {
                        var listPools = obj.GetPoolsbyIdMikrotik(DatosPlan.IdMikrotik, true).Result;
                        if (listPools.Count() == 0)
                        {
                            MessageBox.Show("Se han acompletado todos los pool disponibles para fibra, crear más para confirmar el cambio en el mikrotik " + mikro.Nombre + " favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            MessageBox.Show("Se continuara con la serie " + listPools.First().IP + " en el mikrotik " + mikro.Nombre + " favor de revisar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            goto buscaotraipFibra;
                        }
                    }
                }
                UbicacionModel ub = new UbicacionModel();
                ub.Direccion = txtDireccion.Text.Trim();
                ub.Direccion_Oficial = txtDireccionOficial.Text.Trim();
                ub.Latitud = txtLatitud.Text.Trim();
                ub.Longitud = txtLongitud.Text.Trim();
                ub.IdMikrotik = DatosPlan.IdMikrotik;
                ub.IdUsuario = IdUsuarioN;
                ub.Id = 0;
                var resub = obj.SaveUbicacion(ub).Result;
                if (resub == false)
                {
                    MessageBox.Show("No se logro guardar la ubicación para la solicitud asignada en la base de datos favor de revisar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    MessageBox.Show("Se ha guardado correctamente la información del cliente y su servicio.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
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
                btnBuscarCoordenadas.Enabled = true;
                btnLupa.Enabled = true;
                btnGuardar.Enabled = Confirmado;
                btnCancelarDireccion.Enabled = Confirmado;
                btnAceptarUbicacion.Enabled = Confirmado;
            }
        }

        private async void CBMikrotiks_SelectedIndexChanged(object sender, EventArgs e)
        {
            CBPlanes.DataSource = null;
            CBPlanes.Items.Clear();
            CBPlanes.Enabled = false;

            txtClave.Enabled = false;
            txtClave.Text = string.Empty;
            lblInfoPlan.Text = "Información de plan: Costo $0.00, Velocidad 0M/0M";
            if (CBMikrotiks.SelectedIndex > 0 && CBMikrotiks.SelectedValue is int idMikrotik)
            {
                AppRepository obj = new AppRepository();
                var listaPlanes = await obj.GetPlanesByIdMikrotik(idMikrotik);
                listaPlanes.Insert(0, new PlanModel { Id = 0, Nombre = "Selecciona un plan", Estatus = true, IsAntena = false });

                var planesActivos = listaPlanes.Where(x => x.Estatus == true && x.Precio > 0).ToList();

                // Evitamos que dispare lógica a medias mientras cambiamos el DataSource
                CBPlanes.SelectedIndexChanged -= CBPlanes_SelectedIndexChanged;
                try
                {
                    CBPlanes.DisplayMember = "Nombre";
                    CBPlanes.ValueMember = "Id";
                    CBPlanes.DataSource = planesActivos;
                    CBPlanes.SelectedIndex = 0;
                }
                finally
                {
                    CBPlanes.SelectedIndexChanged += CBPlanes_SelectedIndexChanged;
                }

                CBPlanes.Enabled = true;
            }
        }

        private void CBPlanes_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtClave.Enabled = false;
            txtClave.Text = string.Empty;
            lblInfoPlan.Text = "Información de plan: Costo $0.00, Velocidad 0M/0M";
            if (CBPlanes.SelectedIndex > 0 && CBPlanes.SelectedItem is PlanModel planSeleccionado && planSeleccionado.Id > 0)
            {
                bool esAntena = planSeleccionado.IsAntena;
                lblInfoPlan.Text = "Información de plan:" +
                    "Costo $"+planSeleccionado.Precio.ToString()+
                    ", Velocidad "+ planSeleccionado.Velocidad;
                if (!esAntena)
                {
                    txtClave.Enabled = true;
                }
            }
        }
    }
}
