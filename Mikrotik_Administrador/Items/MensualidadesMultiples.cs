using ClosedXML.Excel;
using Mikrotik_Administrador.Data;
using Mikrotik_Administrador.Items;
using Mikrotik_Administrador.Model;
using Mikrotik_Administrador.Settings;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mikrotik_Administrador.Catalogos
{
    public partial class MensualidadesMultiples : Form
    {
        public int IdResponsable { get; set; }
        private List<SuspensionModel> MisSuspensiones = new List<SuspensionModel>();
        private List<ListSuspensionesModel> ListSuspensiones = new List<ListSuspensionesModel>();
        private List<ListInstalacionesModel> ListInstalaciones = new List<ListInstalacionesModel>();
        private List<InstalacionModel> ListInstalacion = new List<InstalacionModel>();
        private List<MensualidadModel> ListMensualidades = new List<MensualidadModel>();
        private List<HistorialPagosModel> ListHistorialPagos = new List<HistorialPagosModel>();
        private List<UsuariosandPlanesModel> ListClientes = new List<UsuariosandPlanesModel>();
        private List<ListMensualidadesModel> ListM = new List<ListMensualidadesModel>();
        private List<ListHistorialPagosModel> ListPagos = new List<ListHistorialPagosModel>();
        private int Opcion = 0;
        private int IdUsuarioMRevision = 0;

        public MensualidadesMultiples()
        {
            InitializeComponent();
        }

        private async void MensualidadesMultiples_Load(object sender, EventArgs e)
        {
            AppRepository obj = new AppRepository();
            var listaMikrotiks = await obj.GetMikrotiks();

            listaMikrotiks.Insert(0, new ListMikrotikModel { Id = 0, Nombre = "Selecciona un Mikrotik" });

            CBMikrotiks.DisplayMember = "Nombre";
            CBMikrotiks.ValueMember = "Id";
            CBMikrotiks.DataSource = listaMikrotiks;
            CBMikrotiks.SelectedIndex = 0;
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (txtCliente.Text.Trim() == "")
            {
                DialogResult resultado = MessageBox.Show(
                    "Ha dejado el campo vacio, esto buscara a todos los clientes pero puede demorar ¿Quiere continuar?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (resultado == DialogResult.No)
                {
                    return;
                }
            }
            btnConfirmar.Visible = false;
            btnAtras.Visible = false;
            if (RBMikrotiks.Checked)
            {
                if (CBMikrotiks.SelectedValue.ToString() == "0" && CBTodosMikrotiks.Checked == false)
                {
                    MessageBox.Show("Por favor, selecciona un Mikrotik.");
                    return;
                }
                CargarClientes();
            }

            if (RBMensualidades.Checked)
                CargarTablaClientes();
        }

        public async void CargarClientes()
        {
            CrearGridView();
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.MarqueeAnimationSpeed = 30;
            BtnBuscar.Enabled = false;
            int IdMikrotik = CBTodosMikrotiks.Checked == true ? 0 : (int)CBMikrotiks.SelectedValue;
            try
            {
                AppRepository obj = new AppRepository();
                var lista = await Task.Run(() => obj.GetUsuariosAll(txtCliente.Text, IdMikrotik, txtUsuario.Text));
                var listaFinal = lista?.ToList() ?? new List<ListClientesDescargaModel>();
                DGVClientes.DataSource = new SortableBindingList<ListClientesDescargaModel>(listaFinal);
                if (DGVClientes.Columns["IdCliente"] != null)
                    DGVClientes.Columns["IdCliente"].Visible = false;
                if (DGVClientes.Columns["IdUsuarioM"] != null)
                    DGVClientes.Columns["IdUsuarioM"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar1.Style = ProgressBarStyle.Blocks;
                progressBar1.Value = 0;
                BtnBuscar.Enabled = true;
            }
        }

        public void CrearGridView()
        {
            DGVClientes.Columns.Clear();
            DGVClientes.AutoGenerateColumns = false;
            DGVClientes.EnableHeadersVisualStyles = false;
            DGVClientes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            DGVClientes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGVClientes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            DGVClientes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            DGVClientes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(194, 196, 205);
            DGVClientes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            System.Windows.Forms.DataGridViewCellStyle estiloBotones = new System.Windows.Forms.DataGridViewCellStyle();
            estiloBotones.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            estiloBotones.ForeColor = System.Drawing.Color.White;
            estiloBotones.SelectionBackColor = System.Drawing.Color.FromArgb(20, 34, 110);
            estiloBotones.SelectionForeColor = System.Drawing.Color.White;
            estiloBotones.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdCliente", HeaderText = "IdCliente", DataPropertyName = "IdCliente", ReadOnly = true, Visible = false, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Titular", HeaderText = "Titular", DataPropertyName = "Titular", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdUsuarioM", HeaderText = "IdUsuarioM", DataPropertyName = "IdUsuarioM", ReadOnly = true, Visible = false, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Usuario", HeaderText = "Servicio", DataPropertyName = "Usuario", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "IP", HeaderText = "IP", DataPropertyName = "IP", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Mikrotik", HeaderText = "Mikrotik", DataPropertyName = "Mikrotik", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "PlanOriginal", HeaderText = "Plan Original", DataPropertyName = "PlanOriginal", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DataGridViewCheckBoxColumn chkSeleccionar = new DataGridViewCheckBoxColumn
            {
                Name = "chkSeleccionar",
                HeaderText = "Descargar",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells,
                FlatStyle = FlatStyle.Flat,
                TrueValue = true,
                FalseValue = false,
                IndeterminateValue = false
            };
            DGVClientes.Columns.Add(chkSeleccionar);
            DGVClientes.AllowUserToAddRows = false;
        }

        private void btnDescargar_Click(object sender, EventArgs e)
        {
            if (btnAtras.Visible == true || btnConfirmar.Visible == true)
            {
                MessageBox.Show("Busque y seleccione usuarios para esta opción.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.MarqueeAnimationSpeed = 30;
            btnCargar.Enabled = false;
            BtnBuscar.Enabled = false;
            btnDescargar.Enabled = false;
            try
            {
                List<ListClientesDescargaModel> Seleccionados = DGVClientes.Rows.Cast<DataGridViewRow>()
                    .Where(r => Convert.ToBoolean(r.Cells["chkSeleccionar"].Value))
                    .Select(r => new ListClientesDescargaModel
                    {
                        IdCliente = Convert.ToInt32(r.Cells["IdCliente"].Value),
                        Titular = Convert.ToString(r.Cells["Titular"].Value),
                        IdUsuarioM = Convert.ToInt32(r.Cells["IdUsuarioM"].Value),
                        Usuario = Convert.ToString(r.Cells["Usuario"].Value),
                        IP = Convert.ToString(r.Cells["IP"].Value),
                        Mikrotik = Convert.ToString(r.Cells["Mikrotik"].Value),
                        PlanOriginal = Convert.ToString(r.Cells["PlanOriginal"].Value),
                    })
                    .ToList();

                if (Seleccionados.Count == 0)
                {
                    MessageBox.Show("No has seleccionado ningún usuario para descargar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
                    saveFileDialog.FileName = "MensualidadesyServicios.xlsx";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var wsCambios = workbook.Worksheets.Add("Mensualidades");

                            wsCambios.Cell(1, 1).Value = "IdCliente";
                            wsCambios.Cell(1, 2).Value = "Cliente";
                            wsCambios.Cell(1, 3).Value = "IdServicio";
                            wsCambios.Cell(1, 4).Value = "Servicio";
                            wsCambios.Cell(1, 5).Value = "Mikrotik";
                            wsCambios.Cell(1, 6).Value = "Año";
                            wsCambios.Cell(1, 7).Value = "ENERO";
                            wsCambios.Cell(1, 8).Value = "FEBRERO";
                            wsCambios.Cell(1, 9).Value = "MARZO";
                            wsCambios.Cell(1, 10).Value = "ABRIL";
                            wsCambios.Cell(1, 11).Value = "MAYO";
                            wsCambios.Cell(1, 12).Value = "JUNIO";
                            wsCambios.Cell(1, 13).Value = "JULIO";
                            wsCambios.Cell(1, 14).Value = "AGOSTO";
                            wsCambios.Cell(1, 15).Value = "SEPTIEMBRE";
                            wsCambios.Cell(1, 16).Value = "OCTUBRE";
                            wsCambios.Cell(1, 17).Value = "NOVIEMBRE";
                            wsCambios.Cell(1, 18).Value = "DICIEMBRE";
                            wsCambios.Cell(1, 19).Value = "Día de pago";
                            wsCambios.Cell(1, 20).Value = "Plan Actual";
                            wsCambios.Cell(1, 21).Value = "Fecha de suspension";
                            wsCambios.Cell(1, 22).Value = "Télefono";
                            wsCambios.Cell(1, 23).Value = "Segundo Télefono";
                            wsCambios.Cell(1, 24).Value = "IdInstalador";
                            wsCambios.Cell(1, 25).Value = "Instalador";
                            wsCambios.Cell(1, 26).Value = "Fecha de instalación";
                            wsCambios.Cell(1, 27).Value = "Nota";
                            wsCambios.Cell(1, 28).Value = "Modalidad";
                            wsCambios.Cell(1, 29).Value = "RB";
                            wsCambios.Cell(1, 30).Value = "Antena";
                            wsCambios.Cell(1, 31).Value = "Cable";
                            wsCambios.Cell(1, 32).Value = "Router";
                            wsCambios.Cell(1, 33).Value = "Cargador";
                            wsCambios.Cell(1, 34).Value = "Tubo";
                            wsCambios.Cell(1, 35).Value = "IP";
                            wsCambios.Cell(1, 36).Value = "Sector";
                            wsCambios.Cell(1, 37).Value = "Puerto Interno";
                            wsCambios.Cell(1, 38).Value = "Caja";
                            wsCambios.Cell(1, 39).Value = "Spliter";
                            wsCambios.Cell(1, 40).Value = "Puerto Externo";
                            wsCambios.Cell(1, 41).Value = "Latitud";
                            wsCambios.Cell(1, 42).Value = "Longitud";
                            wsCambios.Cell(1, 43).Value = "Total cobrado";

                            var headerCambios = wsCambios.Range("A1:AQ1");
                            headerCambios.Style.Font.Bold = true;
                            headerCambios.Style.Fill.BackgroundColor = XLColor.CornflowerBlue;
                            headerCambios.Style.Font.FontColor = XLColor.White;

                            int filaCambios = 2;
                            foreach (ListClientesDescargaModel item in Seleccionados)
                            {
                                wsCambios.Cell(filaCambios, 1).Value = item.IdCliente;
                                wsCambios.Cell(filaCambios, 2).Value = item.Titular;
                                wsCambios.Cell(filaCambios, 3).Value = item.IdUsuarioM;
                                wsCambios.Cell(filaCambios, 4).Value = item.Usuario;
                                wsCambios.Cell(filaCambios, 5).Value = item.Mikrotik;
                                wsCambios.Cell(filaCambios, 6).Value = DateTime.Now.Year;
                                for (int col = 7; col <= 18; col++) wsCambios.Cell(filaCambios, col).Value = 0m;
                                wsCambios.Cell(filaCambios, 19).Value = 15;
                                wsCambios.Cell(filaCambios, 20).Value = item.PlanOriginal;
                                wsCambios.Cell(filaCambios, 21).Value = DateTime.Now;
                                wsCambios.Cell(filaCambios, 21).Style.DateFormat.Format = "dd/MM/yyyy";
                                wsCambios.Cell(filaCambios, 22).Value = "5550000000";
                                wsCambios.Cell(filaCambios, 23).Value = "5550000000";
                                wsCambios.Cell(filaCambios, 24).Value = 1;
                                wsCambios.Cell(filaCambios, 25).Value = "Instalador";
                                wsCambios.Cell(filaCambios, 26).Value = DateTime.Now;
                                wsCambios.Cell(filaCambios, 26).Style.DateFormat.Format = "dd/MM/yyyy";
                                wsCambios.Cell(filaCambios, 27).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 28).Value = "Instalación";
                                wsCambios.Cell(filaCambios, 29).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 30).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 31).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 32).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 33).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 34).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 35).Value = item.IP;
                                wsCambios.Cell(filaCambios, 36).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 37).Value = 0m;
                                wsCambios.Cell(filaCambios, 38).Value = 0m;
                                wsCambios.Cell(filaCambios, 39).Value = 0m;
                                wsCambios.Cell(filaCambios, 40).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 41).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 42).Value = string.Empty;
                                wsCambios.Cell(filaCambios, 43).Value = 0m;
                                filaCambios++;
                            }

                            wsCambios.Columns().AdjustToContents();
                            workbook.SaveAs(saveFileDialog.FileName);
                        }

                        MessageBox.Show("Archivo excel generado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar1.Style = ProgressBarStyle.Blocks;
                progressBar1.Value = 100;
                BtnBuscar.Enabled = true;
                btnDescargar.Enabled = true;
                btnCargar.Enabled = true;
            }
        }

        private async void btnCargar_Click(object sender, EventArgs e)
        {
            AppRepository obj = new AppRepository();
            var ListBancos = obj.GetBancos(string.Empty, string.Empty);
            if (ListBancos.Result.Count <= 0)
            {
                MessageBox.Show("Para cargar un excel se requiere tener bancos registrados", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos de Excel (*.xlsx)|*.xlsx";
                openFileDialog.Title = "Seleccionar archivo Excel";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    RBMensualidades.Checked = true;
                    await CargarDatosExcelAsync(openFileDialog.FileName);
                    btnConfirmar.Visible = true;
                }
            }
        }

        private sealed class ResultadoCeldaPago
        {
            public decimal PagoNormal { get; set; }
            public decimal Condonacion { get; set; }
        }

        private static bool TryParseDecimalFlexible(string texto, out decimal valor)
        {
            return decimal.TryParse(texto, NumberStyles.Any, CultureInfo.CurrentCulture, out valor)
                   || decimal.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);
        }

        private static decimal CalcularMontoProrrateado(
            decimal precioPlan,
            int diaCorteAnterior,
            int diaCorteNuevo,
            int anio,
            int mes,
            int diasBaseMes = 30)
        {
            if (precioPlan <= 0m || diaCorteAnterior == diaCorteNuevo)
            {
                return precioPlan;
            }

            int diasMesAnterior = DateTime.DaysInMonth(anio, mes);
            int diaInicio = Math.Min(Math.Max(diaCorteAnterior, 1), diasMesAnterior);
            int diaFin = Math.Min(Math.Max(diaCorteNuevo, 1), diasBaseMes);

            int diasTranscurridos = diaFin >= diaInicio
                ? diaFin - diaInicio
                : (diasBaseMes - diaInicio) + diaFin;

            if (diasTranscurridos <= 0)
            {
                return precioPlan;
            }

            decimal monto = (precioPlan / diasBaseMes) * diasTranscurridos;
            return Math.Round(monto, 2, MidpointRounding.AwayFromZero);
        }

        private static decimal EvaluarPagoCelda(IXLCell celda, string textoCelda)
        {
            if (celda.DataType == XLDataType.Number)
            {
                return celda.GetValue<decimal>();
            }

            if (celda.HasFormula && celda.CachedValue.IsNumber)
            {
                return Convert.ToDecimal(celda.CachedValue.GetNumber());
            }

            string limpio = (textoCelda ?? string.Empty).Trim();
            if (limpio.StartsWith("="))
            {
                limpio = limpio.Substring(1).Trim();
            }

            if (string.IsNullOrWhiteSpace(limpio))
            {
                return 0m;
            }

            if (limpio.Contains("+"))
            {
                string[] partes = limpio.Split('+');
                decimal suma = 0m;
                bool algunaParteValida = false;

                foreach (string parte in partes)
                {
                    string parteLimpia = parte.Trim();
                    if (string.IsNullOrEmpty(parteLimpia)) continue;

                    if (TryParseDecimalFlexible(parteLimpia, out decimal valorParte))
                    {
                        suma += valorParte;
                        algunaParteValida = true;
                    }
                }

                return algunaParteValida ? suma : 0m;
            }

            if (TryParseDecimalFlexible(limpio, out decimal valorUnico))
            {
                return valorUnico;
            }

            return 0m;
        }

        private static ResultadoCeldaPago ParsearPagosYCondiciones(IXLCell celda, string textoCelda)
        {
            var resultado = new ResultadoCeldaPago();
            string limpio = (textoCelda ?? string.Empty).Trim();

            if (limpio.StartsWith("="))
            {
                limpio = limpio.Substring(1).Trim();
            }

            if (string.IsNullOrWhiteSpace(limpio))
            {
                return resultado;
            }

            bool contieneMarcadorC = Regex.IsMatch(
                limpio,
                @"(^|[\s+])c\s*-?\d",
                RegexOptions.IgnoreCase);

            if (!contieneMarcadorC)
            {
                resultado.PagoNormal = EvaluarPagoCelda(celda, textoCelda);
                return resultado;
            }

            foreach (string parteRaw in limpio.Split('+'))
            {
                string parte = parteRaw.Trim();
                if (string.IsNullOrEmpty(parte)) continue;

                var matchCond = Regex.Match(
                    parte,
                    @"^c\s*([+-]?\d+(?:[.,]\d+)?)$",
                    RegexOptions.IgnoreCase);

                if (matchCond.Success)
                {
                    if (TryParseDecimalFlexible(matchCond.Groups[1].Value, out decimal montoCond))
                    {
                        resultado.Condonacion += Math.Max(0m, montoCond);
                    }
                    continue;
                }

                if (TryParseDecimalFlexible(parte, out decimal montoPago))
                {
                    resultado.PagoNormal += Math.Max(0m, montoPago);
                }
            }

            return resultado;
        }

        private async Task CargarDatosExcelAsync(string rutaArchivo)
        {
            int filaCambios = 0;
            ListClientes = new List<UsuariosandPlanesModel>();
            ListMensualidades = new List<MensualidadModel>();
            ListHistorialPagos = new List<HistorialPagosModel>();
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.MarqueeAnimationSpeed = 30;
            btnCargar.Enabled = false;
            BtnBuscar.Enabled = false;
            btnDescargar.Enabled = false;
            ListInstalaciones = new List<ListInstalacionesModel>();
            ListInstalacion = new List<InstalacionModel>();
            ListSuspensiones = new List<ListSuspensionesModel>();
            MisSuspensiones = new List<SuspensionModel>();

            try
            {
                await Task.Run(() =>
                {
                    using (var workbook = new XLWorkbook(rutaArchivo))
                    {
                        var wsCambios = workbook.Worksheet("Mensualidades");
                        AppRepository obj = new AppRepository();

                        int IdMensualidad = 1;
                        int IdHistorialPago = 1;
                        int IdInstalacion = 1;
                        int IdSuspension = 1;

                        var ultimoDiaCortePorServicio = new Dictionary<int, int>();
                        var ultimaFechaLimitePorServicio = new Dictionary<int, DateTime>();
                        var prorrateoAplicadoEnCambio = new HashSet<int>();

                        var filasDatos = wsCambios.RowsUsed()
                            .Skip(1)
                            .Where(r => !r.IsEmpty())
                            .OrderBy(r =>
                            {
                                int.TryParse(r.Cell(6).GetFormattedString().Trim(), out int anioRow);
                                return anioRow;
                            })
                            .ToList();

                        foreach (var row in filasDatos)
                        {
                            filaCambios += 1;
                            int IdUsuarioM = Convert.ToInt32(row.Cell(3).GetValue<int>());
                            var DatosUsuarioM = obj.GetUsuariosMikrotiksById(IdUsuarioM).Result;
                            var DatosPlan = obj.GetPlanById(DatosUsuarioM.IdPlanOriginal).Result;

                            int Correr = 7;
                            int Anio = Convert.ToInt32(row.Cell(6).GetValue<int>());
                            int DiaCorte = Convert.ToInt32(row.Cell(19).GetValue<int>());
                            DateTime Instalacion = row.Cell(26).DataType == XLDataType.DateTime
                                ? row.Cell(26).GetDateTime()
                                : Convert.ToDateTime(row.Cell(26).GetString().Trim());
                            string Modalidad = row.Cell(28).GetValue<string>().Trim();
                            var celdaSuspension = row.Cell(21);
                            var CommentSuspension = celdaSuspension.HasComment
                                ? (celdaSuspension.GetComment().Text ?? string.Empty).Trim()
                                : string.Empty;

                            string textoSuspension = celdaSuspension.GetFormattedString().Trim();
                            DateTime? Suspencion = null;

                            if (celdaSuspension.DataType == XLDataType.DateTime)
                            {
                                Suspencion = celdaSuspension.GetDateTime();
                            }
                            else if (!string.IsNullOrWhiteSpace(textoSuspension) &&
                                     DateTime.TryParse(
                                         textoSuspension,
                                         CultureInfo.CurrentCulture,
                                         DateTimeStyles.None,
                                         out DateTime fechaSuspParseada))
                            {
                                Suspencion = fechaSuspParseada;
                            }

                            DateTime? fechaSusp = Suspencion?.Date;
                            if (fechaSusp != null || !string.IsNullOrEmpty(CommentSuspension))
                            {
                                ListSuspensiones.Add(new ListSuspensionesModel()
                                {
                                    Id = IdSuspension,
                                    Fecha = fechaSusp,
                                    Estatus = "Activo",
                                    Nota = CommentSuspension,
                                    IdUsuarioM = IdUsuarioM,
                                });

                                MisSuspensiones.Add(new SuspensionModel()
                                {
                                    Id = IdSuspension,
                                    Fecha = fechaSusp,
                                    Nota = CommentSuspension,
                                    Estatus = true,
                                    IdUsuarioM = IdUsuarioM,
                                    IdUsuario = IdResponsable,
                                });
                                IdSuspension++;
                            }

                            decimal precioBasePlan = DatosPlan?.Precio ?? 0m;

                            for (int i = 1; i <= 12; i++)
                            {
                                var celda = row.Cell(Correr);
                                string textoCelda = celda.GetFormattedString().Trim();
                                string textoMayus = textoCelda.ToUpperInvariant();
                                string comentario = celda.HasComment
                                    ? (celda.GetComment().Text ?? string.Empty).Trim()
                                    : string.Empty;

                                var parsedPago = ParsearPagosYCondiciones(celda, textoCelda);
                                bool tieneComentarioEnCero = textoCelda == "0" && !string.IsNullOrWhiteSpace(comentario);
                                bool esMarcaEspecial = textoMayus == "OJO" || textoMayus == "P";
                                bool esNumeroDistintoDeCero = parsedPago.PagoNormal != 0m || parsedPago.Condonacion != 0m;

                                DateTime fechaCorteActual = ObtenerFechaCorteMes(Anio, i, DiaCorte);
                                DateTime fechaInicio = (Instalacion.Year == Anio && Instalacion.Month == i)
                                    && Modalidad.ToUpper() == "INSTALACIÓN"
                                    ? Instalacion
                                    : fechaCorteActual;

                                if (textoMayus == "N")
                                {
                                    ListSuspensiones.Add(new ListSuspensionesModel()
                                    {
                                        Id = IdSuspension,
                                        Fecha = fechaInicio,
                                        Estatus = "Activo",
                                        Nota = comentario,
                                        IdUsuarioM = IdUsuarioM,
                                    });

                                    MisSuspensiones.Add(new SuspensionModel()
                                    {
                                        Id = IdSuspension,
                                        Fecha = fechaInicio,
                                        Nota = comentario,
                                        Estatus = true,
                                        IdUsuarioM = IdUsuarioM,
                                        IdUsuario = IdResponsable,
                                    });
                                    IdSuspension++;
                                    Correr += 1;
                                    continue;
                                }

                                if (!string.IsNullOrWhiteSpace(textoCelda) &&
                                    (esNumeroDistintoDeCero || tieneComentarioEnCero || esMarcaEspecial))
                                {
                                    DateTime fechaLimite = fechaInicio == Instalacion
                                        ? fechaCorteActual.AddMonths(1)
                                        : fechaInicio.AddMonths(1);

                                    decimal montoEsperadoMes = precioBasePlan;
                                    bool aplicaProrrateo = ultimoDiaCortePorServicio.TryGetValue(IdUsuarioM, out int diaCorteAnterior)
                                        && diaCorteAnterior != DiaCorte
                                        && !prorrateoAplicadoEnCambio.Contains(IdUsuarioM);

                                    if (aplicaProrrateo)
                                    {
                                        montoEsperadoMes = CalcularMontoProrrateado(
                                            precioBasePlan,
                                            diaCorteAnterior,
                                            DiaCorte,
                                            Anio,
                                            i);

                                        if (ultimaFechaLimitePorServicio.TryGetValue(IdUsuarioM, out DateTime fechaLimiteAnterior))
                                        {
                                            fechaInicio = fechaLimiteAnterior;
                                            DateTime nuevaFechaLimite = fechaCorteActual;

                                            if (nuevaFechaLimite <= fechaInicio)
                                            {
                                                DateTime mesSiguiente = fechaInicio.AddMonths(1);
                                                nuevaFechaLimite = ObtenerFechaCorteMes(mesSiguiente.Year, mesSiguiente.Month, DiaCorte);
                                            }

                                            fechaLimite = nuevaFechaLimite;
                                        }

                                        prorrateoAplicadoEnCambio.Add(IdUsuarioM);
                                    }

                                    if (ListMensualidades.Any(c => c.IdUsuarioM == IdUsuarioM && c.FechaInicio == fechaInicio))
                                    {
                                        Correr += 1;
                                        continue;
                                    }

                                    ultimoDiaCortePorServicio[IdUsuarioM] = DiaCorte;
                                    ultimaFechaLimitePorServicio[IdUsuarioM] = fechaLimite;

                                    decimal pagoNormalAplicado = Math.Min(Math.Max(0m, parsedPago.PagoNormal), montoEsperadoMes);
                                    decimal restanteMensualidad = Math.Max(0m, montoEsperadoMes - pagoNormalAplicado);
                                    decimal condonacionAplicada = Math.Min(Math.Max(0m, parsedPago.Condonacion), restanteMensualidad);

                                    decimal totalCubierto = pagoNormalAplicado + condonacionAplicada;
                                    bool estaPagado = montoEsperadoMes > 0m && totalCubierto >= montoEsperadoMes;

                                    ListMensualidades.Add(new MensualidadModel()
                                    {
                                        Id = IdMensualidad,
                                        DiaCorte = DiaCorte,
                                        FechaInicio = fechaInicio,
                                        FechaLimite = fechaLimite,
                                        IdUsuario = IdResponsable,
                                        IdUsuarioM = IdUsuarioM,
                                        Mensualidad = montoEsperadoMes,
                                        Pagado = estaPagado
                                    });

                                    if (pagoNormalAplicado > 0m || (condonacionAplicada == 0m && (tieneComentarioEnCero || esMarcaEspecial)))
                                    {
                                        ListHistorialPagos.Add(new HistorialPagosModel()
                                        {
                                            Id = IdHistorialPago++,
                                            FechaRecibido = fechaCorteActual,
                                            Cantidad = pagoNormalAplicado,
                                            Condonacion = false,
                                            Comentario = comentario,
                                            IdBanco = 1,
                                            Banco = "PAGOS EFECTIVO",
                                            Referencia = string.Empty,
                                            Imagen = null,
                                            IdMensualidad = IdMensualidad,
                                            IdUsuario = IdResponsable
                                        });
                                    }

                                    if (condonacionAplicada > 0m)
                                    {
                                        ListHistorialPagos.Add(new HistorialPagosModel()
                                        {
                                            Id = IdHistorialPago++,
                                            FechaRecibido = fechaCorteActual,
                                            Cantidad = condonacionAplicada,
                                            Condonacion = true,
                                            Comentario = string.IsNullOrWhiteSpace(comentario) ? "Condonación Excel" : comentario,
                                            IdBanco = 1,
                                            Banco = "PAGOS EFECTIVO",
                                            Referencia = string.Empty,
                                            Imagen = null,
                                            IdMensualidad = IdMensualidad,
                                            IdUsuario = IdResponsable
                                        });
                                    }

                                    IdMensualidad++;
                                }
                                Correr += 1;
                            }

                            var ultimaMensualidad = ListMensualidades
                                .Where(x => x.IdUsuarioM == IdUsuarioM)
                                .OrderByDescending(x => x.FechaInicio)
                                .FirstOrDefault();

                            int IdCliente = Convert.ToInt32(row.Cell(1).GetValue<int>());
                            var ExistCliente = ListClientes.Where(x => x.IdCliente == IdCliente).ToList();
                            if (ExistCliente.Count <= 0)
                            {
                                var Datoscliente = obj.GetClienteById(IdCliente).Result;
                                var DatosUserM = obj.GetUsuariosMikrotiksById(IdUsuarioM).Result;
                                ListClientes.Add(new UsuariosandPlanesModel()
                                {
                                    IdCliente = IdCliente,
                                    Titular = Datoscliente.Titular == null ? string.Empty : Datoscliente.Titular,
                                    IdUser = IdUsuarioM,
                                    Usuario = DatosUserM.Nombre == null ? string.Empty : DatosUserM.Nombre,
                                    IdPlan = DatosUsuarioM.IdPlanOriginal,
                                    Plan = DatosPlan.Nombre,
                                    Estatus = DatosUsuarioM.Estatus,
                                    Mikrotik = row.Cell(5).GetString().Trim(),
                                    Mensualidad = ultimaMensualidad != null
                                        && ultimaMensualidad.FechaInicio >= DateTime.Now
                                        && ultimaMensualidad.Pagado == true
                                        ? "Pagado"
                                        : "Pendiente"
                                });
                            }

                            if (!string.IsNullOrEmpty(Modalidad))
                            {
                                var buscarexisteinstalacion = ListInstalaciones.Where(x => x.IdUsuarioM == IdUsuarioM
                                    && x.Fecha_Instalacion == Instalacion && x.Modalidad == Modalidad).ToList();
                                if (buscarexisteinstalacion.Count <= 0)
                                {
                                    ListInstalaciones.Add(new ListInstalacionesModel()
                                    {
                                        Id = IdInstalacion,
                                        IdUsuarioM = IdUsuarioM,
                                        Folio = "F" + IdInstalacion.ToString(),
                                        Fecha_Instalacion = Instalacion,
                                        Modalidad = Modalidad,
                                        Latitud = row.Cell(41).GetValue<string>(),
                                        Longitud = row.Cell(42).GetValue<string>(),
                                        Total = Convert.ToDecimal(row.Cell(43).GetValue<decimal>()),
                                    });

                                    ListInstalacion.Add(new InstalacionModel()
                                    {
                                        Id = IdInstalacion,
                                        IdUsuarioM = IdUsuarioM,
                                        IdUsuario = row.Cell(24).GetValue<int>(),
                                        Folio = IdInstalacion,
                                        Fecha_Instalacion = Instalacion,
                                        Nota = row.Cell(27).GetValue<string>(),
                                        Modalidad = row.Cell(28).GetValue<string>().ToUpper(),
                                        RB = row.Cell(29).GetValue<string>(),
                                        Antena = row.Cell(30).GetValue<string>(),
                                        Cable = row.Cell(31).GetValue<string>(),
                                        Router = row.Cell(32).GetValue<string>(),
                                        Cargador = row.Cell(33).GetValue<string>(),
                                        Tubo = row.Cell(34).GetValue<string>(),
                                        IP = row.Cell(35).GetValue<string>(),
                                        Sector = row.Cell(36).GetValue<string>(),
                                        Puerto_Interno = row.Cell(37).GetValue<int>(),
                                        Caja = row.Cell(38).GetValue<int>(),
                                        Spliter = row.Cell(39).GetValue<int>(),
                                        Puerto_Externo = row.Cell(40).GetValue<string>(),
                                        Latitud = row.Cell(41).GetValue<string>(),
                                        Longitud = row.Cell(42).GetValue<string>(),
                                        Total = row.Cell(43).GetValue<decimal>(),
                                    });
                                    IdInstalacion++;
                                }
                            }
                        }
                    }
                });

                MessageBox.Show(
                    $"Excel cargado correctamente. Filas leídas: {filaCambios}",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                CargarTablaClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al leer el Excel: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                progressBar1.Style = ProgressBarStyle.Blocks;
                progressBar1.Value = 100;
                BtnBuscar.Enabled = true;
                btnDescargar.Enabled = true;
                btnCargar.Enabled = true;
            }
        }

        private static DateTime ObtenerFechaCorteMes(int anio, int mes, int diaCorte)
        {
            int ultimoDiaDelMes = DateTime.DaysInMonth(anio, mes);
            int diaAjustado = Math.Min(Math.Max(diaCorte, 1), ultimoDiaDelMes);
            return new DateTime(anio, mes, diaAjustado);
        }

        public void CargarTablaClientes()
        {
            CrearGridViewClientes();
            var listaFinal = ListClientes?.ToList() ?? new List<UsuariosandPlanesModel>();
            if (txtCliente.Text.Trim() != string.Empty || txtUsuario.Text.Trim() != string.Empty)
                listaFinal = listaFinal.Where(x =>
                    (!string.IsNullOrWhiteSpace(txtCliente.Text.Trim()) &&
                     !string.IsNullOrEmpty(x.Titular) &&
                     x.Titular.IndexOf(txtCliente.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                    ||
                    (!string.IsNullOrWhiteSpace(txtUsuario.Text.Trim()) &&
                     !string.IsNullOrEmpty(x.Usuario) &&
                     x.Usuario.IndexOf(txtUsuario.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                    ||
                    (cbTodos.Checked == false &&
                     !string.IsNullOrWhiteSpace(CBMikrotiks.Text.Trim()) &&
                     !string.IsNullOrEmpty(x.Mikrotik) &&
                     x.Mikrotik.IndexOf(CBMikrotiks.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            DGVClientes.DataSource = new SortableBindingList<UsuariosandPlanesModel>(listaFinal);
            if (DGVClientes.Columns["IdCliente"] != null)
                DGVClientes.Columns["IdCliente"].Visible = false;
            if (DGVClientes.Columns["IdUser"] != null)
                DGVClientes.Columns["IdUser"].Visible = false;
            if (DGVClientes.Columns["IdPlan"] != null)
                DGVClientes.Columns["IdPlan"].Visible = false;
        }

        public void CrearGridViewClientes()
        {
            DGVClientes.Columns.Clear();
            DGVClientes.AutoGenerateColumns = false;
            DGVClientes.EnableHeadersVisualStyles = false;
            DGVClientes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            DGVClientes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGVClientes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            DGVClientes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            DGVClientes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(194, 196, 205);
            DGVClientes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            System.Windows.Forms.DataGridViewCellStyle estiloBotones = new System.Windows.Forms.DataGridViewCellStyle();
            estiloBotones.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            estiloBotones.ForeColor = System.Drawing.Color.White;
            estiloBotones.SelectionBackColor = System.Drawing.Color.FromArgb(20, 34, 110);
            estiloBotones.SelectionForeColor = System.Drawing.Color.White;
            estiloBotones.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdCliente", HeaderText = "IdCliente", DataPropertyName = "IdCliente", ReadOnly = true, Visible = false, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Titular", HeaderText = "Titular", DataPropertyName = "Titular", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdUser", HeaderText = "IdUser", DataPropertyName = "IdUser", ReadOnly = true, Visible = false, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Usuario", HeaderText = "Servicio", DataPropertyName = "Usuario", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdPlan", HeaderText = "IdPlan", DataPropertyName = "IdPlan", ReadOnly = true, Visible = false, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Plan Actual", HeaderText = "Plan", DataPropertyName = "Plan", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estatus", HeaderText = "Estatus del servicio", DataPropertyName = "Estatus", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Mikrotik", HeaderText = "Mikrotik", DataPropertyName = "Mikrotik", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Mensualidad", HeaderText = "Mensualidad", DataPropertyName = "Mensualidad", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewButtonColumn { Name = "btnMensualidad", HeaderText = "Acción", Text = "Mensualidad", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, FlatStyle = FlatStyle.Flat, DefaultCellStyle = estiloBotones });
            DGVClientes.Columns.Add(new DataGridViewButtonColumn { Name = "btnInstalacion", HeaderText = "Acción", Text = "Instalación", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, FlatStyle = FlatStyle.Flat, DefaultCellStyle = estiloBotones });
            DGVClientes.Columns.Add(new DataGridViewButtonColumn { Name = "btnSuspension", HeaderText = "Acción", Text = "Notas", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, FlatStyle = FlatStyle.Flat, DefaultCellStyle = estiloBotones });
            DGVClientes.AllowUserToAddRows = false;
        }

        private void DGVClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DGVClientes.Enabled = false;
                switch (DGVClientes.Columns[e.ColumnIndex].Name)
                {
                    case "btnModificarSuspension":
                        var IdSus = Convert.ToInt32(DGVClientes.Rows[e.RowIndex].Cells["Id"].Value);
                        Suspension ini = new Suspension();
                        ini.SuspensionporExcel = MisSuspensiones.Where(x => x.Id == IdSus).FirstOrDefault();
                        ini.Id = IdSus;
                        ini.IdResponsable = IdResponsable;
                        ini.IdUsuarioM = 0;
                        ini.ShowDialog();
                        break;

                    case "btnModificarInstalacion":
                        var IdIns = Convert.ToInt32(DGVClientes.Rows[e.RowIndex].Cells["Id"].Value);
                        Instalacion Ins = new Instalacion();
                        Ins.InstalacionporExcel = ListInstalacion.Where(x => x.Id == IdIns).FirstOrDefault();
                        Ins.Id = IdIns;
                        Ins.IdUsuarioM = 0;
                        Ins.IP = string.Empty;
                        Ins.ShowDialog();
                        break;

                    case "btnInstalacion":
                        int idUsuarioM1 = (int)DGVClientes.Rows[e.RowIndex].Cells["IdUser"].Value;
                        btnAtras.Visible = true;
                        Opcion = 1;
                        CrearTablaInstalaciones(idUsuarioM1);
                        break;

                    case "btnSuspension":
                        int idUsuarioM2 = (int)DGVClientes.Rows[e.RowIndex].Cells["IdUser"].Value;
                        btnAtras.Visible = true;
                        Opcion = 1;
                        CrearTablaSuspensiones(idUsuarioM2);
                        break;

                    case "btnMensualidad":
                        IdUsuarioMRevision = (int)DGVClientes.Rows[e.RowIndex].Cells["IdUser"].Value;
                        int idUsuarioM = (int)DGVClientes.Rows[e.RowIndex].Cells["IdUser"].Value;
                        var Mensualidades = ListMensualidades.Where(x => x.IdUsuarioM == idUsuarioM).ToList();
                        ListM = new List<ListMensualidadesModel>();
                        foreach (var item in Mensualidades)
                        {
                            decimal costoMensualidad = item.Mensualidad == null ? 0m : (decimal)item.Mensualidad;
                            var pagosItem = ListHistorialPagos.Where(x => x.IdMensualidad == item.Id).ToList();
                            decimal recibido = pagosItem.Where(x => !x.Condonacion).Sum(x => x.Cantidad);
                            decimal condonado = pagosItem.Where(x => x.Condonacion).Sum(x => x.Cantidad);
                            decimal faltante = Math.Max(0m, costoMensualidad - recibido - condonado);

                            ListM.Add(new ListMensualidadesModel()
                            {
                                Id = item.Id,
                                DiaCorte = item.DiaCorte,
                                FechaInicio = item.FechaInicio,
                                FechaLimite = item.FechaLimite,
                                Responsable = "Administrador",
                                Mensualidad = costoMensualidad,
                                Recibido = recibido,
                                Condonado = condonado,
                                Faltante = faltante
                            });
                        }
                        btnAtras.Visible = true;
                        Opcion = 1;
                        CrearTablaMensualidades();
                        break;

                    case "btnHistorial":
                        var Pagos = ListHistorialPagos.Where(x => x.IdMensualidad == (int)DGVClientes.Rows[e.RowIndex].Cells["Id"].Value).ToList();
                        ListPagos = new List<ListHistorialPagosModel>();
                        foreach (var item in Pagos)
                        {
                            ListPagos.Add(new ListHistorialPagosModel
                            {
                                Id = item.Id,
                                FechaRecibido = item.FechaRecibido,
                                PagoCondonado = item.Condonacion ? "Sí" : "No",
                                Cantidad = item.Cantidad,
                                Estatus = "Activo",
                                Banco = item.Banco,
                                Referencia = item.Referencia,
                                Responsable = "Administrador",
                                Comentario = item.Comentario,
                            });
                        }
                        Opcion = 2;
                        CrearTablaHistorial();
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
                DGVClientes.Enabled = true;
            }
        }

        public void CrearTablaInstalaciones(int IdUsuarioM)
        {
            CrearGridViewInstalaciones();
            var listaFinal = ListInstalaciones.Where(x => x.IdUsuarioM == IdUsuarioM)?.ToList() ?? new List<ListInstalacionesModel>();
            DGVClientes.DataSource = new SortableBindingList<ListInstalacionesModel>(listaFinal);
        }

        public void CrearTablaSuspensiones(int IdUsuarioM)
        {
            CrearGridViewSuspensiones();
            var listaFinal = ListSuspensiones.Where(x => x.IdUsuarioM == IdUsuarioM)?.ToList() ?? new List<ListSuspensionesModel>();
            DGVClientes.DataSource = new SortableBindingList<ListSuspensionesModel>(listaFinal);
        }

        public void CrearTablaHistorial()
        {
            CrearGridViewHistorialPagos();
            var listaFinal = ListPagos?.ToList() ?? new List<ListHistorialPagosModel>();
            DGVClientes.DataSource = new SortableBindingList<ListHistorialPagosModel>(listaFinal);
        }

        public void CrearTablaMensualidades()
        {
            CrearGridViewMensualidades();
            var listaFinal = ListM?.ToList() ?? new List<ListMensualidadesModel>();
            DGVClientes.DataSource = new SortableBindingList<ListMensualidadesModel>(listaFinal);
        }

        public void CrearGridViewSuspensiones()
        {
            DGVClientes.Columns.Clear();
            DGVClientes.AutoGenerateColumns = false;
            DGVClientes.EnableHeadersVisualStyles = false;
            DGVClientes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            DGVClientes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGVClientes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            DGVClientes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            DGVClientes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(194, 196, 205);
            DGVClientes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            System.Windows.Forms.DataGridViewCellStyle estiloBotones = new System.Windows.Forms.DataGridViewCellStyle();
            estiloBotones.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            estiloBotones.ForeColor = System.Drawing.Color.White;
            estiloBotones.SelectionBackColor = System.Drawing.Color.FromArgb(20, 34, 110);
            estiloBotones.SelectionForeColor = System.Drawing.Color.White;
            estiloBotones.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", DataPropertyName = "Id", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha", HeaderText = "Fecha", DataPropertyName = "Fecha", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nota", HeaderText = "Nota", DataPropertyName = "Nota", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 200, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estatus", HeaderText = "Estatus", DataPropertyName = "Estatus", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewButtonColumn { Name = "btnModificarSuspension", HeaderText = "Acción", Text = "Modificar", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, FlatStyle = FlatStyle.Flat, DefaultCellStyle = estiloBotones });
            DGVClientes.AllowUserToAddRows = false;
        }

        public void CrearGridViewInstalaciones()
        {
            DGVClientes.Columns.Clear();
            DGVClientes.AutoGenerateColumns = false;
            DGVClientes.EnableHeadersVisualStyles = false;
            DGVClientes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            DGVClientes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGVClientes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            DGVClientes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            DGVClientes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(194, 196, 205);
            DGVClientes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            System.Windows.Forms.DataGridViewCellStyle estiloBotones = new System.Windows.Forms.DataGridViewCellStyle();
            estiloBotones.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            estiloBotones.ForeColor = System.Drawing.Color.White;
            estiloBotones.SelectionBackColor = System.Drawing.Color.FromArgb(20, 34, 110);
            estiloBotones.SelectionForeColor = System.Drawing.Color.White;
            estiloBotones.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", DataPropertyName = "Id", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Folio", HeaderText = "Folio", DataPropertyName = "Folio", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha_Instalacion", HeaderText = "Fecha de instalación", DataPropertyName = "Fecha_Instalacion", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Modalidad", HeaderText = "Modalidad", DataPropertyName = "Modalidad", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Latitud", HeaderText = "Latitud", DataPropertyName = "Latitud", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Longitud", HeaderText = "Longitud", DataPropertyName = "Longitud", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Total",
                HeaderText = "Total",
                DataPropertyName = "Total",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", FormatProvider = new CultureInfo("es-MX") }
            });
            DGVClientes.Columns.Add(new DataGridViewButtonColumn { Name = "btnModificarInstalacion", HeaderText = "Acción", Text = "Modificar", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, FlatStyle = FlatStyle.Flat, DefaultCellStyle = estiloBotones });
            DGVClientes.AllowUserToAddRows = false;
        }

        public void CrearGridViewHistorialPagos()
        {
            DGVClientes.Columns.Clear();
            DGVClientes.AutoGenerateColumns = false;
            DGVClientes.EnableHeadersVisualStyles = false;
            DGVClientes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            DGVClientes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGVClientes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            DGVClientes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            DGVClientes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(194, 196, 205);
            DGVClientes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "NoTicket", DataPropertyName = "Id", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "FechaRecibido", HeaderText = "Fecha en que se recibe", DataPropertyName = "FechaRecibido", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic, DefaultCellStyle = { Format = "dd/MM/yyyy hh:mm:ss tt" } });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "PagoCondonado", HeaderText = "Pago condonado", DataPropertyName = "PagoCondonado", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cantidad",
                DataPropertyName = "Cantidad",
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells,
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", FormatProvider = new CultureInfo("es-MX") }
            });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estatus", HeaderText = "Estatus", DataPropertyName = "Estatus", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Banco", HeaderText = "Banco", DataPropertyName = "Banco", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Referencia", HeaderText = "Referencia", DataPropertyName = "Referencia", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Responsable", HeaderText = "Responsable", DataPropertyName = "Responsable", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Comentario", HeaderText = "Comentario", DataPropertyName = "Comentario", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.AllowUserToAddRows = false;
        }

        public void CrearGridViewMensualidades()
        {
            DGVClientes.Columns.Clear();
            DGVClientes.AutoGenerateColumns = false;
            DGVClientes.EnableHeadersVisualStyles = false;
            DGVClientes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            DGVClientes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            DGVClientes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            DGVClientes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            DGVClientes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(194, 196, 205);
            DGVClientes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            System.Windows.Forms.DataGridViewCellStyle estiloBotones = new System.Windows.Forms.DataGridViewCellStyle();
            estiloBotones.BackColor = System.Drawing.Color.FromArgb(43, 80, 196);
            estiloBotones.ForeColor = System.Drawing.Color.White;
            estiloBotones.SelectionBackColor = System.Drawing.Color.FromArgb(20, 34, 110);
            estiloBotones.SelectionForeColor = System.Drawing.Color.White;
            estiloBotones.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            var estiloMonedaMx = new DataGridViewCellStyle { Format = "C2", FormatProvider = new CultureInfo("es-MX") };

            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", DataPropertyName = "Id", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiaCorte", HeaderText = "Día Corte", DataPropertyName = "DiaCorte", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "FechaInicio", HeaderText = "Inicia Mes", DataPropertyName = "FechaInicio", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "FechaLimite", HeaderText = "Fecha Limite", DataPropertyName = "FechaLimite", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Responsable", HeaderText = "Responsable", DataPropertyName = "Responsable", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Mensualidad", HeaderText = "Pago mensual", DataPropertyName = "Mensualidad", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic, DefaultCellStyle = estiloMonedaMx });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Recibido", HeaderText = "Cantidad recibida", DataPropertyName = "Recibido", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic, DefaultCellStyle = estiloMonedaMx });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Condonado", HeaderText = "Cantidad condonada", DataPropertyName = "Condonado", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic, DefaultCellStyle = estiloMonedaMx });
            DGVClientes.Columns.Add(new DataGridViewTextBoxColumn { Name = "Faltante", HeaderText = "Faltante a pagar", DataPropertyName = "Faltante", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, SortMode = DataGridViewColumnSortMode.Automatic, DefaultCellStyle = estiloMonedaMx });
            DGVClientes.Columns.Add(new DataGridViewButtonColumn { Name = "btnHistorial", HeaderText = "Acción", Text = "Historial de pagos", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells, FlatStyle = FlatStyle.Flat, DefaultCellStyle = estiloBotones });
            DGVClientes.AllowUserToAddRows = false;
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            switch (Opcion)
            {
                case 1:
                    CargarTablaClientes();
                    Opcion = 0;
                    btnAtras.Visible = false;
                    break;
                case 2:
                case 3:
                    CrearTablaMensualidades();
                    Opcion = 1;
                    break;
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                "Está confirmando que la información mostrada es la correcta ¿Quiere continuar?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Stop);
            if (resultado == DialogResult.No)
            {
                return;
            }

            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.MarqueeAnimationSpeed = 30;
            btnCargar.Enabled = false;
            BtnBuscar.Enabled = false;
            btnDescargar.Enabled = false;

            try
            {
                AppRepository obj = new AppRepository();
                int ContadorCambios = -1;

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Archivo de Excel (*.xlsx)|*.xlsx";
                    saveFileDialog.FileName = "Reporte de carga de excel.xlsx";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var wsCambios = workbook.Worksheets.Add("Mensualidades");
                            wsCambios.Cell(1, 1).Value = "Descripción";
                            wsCambios.Cell(1, 2).Value = "Resultado";

                            var headerCambios = wsCambios.Range("A1:B1");
                            headerCambios.Style.Font.Bold = true;
                            headerCambios.Style.Fill.BackgroundColor = XLColor.CornflowerBlue;
                            headerCambios.Style.Font.FontColor = XLColor.White;

                            int filaCambios = 2;
                            foreach (var item in ListMensualidades)
                            {
                                ContadorCambios += 1;
                                var existServicio = obj.GetUsuariosMikrotiksById(item.IdUsuarioM).Result;
                                if (existServicio == null || existServicio.Id == 0)
                                {
                                    wsCambios.Cell(filaCambios, 1).Value = "El servicio con id " + item.IdUsuarioM + " no existe en el sistema";
                                    wsCambios.Cell(filaCambios, 2).Value = "Error";
                                    filaCambios++;
                                    continue;
                                }

                                var Mensualidad = obj.GetMensualidades(item.IdUsuarioM).Result;
                                var buscarMensualidad = Mensualidad.FirstOrDefault(x => x.FechaInicio == item.FechaInicio);

                                MensualidadModel Men = new MensualidadModel()
                                {
                                    Id = buscarMensualidad == null ? 0 : buscarMensualidad.Id,
                                    Pagado = item.Pagado,
                                    IdUsuarioM = item.IdUsuarioM,
                                    DiaCorte = item.DiaCorte,
                                    FechaInicio = item.FechaInicio,
                                    FechaLimite = item.FechaLimite,
                                    IdUsuario = item.IdUsuario,
                                    Mensualidad = item.Mensualidad,
                                    Estatus = true,
                                };
                                int r = obj.SaveMensualidad(Men).Result;

                                if (r > 0)
                                {
                                    var pagosMensualidad = ListHistorialPagos.Where(x => x.IdMensualidad == item.Id).ToList();
                                    foreach (var Historial in pagosMensualidad)
                                    {
                                        var Hist = obj.GetHistorialPagos(r, string.Empty, 0, 0).Result;
                                        string condonacionTexto = Historial.Condonacion ? "Sí" : "No";

                                        var buscarHistPago = Hist.FirstOrDefault(x =>
                                            x.FechaRecibido == Historial.FechaRecibido &&
                                            string.Equals(x.PagoCondonado?.Trim(), condonacionTexto, StringComparison.OrdinalIgnoreCase));

                                        HistorialPagosModel HistP = new HistorialPagosModel()
                                        {
                                            Id = buscarHistPago == null ? 0 : buscarHistPago.Id,
                                            FechaRecibido = Historial.FechaRecibido,
                                            Cantidad = Historial.Cantidad,
                                            Condonacion = Historial.Condonacion,
                                            Comentario = Historial.Comentario,
                                            IdBanco = Historial.IdBanco,
                                            Banco = Historial.Banco,
                                            Referencia = Historial.Referencia,
                                            Imagen = Historial.Imagen,
                                            IdMensualidad = r,
                                            IdUsuario = Historial.IdUsuario
                                        };
                                        int r2 = obj.SaveHistorialPagos(HistP).Result;

                                        if (buscarHistPago == null && r2 > 0)
                                        {
                                            int Folio = obj.GetUltimoFolio("Mensualidades").Result.Folio + 1;
                                            obj.UpdateFoliobyIdHistorial(r2, "Mensualidades", Folio).Wait();
                                        }

                                        if (r2 <= 0)
                                        {
                                            wsCambios.Cell(filaCambios, 1).Value = "Error al guardar el historial de pago del servicio con id " + item.IdUsuarioM + " con fecha " + Historial.FechaRecibido;
                                            wsCambios.Cell(filaCambios, 2).Value = "Error";
                                            filaCambios++;
                                        }
                                    }
                                }
                                else
                                {
                                    wsCambios.Cell(filaCambios, 1).Value = "Error al guardar la mensualidad del servicio con id " + item.IdUsuarioM + " con fecha " + item.FechaInicio;
                                    wsCambios.Cell(filaCambios, 2).Value = "Error";
                                    filaCambios++;
                                }

                                var Instalacion = ListInstalacion.FirstOrDefault(x => x.IdUsuarioM == item.IdUsuarioM);
                                if (Instalacion != null)
                                {
                                    var buscarinstalacion = obj.GetInstalacionesbyIdUsuarioM(item.IdUsuarioM).Result;
                                    var ExistInstalacion = buscarinstalacion.FirstOrDefault(x => x.Fecha_Instalacion == Instalacion.Fecha_Instalacion);

                                    InstalacionModel Inst = new InstalacionModel()
                                    {
                                        Id = ExistInstalacion == null ? 0 : ExistInstalacion.Id,
                                        IdUsuarioM = item.IdUsuarioM,
                                        IdUsuario = Instalacion.IdUsuario,
                                        Folio = 0,
                                        Fecha_Instalacion = Instalacion.Fecha_Instalacion,
                                        Modalidad = Instalacion.Modalidad,
                                        RB = Instalacion.RB,
                                        Antena = Instalacion.Antena,
                                        Cable = Instalacion.Cable,
                                        Router = Instalacion.Router,
                                        Cargador = Instalacion.Cargador,
                                        Tubo = Instalacion.Tubo,
                                        IP = Instalacion.IP,
                                        Sector = Instalacion.Sector,
                                        Caja = Instalacion.Caja,
                                        Puerto_Externo = Instalacion.Puerto_Externo,
                                        Spliter = Instalacion.Spliter,
                                        Puerto_Interno = Instalacion.Puerto_Interno,
                                        Latitud = Instalacion.Latitud,
                                        Longitud = Instalacion.Longitud,
                                        Total = Instalacion.Total,
                                        Nota = Instalacion.Nota,
                                    };
                                    obj.SaveInstalacion(Inst).Wait();
                                }

                                var Suspension = MisSuspensiones.FirstOrDefault(x => x.IdUsuarioM == item.IdUsuarioM);
                                if (Suspension != null)
                                {
                                    var buscarsuspension = obj.GetSuspensionesbyIdUsuarioM(item.IdUsuarioM, string.Empty).Result;
                                    var Existsuspension = buscarsuspension.FirstOrDefault(x =>
                                        x.Fecha == Suspension.Fecha &&
                                        x.Nota == Suspension.Nota.Trim());

                                    SuspensionModel sus = new SuspensionModel()
                                    {
                                        Id = Existsuspension == null ? 0 : Existsuspension.Id,
                                        Fecha = Suspension.Fecha,
                                        Nota = Suspension.Nota.Trim(),
                                        Estatus = true,
                                        IdUsuario = Suspension.IdUsuario,
                                        IdUsuarioM = Suspension.IdUsuarioM,
                                    };
                                    obj.SaveSuspension(sus).Wait();
                                }
                            }

                            wsCambios.Columns().AdjustToContents();
                            workbook.SaveAs(saveFileDialog.FileName);
                        }

                        MessageBox.Show("Reporte generado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar1.Style = ProgressBarStyle.Blocks;
                progressBar1.Value = 100;
                BtnBuscar.Enabled = true;
                btnDescargar.Enabled = true;
                btnCargar.Enabled = true;
            }
        }

        private void cbTodos_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = cbTodos.Checked;

            DGVClientes.EndEdit();
            DGVClientes.SuspendLayout();

            var modoAnterior = DGVClientes.AutoSizeColumnsMode;
            DGVClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewRow row in DGVClientes.Rows)
            {
                if (!row.IsNewRow)
                {
                    row.Cells["chkSeleccionar"].Value = isChecked;
                }
            }

            DGVClientes.AutoSizeColumnsMode = modoAnterior;
            DGVClientes.ResumeLayout();
            DGVClientes.Refresh();
        }

        private void CBMikrotiks_SelectedIndexChanged(object sender, EventArgs e)
        {
            DGVClientes.Columns.Clear();
        }

        private void RBMikrotiks_CheckedChanged(object sender, EventArgs e)
        {
            if (RBMikrotiks.Checked == false)
                return;
            RBMensualidades.Checked = false;
            RBMikrotiks.Checked = true;
            cbTodos.Visible = true;
            CBTodosMikrotiks.Visible = true;
            DGVClientes.Columns.Clear();
        }

        private void RBMensualidades_CheckedChanged(object sender, EventArgs e)
        {
            if (RBMensualidades.Checked == false)
                return;
            RBMikrotiks.Checked = false;
            RBMensualidades.Checked = true;
            cbTodos.Visible = false;
            CBTodosMikrotiks.Visible = false;
            DGVClientes.Columns.Clear();
        }

        private void DGVClientes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            int maxCaracteres = 30;

            if (DGVClientes.Columns[e.ColumnIndex].Name == "Nota" && e.Value is string texto)
            {
                if (texto.Length > maxCaracteres)
                {
                    e.Value = texto.Substring(0, maxCaracteres) + "...";
                    e.FormattingApplied = true;
                }
            }
        }
    }
}