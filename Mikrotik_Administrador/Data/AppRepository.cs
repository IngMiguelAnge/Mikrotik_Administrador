using Azure;
using GMap.NET.MapProviders;
using Microsoft.Data.SqlClient;
using Mikrotik_Administrador.Catalogos;
using Mikrotik_Administrador.Items;
using Mikrotik_Administrador.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
namespace Mikrotik_Administrador.Data
{
    public class AppRepository : IDisposable
    {
        public string MikrotikConnection { get; set; }
        public AppRepository(bool isUnitOfWork = false)
        {
            MikrotikConnection = "Data Source=.;Initial Catalog=Mikrotiks;User ID=sa;Password=admin123;Trust Server Certificate=True";
        }
        public void Dispose()
        {
            GC.Collect();
        }
        #region Suspensiones
        public async Task<int> SaveSuspension(SuspensionModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveSuspension", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Fecha", obj.Fecha));
                        cmd.Parameters.Add(new SqlParameter("@Nota", obj.Nota));
                        cmd.Parameters.Add(new SqlParameter("@IdResponsable", obj.IdUsuario));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", obj.IdUsuarioM));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public async Task<SuspensionModel> GetSuspensionById(int Id)
        {
            SuspensionModel result = new SuspensionModel();
            List<SuspensionModel> list = new List<SuspensionModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetSuspensionById", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToSuspensiones(reader));
                            }
                            result = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return result;
        }
        private SuspensionModel MapToSuspensiones(SqlDataReader reader)
        {
            return new SuspensionModel()
            {
                Id = (int)reader["Id"],
                Fecha = reader["Fecha"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha"]),
                Nota = (string)reader["Nota"],
                Estatus = (bool)reader["Estatus"],
                IdUsuarioM = (int)reader["IdUsuarioM"],
                IdUsuario = (int)reader["IdUsuario"],
            };
        }
        public async Task<bool> UpdateEstatusSuspension(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusSuspension", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public async Task<List<ListSuspensionesModel>> GetSuspensionesbyIdUsuarioM(int IdUsuarioM, string Nota)
        {
            List<ListSuspensionesModel> list = new List<ListSuspensionesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetSuspensionesbyIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        cmd.Parameters.Add(new SqlParameter("@Nota", Nota));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListSuspensiones(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListSuspensionesModel MapToListSuspensiones(SqlDataReader reader)
        {
            return new ListSuspensionesModel()
            {
                Id = (int)reader["Id"],
                IdUsuarioM = (int)reader["IdUsuarioM"],
                Fecha = reader["Fecha"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha"]),
                Nota = (string)reader["Nota"],
                Estatus = (string)reader["Estatus"],
            };
        }

        #endregion
        #region HistorialPagosDeudas
        public async Task<bool> UpdateEstatusHistorialPagosDeudas(int Id, bool IsExtra)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusHistorialPagosDeudas", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@IsExtra", IsExtra));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdateDeudasNotaExtra(int Id, string NotaExtra, bool Extra)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateDeudasNotaExtra", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@NotaExtra", NotaExtra));
                        cmd.Parameters.Add(new SqlParameter("@HistorialExtra", Extra));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<int> SaveHistorialPagosDeudas(HistorialPagosDeudaModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveHistorialPagosDeudas", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@FechaRecibido", obj.FechaRecibido));
                        cmd.Parameters.Add(new SqlParameter("@Cantidad", obj.Cantidad));
                        cmd.Parameters.Add(new SqlParameter("@IdDeuda", obj.IdDeuda));
                        cmd.Parameters.Add(new SqlParameter("@Comentario", obj.Comentario));
                        cmd.Parameters.Add(new SqlParameter("@IdBanco", obj.IdBanco));
                        cmd.Parameters.Add(new SqlParameter("@Referencia", obj.Referencia));
                        cmd.Parameters.Add(new SqlParameter("@Imagen", obj.Imagen));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", obj.IdUsuario));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<HistorialPagosDeudaModel> GetHistorialPagosDeudasById(int Id)
        {
            HistorialPagosDeudaModel obj = new HistorialPagosDeudaModel();
            List<HistorialPagosDeudaModel> list = new List<HistorialPagosDeudaModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetHistorialPagosDeudasById", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToHistorialPagosDeuda(reader));
                            }
                            obj = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return obj;
        }
        private HistorialPagosDeudaModel MapToHistorialPagosDeuda(SqlDataReader reader)
        {
            return new HistorialPagosDeudaModel()
            {
                Id = (int)reader["Id"],
                FechaRecibido = (DateTime)reader["FechaRecibido"],
                Cantidad = (decimal)reader["Cantidad"],
                Comentario = (string)reader["Comentario"],
                IdBanco = (int)reader["IdBanco"],
                Referencia = (string)reader["Referencia"],
                Imagen = Convert.IsDBNull(reader["Imagen"]) ? null : (byte[])reader["Imagen"],
                IdDeuda = (int)reader["IdDeuda"],
                IdUsuario = (int)reader["IdUsuario"],
            };
        }
        public async Task<List<ListHistorialPagosModel>> GetHistorialPagosDeudas(int IdDeuda, string Referencia, int Id, int IdBanco)
        {
            List<ListHistorialPagosModel> list = new List<ListHistorialPagosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetHistorialPagosDeudas", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdDeuda", IdDeuda));
                        cmd.Parameters.Add(new SqlParameter("@Referencia", Referencia));
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@IdBanco", IdBanco));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListHistorialPagos(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }

        #endregion
        #region Folios
        public async Task<bool> UpdateFoliobyIdHistorial(int Id,string Tipo, int Folio)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateFoliobyIdHistorial", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@Tipo", Tipo));
                        cmd.Parameters.Add(new SqlParameter("@Folio", Folio));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<FolioModel> GetUltimoFolio(string BuscarEn)
        {
            FolioModel result = new FolioModel();
            List<FolioModel> list = new List<FolioModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUltimoFolio", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@BuscarEn", BuscarEn));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToFolio(reader));
                            }
                            result = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return result;
        }
        private FolioModel MapToFolio(SqlDataReader reader)
        {
            return new FolioModel()
            {
                Folio = Convert.ToInt32(reader["Folio"])
            };
        }

        #endregion
        #region Deudas
        public async Task<bool> UpdateEstatusDeuda(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusDeuda", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<int> SaveDeduda(DeudaModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveDeduda", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Cantidad", obj.Cantidad));
                        cmd.Parameters.Add(new SqlParameter("@Year", obj.Year));
                        cmd.Parameters.Add(new SqlParameter("@Mes", obj.Mes));
                        cmd.Parameters.Add(new SqlParameter("@IdDeudor", obj.IdDeudor));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<List<DeudaModel>> GetFaltantesPagarbyIdDeudor(int IdDeudor)
        {
           List<DeudaModel> list = new List<DeudaModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetFaltantesPagarbyIdDeudor", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdDeudor", IdDeudor));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToDeuda(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<DeudaModel> GetDeudabyId(int Id)
        {
            DeudaModel result = new DeudaModel();
            List<DeudaModel> list = new List<DeudaModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetDeudabyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToDeuda(reader));
                            }
                            result = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return result;
        }
        private DeudaModel MapToDeuda(SqlDataReader reader)
        {
            return new DeudaModel()
            {
                Id = Convert.ToInt32(reader["Id"]),
                Year = Convert.ToInt32(reader["Year"]),
                Mes = reader["Mes"]?.ToString() ?? string.Empty,
                Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                Estatus = (bool)reader["Estatus"],
                IdDeudor = Convert.ToInt32(reader["IdDeudor"])
            };
        }
        public async Task<List<ListDeudasModel>> GetDeudasbyIdDeudor(int IdDeudor)
        {
            List<ListDeudasModel> list = new List<ListDeudasModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetDeudasbyIdDeudor", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdDeudor", IdDeudor));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListDeudas(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListDeudasModel MapToListDeudas(SqlDataReader reader)
        {
            return new ListDeudasModel()
            {
                Id = Convert.ToInt32(reader["Id"]),
                Year = Convert.ToInt32(reader["Year"]),
                Mes = reader["Mes"]?.ToString() ?? string.Empty,
                Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                Recibido = Convert.ToDecimal(reader["Recibido"]),
                Faltante = Convert.ToDecimal(reader["Faltante"]),
                Estatus = reader["Estatus"]?.ToString() ?? string.Empty,
            };
        }
        #endregion
        #region Deudores
        public async Task<bool> UpdateEstatusDeudor(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusDeudor", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<DeudoresModel> GetDeudoresbyId(int Id)
        {
            DeudoresModel result = new DeudoresModel();
            List<DeudoresModel> list = new List<DeudoresModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetDeudoresbyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToDeudor(reader));
                            }
                            result = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return result;
        }
        private DeudoresModel MapToDeudor(SqlDataReader reader)
        {
            return new DeudoresModel()
            {
                Id = Convert.ToInt32(reader["Id"]),
                Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                Latitud = reader["Latitud"]?.ToString() ?? string.Empty,
                Longitud = reader["Longitud"]?.ToString() ?? string.Empty,
                Recogido = (bool)reader["Recogido"],
                Nota = reader["Nota"]?.ToString() ?? string.Empty,
                Estatus = (bool)reader["Estatus"],
            };
        }
        public async Task<List<ListDeudoresModel>> GetDeudores(string Nombre)
        {
            List<ListDeudoresModel> list = new List<ListDeudoresModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetDeudores", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListDeudores(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListDeudoresModel MapToListDeudores(SqlDataReader reader)
        {
            return new ListDeudoresModel()
            {
                Id = Convert.ToInt32(reader["Id"]),
                Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                Latitud = reader["Latitud"]?.ToString() ?? string.Empty,
                Longitud = reader["Longitud"]?.ToString() ?? string.Empty,
                Recogido = reader["Recogido"]?.ToString() ?? string.Empty,
                Nota = reader["Nota"]?.ToString() ?? string.Empty,
                Estatus = reader["Estatus"]?.ToString() ?? string.Empty,
            };
        }
        public async Task<int> SaveDeudoresCoordenadas(int Id, string Latitud, string Longitud)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveDeudoresCoordenadas", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@Latitud", Latitud));
                        cmd.Parameters.Add(new SqlParameter("@Longitud", Longitud));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<int> SaveDeudoresbyName(DeudoresModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveDeudoresbyName", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", obj.Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Latitud", obj.Latitud));
                        cmd.Parameters.Add(new SqlParameter("@Longitud", obj.Longitud));
                        cmd.Parameters.Add(new SqlParameter("@Recogido", obj.Recogido));
                        cmd.Parameters.Add(new SqlParameter("@Nota", obj.Nota));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<int> SaveDeudores(DeudoresModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveDeudores", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", obj.Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Latitud", obj.Latitud));
                        cmd.Parameters.Add(new SqlParameter("@Longitud", obj.Longitud));
                        cmd.Parameters.Add(new SqlParameter("@Recogido", obj.Recogido));
                        cmd.Parameters.Add(new SqlParameter("@Nota", obj.Nota));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", obj.Estatus));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<int> SaveDeudabyFecha(DeudaModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveDeudabyFecha", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Cantidad", obj.Cantidad));
                        cmd.Parameters.Add(new SqlParameter("@Year", obj.Year));
                        cmd.Parameters.Add(new SqlParameter("@Mes", obj.Mes));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", obj.Estatus));
                        cmd.Parameters.Add(new SqlParameter("@IdDeudor", obj.IdDeudor));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        #endregion
        #region Instalacion
        public async Task<int> SaveInstalacion(InstalacionModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveInstalacion", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", obj.IdUsuarioM));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", obj.IdUsuario));
                        cmd.Parameters.Add(new SqlParameter("@Fecha_Instalacion", obj.Fecha_Instalacion));
                        cmd.Parameters.Add(new SqlParameter("@Modalidad", obj.Modalidad));
                        cmd.Parameters.Add(new SqlParameter("@RB", obj.RB));
                        cmd.Parameters.Add(new SqlParameter("@Antena", obj.Antena));
                        cmd.Parameters.Add(new SqlParameter("@Cable", obj.Cable));
                        cmd.Parameters.Add(new SqlParameter("@Router", obj.Router));
                        cmd.Parameters.Add(new SqlParameter("@Cargador", obj.Cargador));
                        cmd.Parameters.Add(new SqlParameter("@Tubo", obj.Tubo));
                        cmd.Parameters.Add(new SqlParameter("@IP", obj.IP));
                        cmd.Parameters.Add(new SqlParameter("@Sector", obj.Sector));
                        cmd.Parameters.Add(new SqlParameter("@Caja", obj.Caja));
                        cmd.Parameters.Add(new SqlParameter("@Puerto_Externo", obj.Puerto_Externo));
                        cmd.Parameters.Add(new SqlParameter("@Spliter", obj.Spliter));
                        cmd.Parameters.Add(new SqlParameter("@Puerto_Interno", obj.Puerto_Interno));
                        cmd.Parameters.Add(new SqlParameter("@Latitud", obj.Latitud));
                        cmd.Parameters.Add(new SqlParameter("@Longitud", obj.Longitud));
                        cmd.Parameters.Add(new SqlParameter("@Total", obj.Total));
                        cmd.Parameters.Add(new SqlParameter("@Nota", obj.Nota));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int Folio = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return Folio;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<InstalacionModel> GetInstalacionbyId(int Id)
        {
            InstalacionModel Result = new InstalacionModel();
            List<InstalacionModel> list = new List<InstalacionModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetInstalacionbyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToInstalacion(reader));
                            }
                            Result = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Result;
        }
        private InstalacionModel MapToInstalacion(SqlDataReader reader)
        {
            return new InstalacionModel()
            {
                Id = (int)reader["Id"],
                IdUsuarioM = (int)reader["IdUsuarioM"],
                IdUsuario = (int)reader["IdUsuario"],
                Folio = (int)reader["Folio"],
                Fecha_Instalacion = (DateTime)reader["Fecha_Instalacion"],
                Modalidad = (string)reader["Modalidad"],
                RB = (string)reader["RB"],
                Antena = (string)reader["Antena"],
                Cable = (string)reader["Cable"],
                Router = (string)reader["Router"],
                Cargador = (string)reader["Cargador"],
                Tubo = (string)reader["Tubo"],
                IP = (string)reader["IP"],
                Sector = (string)reader["Sector"],
                Caja = (int)reader["Caja"],
                Puerto_Externo = (string)reader["Puerto_Externo"],
                Spliter = (int)reader["Spliter"],
                Puerto_Interno = (int)reader["Puerto_Interno"],
                Latitud = (string)reader["Latitud"],
                Longitud = (string)reader["Longitud"],
                Total = (decimal)reader["Total"],
                Nota = (string)reader["Nota"],
            };
        }
        public async Task<List<ListInstalacionesModel>> GetInstalacionesbyIdUsuarioM(int IdUsuarioM)
        {
            List<ListInstalacionesModel> list = new List<ListInstalacionesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetInstalacionesbyIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListInstalaciones(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListInstalacionesModel MapToListInstalaciones(SqlDataReader reader)
        {
            return new ListInstalacionesModel()
            {
                Id = (int)reader["Id"],
                IdUsuarioM = (int)reader["IdUsuarioM"],
                Folio = (string)reader["Folio"],
                Fecha_Instalacion = (DateTime)reader["Fecha_Instalacion"],
                Modalidad = (string)reader["Modalidad"],
                Latitud = (string)reader["Latitud"],
                Longitud = (string)reader["Longitud"],
                Total = (decimal)reader["Total"],
            };
        }
        #endregion
        #region Extras
        public async Task<List<ListCostosExtrasModel>> GetCostoExtra(int IdUsuarioM, int IdDeudor, int IdExtra)
        {
            List<ListCostosExtrasModel> list = new List<ListCostosExtrasModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetCostoExtra", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        cmd.Parameters.Add(new SqlParameter("@IdDeudor", IdDeudor));
                        cmd.Parameters.Add(new SqlParameter("@IdExtra", IdExtra));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToCostosExtras(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListCostosExtrasModel MapToCostosExtras(SqlDataReader reader)
        {
            return new ListCostosExtrasModel()
            {
                Id = Convert.ToInt32(reader["Id"]),
                Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                TotalPendiente = Convert.ToDecimal(reader["TotalPendiente"]),
                Tipo = reader["Tipo"]?.ToString() ?? string.Empty,
            };
        }
        public async Task<bool> UpdateEstatusExtra(int Id, string Estatus)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusExtra", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", Estatus));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdateEstatusExtraDeudor(int Id, string Estatus)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusExtraDeudor", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", Estatus));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<int> SaveExtrasDeudor(ExtrasDeudorModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveExtrasDeudor", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Tipo", obj.Tipo));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", obj.Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Costo", obj.Costo));
                        cmd.Parameters.Add(new SqlParameter("@Descuento", obj.Descuento));
                        cmd.Parameters.Add(new SqlParameter("@Total", obj.Total));
                        cmd.Parameters.Add(new SqlParameter("@Fecha_Recibido", obj.Fecha_Recibido));
                        cmd.Parameters.Add(new SqlParameter("@Fecha_Reparacion", obj.Fecha_Reparacion));
                        cmd.Parameters.Add(new SqlParameter("@Fecha_Entregado", obj.Fecha_Entregado));
                        cmd.Parameters.Add(new SqlParameter("@Fecha_Recogido", obj.Fecha_Recogido));
                        cmd.Parameters.Add(new SqlParameter("@IdDeudor", obj.IdDeudor));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioRecibe", obj.IdUsuarioRecibe));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioRepara", obj.IdUsuarioRepara));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioEntrega", obj.IdUsuarioEntrega));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioRecoge", obj.IdUsuarioRecoge));
                        cmd.Parameters.Add(new SqlParameter("@Nota", obj.Nota));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public async Task<int> SaveExtras(ExtrasModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveExtras", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Tipo", obj.Tipo));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", obj.Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Costo", obj.Costo));
                        cmd.Parameters.Add(new SqlParameter("@Descuento", obj.Descuento));
                        cmd.Parameters.Add(new SqlParameter("@Total", obj.Total));
                        cmd.Parameters.Add(new SqlParameter("@Fecha_Recibido", obj.Fecha_Recibido));
                        cmd.Parameters.Add(new SqlParameter("@Fecha_Reparacion", obj.Fecha_Reparacion));
                        cmd.Parameters.Add(new SqlParameter("@Fecha_Entregado", obj.Fecha_Entregado));
                        cmd.Parameters.Add(new SqlParameter("@Fecha_Recogido", obj.Fecha_Recogido));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", obj.IdUsuarioM));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioRecibe", obj.IdUsuarioRecibe));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioRepara", obj.IdUsuarioRepara));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioEntrega", obj.IdUsuarioEntrega));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioRecoge", obj.IdUsuarioRecoge));
                        cmd.Parameters.Add(new SqlParameter("@Nota", obj.Nota));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<ExtrasDeudorModel> GetExtrasDeudorbyId(int Id)
        {
            ExtrasDeudorModel Extra = new ExtrasDeudorModel();
            List<ExtrasDeudorModel> list = new List<ExtrasDeudorModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetExtrasDeudorbyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToExtrasDeudor(reader));
                            }
                            Extra = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Extra;
        }
        public async Task<ExtrasModel> GetExtrabyId(int Id)
        {
            ExtrasModel Extra = new ExtrasModel();
            List<ExtrasModel> list = new List<ExtrasModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetExtrabyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToExtras(reader));
                            }
                            Extra = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Extra;
        }
        public async Task<List<ExtrasModel>> GetExtrasbyIdUsuarioM(int IdUsuarioM)
        {
            List<ExtrasModel> list = new List<ExtrasModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetExtrasbyIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToExtras(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ExtrasModel MapToExtras(SqlDataReader reader)
        {
            return new ExtrasModel()
            {
                Id = Convert.ToInt32(reader["Id"]),
                Tipo = reader["Tipo"]?.ToString() ?? string.Empty,
                Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                Costo = Convert.ToDecimal(reader["Costo"]),
                Descuento = Convert.ToDecimal(reader["Descuento"]),
                Total = Convert.ToDecimal(reader["Total"]),
                Fecha_Recibido = reader["Fecha_Recibido"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha_Recibido"]),
                Fecha_Reparacion = reader["Fecha_Reparacion"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha_Reparacion"]),
                Fecha_Entregado = reader["Fecha_Entregado"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha_Entregado"]),
                Fecha_Recogido = reader["Fecha_Recogido"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha_Recogido"]),
                Estatus = reader["Estatus"]?.ToString() ?? string.Empty,
                IdUsuarioM = Convert.ToInt32(reader["IdUsuarioM"]),
                IdUsuarioRecibe = reader["IdUsuarioRecibe"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["IdUsuarioRecibe"]),
                IdUsuarioRepara = reader["IdUsuarioRepara"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["IdUsuarioRepara"]),
                IdUsuarioEntrega = reader["IdUsuarioEntrega"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["IdUsuarioEntrega"]),
                IdUsuarioRecoge = reader["IdUsuarioRecoge"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["IdUsuarioRecoge"]),
                Nota = reader["Nota"]?.ToString() ?? string.Empty
            };
        }
        public async Task<List<ExtrasDeudorModel>> GetExtrasDeudorbyIdDeudor(int IdDeudor)
        {
            List<ExtrasDeudorModel> list = new List<ExtrasDeudorModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetExtrasDeudorbyIdDeudor", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdDeudor", IdDeudor));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToExtrasDeudor(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ExtrasDeudorModel MapToExtrasDeudor(SqlDataReader reader)
        {
            return new ExtrasDeudorModel()
            {
                Id = Convert.ToInt32(reader["Id"]),
                Tipo = reader["Tipo"]?.ToString() ?? string.Empty,
                Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                Costo = Convert.ToDecimal(reader["Costo"]),
                Descuento = Convert.ToDecimal(reader["Descuento"]),
                Total = Convert.ToDecimal(reader["Total"]),
                Fecha_Recibido = reader["Fecha_Recibido"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha_Recibido"]),
                Fecha_Reparacion = reader["Fecha_Reparacion"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha_Reparacion"]),
                Fecha_Entregado = reader["Fecha_Entregado"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha_Entregado"]),
                Fecha_Recogido = reader["Fecha_Recogido"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["Fecha_Recogido"]),
                Estatus = reader["Estatus"]?.ToString() ?? string.Empty,
                IdDeudor = Convert.ToInt32(reader["IdDeudor"]),
                IdUsuarioRecibe = reader["IdUsuarioRecibe"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["IdUsuarioRecibe"]),
                IdUsuarioRepara = reader["IdUsuarioRepara"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["IdUsuarioRepara"]),
                IdUsuarioEntrega = reader["IdUsuarioEntrega"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["IdUsuarioEntrega"]),
                IdUsuarioRecoge = reader["IdUsuarioRecoge"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["IdUsuarioRecoge"]),
                Nota = reader["Nota"]?.ToString() ?? string.Empty
            };
        }

        #endregion
        #region Prorrogas
        public async Task<bool> UpdateEstatusProrroga(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusProrroga", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<int> SaveProrroga(ProrrogaModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveProrroga", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Fecha", obj.Fecha));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", obj.IdUsuarioM));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<List<ListProrrogasModel>> GetProrrogasbyIdUsuarioM(int IdUsuarioM)
        {
            List<ListProrrogasModel> list = new List<ListProrrogasModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetProrrogasbyIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListProrrogas(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListProrrogasModel MapToListProrrogas(SqlDataReader reader)
        {
            return new ListProrrogasModel()
            {
                Id = (int)reader["Id"],
                Estatus = (string)reader["Estatus"],
                Fecha = (DateTime)reader["Fecha"]
            };
        }
        public async Task<ProrrogaModel> GetUltimaProrroga(int IdUsuarioM)
        {
            ProrrogaModel pro = new ProrrogaModel();
            List<ProrrogaModel> list = new List<ProrrogaModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUltimaProrroga", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToProrroga(reader));
                            }
                            pro = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return pro;
        }
        public async Task<ProrrogaModel> GetProrrogasbyId(int Id)
        {
            ProrrogaModel pro = new ProrrogaModel();
            List<ProrrogaModel> list = new List<ProrrogaModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetProrrogasbyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToProrroga(reader));
                            }
                            pro = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return pro;
        }
        private ProrrogaModel MapToProrroga(SqlDataReader reader)
        {
            return new ProrrogaModel()
            {
                Id = (int)reader["Id"],
                IdUsuarioM = (int)reader["IdUsuarioM"],
                Estatus = (bool)reader["Estatus"],
                Fecha = (DateTime)reader["Fecha"]
            };
        }
        #endregion
        #region TipoUsuarios
        public async Task<List<ListTiposUsuarioModel>> GetTipos()
        {
            List<ListTiposUsuarioModel> list = new List<ListTiposUsuarioModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetTipos", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToTipos(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListTiposUsuarioModel MapToTipos(SqlDataReader reader)
        {
            return new ListTiposUsuarioModel()
            {
                Id = (int)reader["Id"],
                TipoUsuario = (string)reader["TipoUsuario"],
            };
        }
        #endregion
        #region Usuarios
        public async Task<bool> SaveUsuario(UserModel us, string Nombre)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveUsuario", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", us.Id));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Usuario", us.Usuario));
                        cmd.Parameters.Add(new SqlParameter("@Password", us.Password));
                        cmd.Parameters.Add(new SqlParameter("@IdTipoUsuario", us.IdTipoUsuario));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdateEstatusUsuario(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusUsuario", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<List<ListUsuariosModel>> GetUsuarios(string Nombre, string Usuario)
        {
            List<ListUsuariosModel> list = new List<ListUsuariosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuarios", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Usuario", Usuario));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListUsuarios(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<ListUsuariosModel> GetUsuariosbyId(int Id)
        {
            ListUsuariosModel result = new ListUsuariosModel();
            List<ListUsuariosModel> list = new List<ListUsuariosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuariosbyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListUsuarios(reader));
                            }
                            result = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return result;
        }
        private ListUsuariosModel MapToListUsuarios(SqlDataReader reader)
        {
            return new ListUsuariosModel()
            {
                Id = (int)reader["Id"],
                Nombre = (string)reader["Nombre"],
                Usuario = (string)reader["Usuario"],
                Password = (string)reader["Password"],
                Estatus = Convert.IsDBNull(reader["Estatus"]) ? string.Empty : (string)reader["Estatus"],
                IdTipo = (int)reader["IdTipo"],
                TipoUsuario = (string)reader["TipoUsuario"],
            };
        }
        #endregion
        #region IPS
        public async Task<string> GetIPExist(int IdMikrotik, bool IsAntena, string IP)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetIPExist", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        // Parámetros obligatorios para el SP
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));
                        cmd.Parameters.Add(new SqlParameter("@IP", IP));
                        await sql.OpenAsync().ConfigureAwait(false);

                        // ExecuteScalarAsync ejecuta la consulta y retorna únicamente la 1ra columna de la 1ra fila
                        object result = await cmd.ExecuteScalarAsync().ConfigureAwait(false);

                        // Si no devolvió NULL o DBNull, lo retornamos como string
                        if (result != null && result != DBNull.Value)
                        {
                            return result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Puedes registrar la excepción si lo requieres
            }

            return string.Empty;
        }
        public async Task<string> GetIPDisponibleAdresslist(int IdMikrotik, bool IsAntena)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetIPDisponibleAdresslist", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        // Parámetros obligatorios para el SP
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));
                        await sql.OpenAsync().ConfigureAwait(false);

                        // ExecuteScalarAsync ejecuta la consulta y retorna únicamente la 1ra columna de la 1ra fila
                        object result = await cmd.ExecuteScalarAsync().ConfigureAwait(false);

                        // Si no devolvió NULL o DBNull, lo retornamos como string
                        if (result != null && result != DBNull.Value)
                        {
                            return result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Puedes registrar la excepción si lo requieres
            }

            return string.Empty;
        }
        public async Task<string> GetIPDisponible(int IdMikrotik, bool IsAntena,string IPNousar)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetIPDisponible", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        // Parámetros obligatorios para el SP
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));
                        cmd.Parameters.Add(new SqlParameter("@IPNousar", IPNousar));
                        await sql.OpenAsync().ConfigureAwait(false);

                        // ExecuteScalarAsync ejecuta la consulta y retorna únicamente la 1ra columna de la 1ra fila
                        object result = await cmd.ExecuteScalarAsync().ConfigureAwait(false);

                        // Si no devolvió NULL o DBNull, lo retornamos como string
                        if (result != null && result != DBNull.Value)
                        {
                            return result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Puedes registrar la excepción si lo requieres
            }

            return string.Empty;
        }
        #endregion
        #region Pools
        public async Task<bool> UpdateEstatusPool(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusPool", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<List<ListPoolsModel>> GetPools()
        {
            List<ListPoolsModel> list = new List<ListPoolsModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPools", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToLisPools(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<ListPoolsModel>> GetPoolsbyIdMikrotik(int IdMikrotik, bool Faltantes)
        {
            List<ListPoolsModel> list = new List<ListPoolsModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPoolsbyIdMikrotik", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@Completado", Faltantes));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToLisPools(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListPoolsModel MapToLisPools(SqlDataReader reader)
        {
            return new ListPoolsModel()
            {
                Id = (int)reader["Id"],
                IP = (string)reader["IP"],
                IdMikrotik = (int)reader["IdMikrotik"],
                Mikrotik = (string)reader["Mikrotik"],
                Estatus = (string)reader["Estatus"],
                Completado = (string)reader["Completado"],
            };
        }
        public async Task<bool> SavePool(int IdMikrotik, string IP, bool Completado)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SavePool", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IP", IP));
                        cmd.Parameters.Add(new SqlParameter("@Completado", Completado));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion
        #region HistorialMovimientos
        public async Task<bool> UpdateEstatusHistorialMovimiento(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusHistorialMovimiento", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> SaveHistorialMovimientos(HistorialMovimientosModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveHistorialMovimientos", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Descripcion", obj.Descripcion));
                        cmd.Parameters.Add(new SqlParameter("@Pagina", obj.Pagina));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", obj.IdUsuario));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", obj.Estatus));
                        cmd.Parameters.Add(new SqlParameter("@Address", obj.Address));
                        cmd.Parameters.Add(new SqlParameter("@Comment", obj.Comment));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", obj.IsAntena));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", obj.IdMikrotik));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<List<ListHistorialMovimientosModel>> GetHistorialMovimientos(DateTime Desde, DateTime Hasta)
        {
            List<ListHistorialMovimientosModel> list = new List<ListHistorialMovimientosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetHistorialMovimientos", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Desde", Desde));
                        cmd.Parameters.Add(new SqlParameter("@Hasta", Hasta));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListHistorialMovimientos(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<ListHistorialMovimientosModel>> GetHistorialMovimientosUrgentes()
        {
            List<ListHistorialMovimientosModel> list = new List<ListHistorialMovimientosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetHistorialMovimientosUrgentes", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListHistorialMovimientos(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListHistorialMovimientosModel MapToListHistorialMovimientos(SqlDataReader reader)
        {
            return new ListHistorialMovimientosModel()
            {
                Id = (int)reader["Id"],
                Descripcion = (string)reader["Descripcion"],
                Pagina = (string)reader["Pagina"],
                Usuario = (string)reader["Usuario"],
                FechaCreacion = (DateTime)reader["FechaCreacion"],
                Estatus = (string)reader["Estatus"],
                IdMikrotik = Convert.IsDBNull(reader["IdMikrotik"]) ? 0 : (int)reader["IdMikrotik"],
                Address = Convert.IsDBNull(reader["Address"]) ? string.Empty : (string)reader["Address"],
                Comment = Convert.IsDBNull(reader["Comment"]) ? string.Empty : (string)reader["Comment"],
                IsAntena = Convert.IsDBNull(reader["IsAntena"]) ? false : (bool)reader["IsAntena"],
            };
        }
        #endregion
        #region TiempoDefinido
        public async Task<bool> UpdateEstatusTiempoCambio(int Id, string Status)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusTiempoCambio", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", Status));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<List<ListTiempoCambioModel>> GetTiempoCambioByIdUsuarioM(int IdUsuarioM)
        {
            List<ListTiempoCambioModel> list = new List<ListTiempoCambioModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetTiempoCambioByIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListTiempoCambio(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<ListTiempoCambioModel>> GetTiempoCambio(int IdUSuarioM, DateTime FechaInicio, DateTime FechaFin)
        {
            List<ListTiempoCambioModel> list = new List<ListTiempoCambioModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetTiempoCambio", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUSuarioM", IdUSuarioM));
                        cmd.Parameters.Add(new SqlParameter("@FechaInicio", FechaInicio));
                        cmd.Parameters.Add(new SqlParameter("@FechaFin", FechaFin));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListTiempoCambio(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<TiempoCambioModel>> GetTiempoCambioforDetalles(int IdUsuarioM, DateTime FechaInicio, DateTime FechaFin)
        {
            List<TiempoCambioModel> list = new List<TiempoCambioModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetTiempoCambioforDetalles", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        cmd.Parameters.Add(new SqlParameter("@FechaInicio", FechaInicio));
                        cmd.Parameters.Add(new SqlParameter("@FechaFin", FechaFin));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToTiempoCambio(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<TiempoCambioModel> GetTiempoCambiobyId(int Id)
        {
            TiempoCambioModel tc = new TiempoCambioModel();
            List<TiempoCambioModel> list = new List<TiempoCambioModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetTiempoCambiobyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToTiempoCambio(reader));
                            }
                            tc = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return tc;
        }
        private TiempoCambioModel MapToTiempoCambio(SqlDataReader reader)
        {
            return new TiempoCambioModel()
            {
                Id = (int)reader["Id"],
                Dias = (int)reader["Dias"],
                Horas = (int)reader["Horas"],
                FechaInicio = (DateTime)reader["FechaInicio"],
                FechaFin = (DateTime)reader["FechaFin"],
                Estatus = (string)reader["Estatus"],
                Modo = (string)reader["Modo"],
                IdUsuarioM = (int)reader["IdUsuarioM"],
                Nota = Convert.IsDBNull(reader["Nota"]) ? string.Empty : (string)reader["Nota"],
                IdPlan = (int)reader["IdPlan"],
                Plan = (string)reader["Plan"],
                IdMikrotikReceptor = (int)reader["IdMikrotikReceptor"],
                IdMikrotikOriginal = (int)reader["IdMikrotikOriginal"],
                IdPlanOriginal = (int)reader["IdPlanOriginal"],
                CommentPassNuevo = (string)reader["CommentPassNuevo"],
                CommentPassOriginal = (string)reader["CommentPassOriginal"]
            };
        }
        private ListTiempoCambioModel MapToListTiempoCambio(SqlDataReader reader)
        {
            return new ListTiempoCambioModel()
            {
                Id = (int)reader["Id"],
                Dias = (int)reader["Dias"],
                Horas = (int)reader["Horas"],
                FechaInicio = (string)reader["FechaInicio"],
                FechaFin = (string)reader["FechaFin"],
                Estatus = (string)reader["Estatus"],
                Modo = (string)reader["Modo"],
                IdUsuarioM = (int)reader["IdUsuarioM"],
                Usuario = (string)reader["Usuario"],
                Nota = Convert.IsDBNull(reader["Nota"]) ? string.Empty : (string)reader["Nota"],
                IdPlanNuevo = (int)reader["IdPlanNuevo"],
                PlanNuevo = (string)reader["PlanNuevo"],
                IdMikrotikReceptor = (int)reader["IdMikrotikReceptor"],
                MikrotikNuevo = (string)reader["MikrotikNuevo"],
                IdPlanRetorno = (int)reader["IdPlanRetorno"],
                PlanRetorno = (string)reader["PlanRetorno"],
                IdMikrotikOriginal = (int)reader["IdMikrotikOriginal"],
                MikrotikOriginal = (string)reader["MikrotikOriginal"],
                CommentPassOriginal = (string)reader["CommentPassOriginal"],
                CommentPassNuevo = (string)reader["CommentPassNuevo"],
            };
        }
        public async Task<bool> SaveTiempoCambio(TiempoCambioModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveTiempoCambio", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Dias", obj.Dias));
                        cmd.Parameters.Add(new SqlParameter("@Horas", obj.Horas));
                        cmd.Parameters.Add(new SqlParameter("@FechaInicio", obj.FechaInicio));
                        cmd.Parameters.Add(new SqlParameter("@FechaFin", obj.FechaFin));
                        cmd.Parameters.Add(new SqlParameter("@Modo", obj.Modo));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", obj.IdUsuarioM));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", obj.Estatus));
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", obj.IdPlan));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotikReceptor", obj.IdMikrotikReceptor));
                        cmd.Parameters.Add(new SqlParameter("@IdPlanOriginal", obj.IdPlanOriginal));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotikOriginal", obj.IdMikrotikOriginal));
                        cmd.Parameters.Add(new SqlParameter("@Nota", obj.Nota));
                        cmd.Parameters.Add(new SqlParameter("@CommentPassNuevo", obj.CommentPassNuevo));
                        cmd.Parameters.Add(new SqlParameter("@CommentPassOriginal", obj.CommentPassOriginal));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion
        #region HistorialPagos
        public async Task<bool> UpdateNotaExtra(int Id, string NotaExtra, bool Extra)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateNotaExtra", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@NotaExtra", NotaExtra));
                        cmd.Parameters.Add(new SqlParameter("@HistorialExtra", Extra));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<HistorialPagosExtrasModel> GetHistorialPagosExtrasById(int Id)
        {
            HistorialPagosExtrasModel obj = new HistorialPagosExtrasModel();
            List<HistorialPagosExtrasModel> list = new List<HistorialPagosExtrasModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetHistorialPagosExtrasById", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToHistorialPagosExtras(reader));
                            }
                            obj = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return obj;
        }
        private HistorialPagosExtrasModel MapToHistorialPagosExtras(SqlDataReader reader)
        {
            return new HistorialPagosExtrasModel()
            {
                Id = (int)reader["Id"],
                FechaRecibido = (DateTime)reader["FechaRecibido"],
                Cantidad = (decimal)reader["Cantidad"],
                Comentario = (string)reader["Comentario"],
                IdBanco = (int)reader["IdBanco"],
                Referencia = (string)reader["Referencia"],
                Imagen = Convert.IsDBNull(reader["Imagen"]) ? null : (byte[])reader["Imagen"],
                IdExtra = (int)reader["IdExtra"],
                IdUsuario = (int)reader["IdUsuario"],
            };
        }

        public async Task<HistorialPagosModel> GetHistorialPagosById(int Id)
        {
            HistorialPagosModel obj = new HistorialPagosModel();
            List<HistorialPagosModel> list = new List<HistorialPagosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetHistorialPagosById", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToHistorialPagos(reader));
                            }
                            obj = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return obj;
        }
        private HistorialPagosModel MapToHistorialPagos(SqlDataReader reader)
        {
            return new HistorialPagosModel()
            {
                Id = (int)reader["Id"],
                Condonacion = (bool)reader["Condonacion"],
                FechaRecibido = (DateTime)reader["FechaRecibido"],
                Cantidad = (decimal)reader["Cantidad"],
                Comentario = (string)reader["Comentario"],
                IdBanco = (int)reader["IdBanco"],
                Referencia = (string)reader["Referencia"],
                Imagen = Convert.IsDBNull(reader["Imagen"]) ? null : (byte[])reader["Imagen"],
                IdMensualidad = (int)reader["IdMensualidad"],
                IdUsuario = (int)reader["IdUsuario"],
            };
        }
        public async Task<int> SaveHistorialPagos(HistorialPagosModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveHistorialPagos", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@FechaRecibido", obj.FechaRecibido));
                        cmd.Parameters.Add(new SqlParameter("@Cantidad", obj.Cantidad));
                        cmd.Parameters.Add(new SqlParameter("@IdMensualidad", obj.IdMensualidad));
                        cmd.Parameters.Add(new SqlParameter("@Comentario", obj.Comentario));
                        cmd.Parameters.Add(new SqlParameter("@IdBanco", obj.IdBanco));
                        cmd.Parameters.Add(new SqlParameter("@Referencia", obj.Referencia));
                        cmd.Parameters.Add(new SqlParameter("@Imagen", obj.Imagen));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", obj.IdUsuario));
                        cmd.Parameters.Add(new SqlParameter("@Condonacion", obj.Condonacion));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<List<ListHistorialPagosModel>> GetHistorialPagosExtras(int IdExtra, string Referencia, int Id, int IdBanco,bool Deudor)
        {
            List<ListHistorialPagosModel> list = new List<ListHistorialPagosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetHistorialPagosExtras", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdExtra", IdExtra));
                        cmd.Parameters.Add(new SqlParameter("@Referencia", Referencia));
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@IdBanco", IdBanco));
                        cmd.Parameters.Add(new SqlParameter("@Deudor", Deudor));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListHistorialPagos(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
     

        public async Task<int> SaveHistorialPagosExtras(HistorialPagosExtrasModel obj, bool Deudor)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveHistorialPagosExtras", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@FechaRecibido", obj.FechaRecibido));
                        cmd.Parameters.Add(new SqlParameter("@Cantidad", obj.Cantidad));
                        cmd.Parameters.Add(new SqlParameter("@IdExtra", obj.IdExtra));
                        cmd.Parameters.Add(new SqlParameter("@Comentario", obj.Comentario));
                        cmd.Parameters.Add(new SqlParameter("@IdBanco", obj.IdBanco));
                        cmd.Parameters.Add(new SqlParameter("@Referencia", obj.Referencia));
                        cmd.Parameters.Add(new SqlParameter("@Imagen", obj.Imagen));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", obj.IdUsuario));
                        cmd.Parameters.Add(new SqlParameter("@Deudor", Deudor));                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;
                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public async Task<bool> UpdateEstatusHistorialPagos(int Id, bool IsExtra)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusHistorialPagos", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@IsExtra", IsExtra));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<ListHistorialPagosModel>> GetHistorialPagos(int IdMensualidad, string Referencia, int Id, int IdBanco)
        {
            List<ListHistorialPagosModel> list = new List<ListHistorialPagosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetHistorialPagos", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMensualidad", IdMensualidad));
                        cmd.Parameters.Add(new SqlParameter("@Referencia", Referencia));
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@IdBanco", IdBanco));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListHistorialPagos(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        private ListHistorialPagosModel MapToListHistorialPagos(SqlDataReader reader)
        {
            return new ListHistorialPagosModel()
            {
                Id = (int)reader["Id"],
                FechaRecibido = (DateTime)reader["FechaRecibido"],
                PagoCondonado = (string)reader["Condonado"],
                Cantidad = (decimal)reader["Cantidad"],
                Estatus = (string)reader["Estatus"],
                Banco = (string)reader["Banco"],
                Referencia = (string)reader["Referencia"],
                Responsable = (string)reader["Responsable"],
            };
        }
        #endregion
        #region Pagina
        public async Task<List<ListConfigImpressionsModel>> GetConfigImpressions(string Tipo)
        {
            List<ListConfigImpressionsModel> list = new List<ListConfigImpressionsModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetConfigImpressions", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Tipo", Tipo));

                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToConfigImpressions(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListConfigImpressionsModel MapToConfigImpressions(SqlDataReader reader)
        {
            return new ListConfigImpressionsModel()
            {
                Name = (string)reader["Name"],
                FontSize = (int)reader["FontSize"],
                FontStyle = (string)reader["FontStyle"],
                FontColor = (string)reader["FontColor"],
            };
        }
        public async Task<ConfigPageModel> GetConfigPage()
        {
            ConfigPageModel Result = new ConfigPageModel();
            List<ConfigPageModel> list = new List<ConfigPageModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetConfigPage", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToConfigPage(reader));
                            }
                            Result = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Result = null;
            }
            return Result;
        }
        private ConfigPageModel MapToConfigPage(SqlDataReader reader)
        {
            return new ConfigPageModel()
            {
                Page = (string)reader["Page"],
                Spacing = 0,
                Align = string.Empty,
                Width = 0,
                HightLine = 0,
                ColorLine = string.Empty,
                WidthPage = (decimal)reader["WidthPage"],
                HightPage = (decimal)reader["HightPage"],
            };
        }
        #endregion
        #region Mensualidades
        public async Task<bool> UpdateEstatusMensualidad(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusMensualidad", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<ListMensualidadesModel>> GetExistMensualidadProxima(int IdUsuarioM, int IdMensualidad, DateTime FechaInicio, DateTime FechaFin)
        {
            List<ListMensualidadesModel> list = new List<ListMensualidadesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetExistMensualidadProxima", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        cmd.Parameters.Add(new SqlParameter("@IdMensualidad", IdMensualidad));
                        cmd.Parameters.Add(new SqlParameter("@Desde", FechaInicio));
                        cmd.Parameters.Add(new SqlParameter("@Hasta", FechaFin));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListMensualidades(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        public async Task<List<MensualidadModel>> GetFaltantesPagarbyIdUsuarioM(int IdUsuarioM)
        {
            List<MensualidadModel> list = new List<MensualidadModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetFaltantesPagarbyIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToMensualidades(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        public async Task<List<MensualidadModel>> GetRevisionMensualidades(int IdUsuarioM)
        {
            List<MensualidadModel> list = new List<MensualidadModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetRevisionMensualidades", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToMensualidades(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        public async Task<MensualidadModel> GetUltimaMensualidadbyIdUsuarioM(int IdUsuarioM)
        {
            MensualidadModel mensualidad = new MensualidadModel();
            List<MensualidadModel> list = new List<MensualidadModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUltimaMensualidadbyIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToMensualidades(reader));
                            }
                            mensualidad = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return mensualidad;
        }
        public async Task<MensualidadModel> GetMensualidadbyId(int Id)
        {
            MensualidadModel mensualidad = new MensualidadModel();
            List<MensualidadModel> list = new List<MensualidadModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMensualidadbyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToMensualidades(reader));
                            }
                            mensualidad = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return mensualidad;
        }
        public async Task<List<ListMensualidadesModel>> GetMensualidades(int IdUsuarioM)
        {
            List<ListMensualidadesModel> list = new List<ListMensualidadesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMensualidades", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListMensualidades(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        public async Task<List<MensualidadModel>> GetMensualidadesAfectadas(int IdUsuarioM, DateTime FechaInicioCambio, DateTime FechaFinCambio)
        {
            List<MensualidadModel> list = new List<MensualidadModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMensualidadesAfectadas", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        cmd.Parameters.Add(new SqlParameter("@FechaInicioCambio", FechaInicioCambio));
                        cmd.Parameters.Add(new SqlParameter("@FechaFinCambio", FechaFinCambio));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToMensualidades(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        public async Task<List<ListMensualidadesModel>> GetMensualidadbyIdUsuarioM(int IdUsuarioM)
        {
            List<ListMensualidadesModel> list = new List<ListMensualidadesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMensualidadbyIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListMensualidades(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        public async Task<List<ListMensualidadesModel>> GetExistMensualidadesbyUserM(int IdUsuarioM)
        {
            List<ListMensualidadesModel> list = new List<ListMensualidadesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetExistMensualidadesbyUserM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListMensualidades(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        private ListMensualidadesModel MapToListMensualidades(SqlDataReader reader)
        {
            return new ListMensualidadesModel()
            {
                Id = (int)reader["Id"],
                DiaCorte = (int)reader["DiaCorte"],
                FechaInicio = (DateTime)reader["FechaInicio"],
                FechaLimite = (DateTime)reader["FechaLimite"],
                Responsable = (string)reader["Responsable"],
                Mensualidad = (decimal)reader["Mensualidad"],
                Recibido = (decimal)reader["Recibido"],
                Condonado = (decimal)reader["Condonado"],
                Faltante = (decimal)reader["Faltante"],
                Estatus = (string)reader["Estatus"],
            };
        }
        private MensualidadModel MapToMensualidades(SqlDataReader reader)
        {
            return new MensualidadModel()
            {
                Id = (int)reader["Id"],
                Pagado = (bool)reader["Pagado"],
                IdUsuarioM = (int)reader["IdUsuarioM"],
                DiaCorte = (int)reader["DiaCorte"],
                FechaInicio = (DateTime)reader["FechaInicio"],
                FechaLimite = (DateTime)reader["FechaLimite"],
                IdUsuario = (int)reader["IdUsuario"],
                Mensualidad = (decimal)reader["Mensualidad"],
                Estatus = (bool)reader["Estatus"],
            };
        }
        public async Task<int> SaveMensualidad(MensualidadModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveMensualidad", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Pagado", obj.Pagado));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", obj.IdUsuarioM));
                        cmd.Parameters.Add(new SqlParameter("@DiaCorte", obj.DiaCorte));
                        cmd.Parameters.Add(new SqlParameter("@FechaInicio", obj.FechaInicio));
                        cmd.Parameters.Add(new SqlParameter("@FechaLimite", obj.FechaLimite));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", obj.IdUsuario));
                        cmd.Parameters.Add(new SqlParameter("@Mensualidad", obj.Mensualidad));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;

                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<List<UsuariosandPlanesModel>> GetUsuariosandPlanes(int IdCliente, int IdUsuario, string Titular, string Usuario)
        {
            List<UsuariosandPlanesModel> list = new List<UsuariosandPlanesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuariosandPlanes", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdCliente", IdCliente));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", IdUsuario));
                        cmd.Parameters.Add(new SqlParameter("@Titular", Titular));
                        cmd.Parameters.Add(new SqlParameter("@Usuario", Usuario));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToUsuariosandPlanes(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        private UsuariosandPlanesModel MapToUsuariosandPlanes(SqlDataReader reader)
        {
            return new UsuariosandPlanesModel()
            {
                IdCliente = (int)reader["IdCliente"],
                Titular = (string)reader["Titular"],
                IdUser = (int)reader["IdUser"],
                Usuario = (string)reader["Usuario"],
                IdPlan = (int)reader["IdPlan"],
                Plan = (string)reader["Plan"],
                Estatus = (string)reader["Estatus"],
                Mikrotik = (string)reader["Mikrotik"],
                Mensualidad = (string)reader["Mensualidad"],
            };
        }
        #endregion

        #region Bancos
        public async Task<List<ListBancosModel>> GetBancosActivos()
        {
            List<ListBancosModel> list = new List<ListBancosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetBancosActivos", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListBancos(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        public async Task<List<ListBancosModel>> GetBancos(string Nombre, string Tipo)
        {
            List<ListBancosModel> list = new List<ListBancosModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetBancos", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Tipo", Tipo));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListBancos(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return list;
        }
        private ListBancosModel MapToListBancos(SqlDataReader reader)
        {
            return new ListBancosModel()
            {
                Id = (int)reader["Id"],
                Nombre = (string)reader["Nombre"],
                Tipo = (string)reader["Tipo"],
                Estatus = (string)reader["Estatus"],
            };
        }
        public async Task<bool> UpdateStatusBanco(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateStatusBanco", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> SaveBanco(int Id, string Nombre, string Tipo)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveBanco", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Tipo", Tipo));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        private BancoModel MapToBanco(SqlDataReader reader)
        {
            return new BancoModel()
            {
                Id = (int)reader["Id"],
                Nombre = (string)reader["Nombre"],
                Tipo = (string)reader["Tipo"],
                Estatus = (bool)reader["Estatus"],
            };
        }
        public async Task<BancoModel> GetBancobyId(int Id)
        {
            BancoModel obj = new BancoModel();
            List<BancoModel> list = new List<BancoModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetBancobyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToBanco(reader));
                            }
                            obj = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return obj;
        }
        #endregion
        #region Comments
        public async Task<CommentModel> GetCommentbyId(int Id)
        {
            CommentModel obj = new CommentModel();
            List<CommentModel> list = new List<CommentModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetCommentbyId", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToComment(reader));
                            }
                            obj = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return obj;
        }
        private CommentModel MapToComment(SqlDataReader reader)
        {
            return new CommentModel()
            {
                Id = (int)reader["Id"],
                Nombre = (string)reader["Nombre"],
                IdMikrotik = (int)reader["IdMikrotik"],
                Estatus = (bool)reader["Estatus"],
            };
        }

        public async Task<bool> UpdateEstatusComment(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusComment", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<int> SaveComment(int Id, string Nombre, int IdMikrotik)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveComment", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;

                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<List<ListCommentsModel>> GetCommentsbyIdMikrotik(int IdMikrotik)
        {
            List<ListCommentsModel> list = new List<ListCommentsModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetCommentsbyIdMikrotik", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListComments(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<ListCommentsModel>> GetComments(string Nombre)
        {
            List<ListCommentsModel> list = new List<ListCommentsModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetComments", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListComments(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListCommentsModel MapToListComments(SqlDataReader reader)
        {
            return new ListCommentsModel()
            {
                Id = (int)reader["Id"],
                Nombre = (string)reader["Nombre"],
                IdMikrotik = (int)reader["IdMikrotik"],
                Mikrotik = (string)reader["Mikrotik"],
                Estatus = Convert.IsDBNull(reader["Estatus"]) ? string.Empty : (string)reader["Estatus"],
            };
        }
        #endregion
        #region Planes
        public async Task<List<PlanesModel>> GetPlanes(bool IsAntena)
        {
            List<PlanesModel> list = new List<PlanesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPlanes", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToPlanes(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private PlanesModel MapToPlanes(SqlDataReader reader)
        {
            return new PlanesModel()
            {
                Id = (int)reader["Id"],
                Nombre = (string)reader["Nombre"],
                Precio = (decimal)reader["Precio"],
                Velocidad = (string)reader["Velocidad"],
                Estatus = (bool)reader["Estatus"],
                IsAntena = (bool)reader["IsAntena"],
            };
        }

        public async Task<int> GetCountUsuariosByPlan(int IdPlan)
        {
            int CantidadDUsuarios = 0;
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetCountUsuariosByPlan", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", IdPlan));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        CantidadDUsuarios = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;

                    }
                }
            }
            catch (Exception ex)
            {
                CantidadDUsuarios = 0;
            }
            return CantidadDUsuarios;
        }
        public async Task<List<ListPlanesModel>> GetPlanesbyName(string Nombre, bool? IsAntena, bool PorUsuarios)
        {
            List<ListPlanesModel> list = new List<ListPlanesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPlanesbyName", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));
                        cmd.Parameters.Add(new SqlParameter("@ParaSeleccion", PorUsuarios));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListPlanes(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListPlanesModel MapToListPlanes(SqlDataReader reader)
        {
            return new ListPlanesModel()
            {
                Id = (int)reader["Id"],
                Mikrotik = (string)reader["Mikrotik"],
                Nombre = (string)reader["Nombre"],
                Precio = (decimal)reader["Precio"],
                Velocidad = Convert.IsDBNull(reader["Velocidad"]) ? string.Empty : (string)reader["Velocidad"],
                Estatus = Convert.IsDBNull(reader["Estatus"]) ? string.Empty : (string)reader["Estatus"],
                PlanDe = Convert.IsDBNull(reader["PlanDe"]) ? string.Empty : (string)reader["PlanDe"],
            };
        }
        public async Task<List<ListPlanesAnidadosDetalleModel>> GetPlanesAnidadosDetalles(int IdPlan)
        {
            List<ListPlanesAnidadosDetalleModel> list = new List<ListPlanesAnidadosDetalleModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPlanesAnidadosDetalles", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", IdPlan));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListPlanesAnidadosDetalle(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListPlanesAnidadosDetalleModel MapToListPlanesAnidadosDetalle(SqlDataReader reader)
        {
            return new ListPlanesAnidadosDetalleModel()
            {
                Id = (int)reader["Id"],
                Mikrotik = (string)reader["Mikrotik"],
                IP = (string)reader["IP"],
                Estatus = (string)reader["Estatus"],
            };
        }
        public async Task<bool> UpdateEstatusPlan(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusPlan", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<PlanModel> GetPlanById(int Id)
        {
            PlanModel response = new PlanModel();
            List<PlanModel> list = new List<PlanModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPlanById", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToPlan(reader));
                            }
                            response = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<List<PlanModel>> GetPlanesByIdMikrotik(int IdMikrotik)
        {
            List<PlanModel> list = new List<PlanModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPlanesByIdMikrotik", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToPlan(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                list = null;
            }
            return list;
        }
        public async Task<PlanModel> GetPlanByIdUsuarioM(int IdUsuarioM)
        {
            PlanModel response = new PlanModel();
            List<PlanModel> list = new List<PlanModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPlanByIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuarioM", IdUsuarioM));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToPlan(reader));
                            }
                            response = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<PlanModel> GetPlanByVelocidad(string Velocidad, bool IsAntena)
        {
            PlanModel response = new PlanModel();
            List<PlanModel> list = new List<PlanModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPlanByVelocidad", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Velocidad", Velocidad));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToPlan(reader));
                            }
                            response = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        private PlanModel MapToPlan(SqlDataReader reader)
        {
            return new PlanModel()
            {
                Id = (int)reader["Id"],
                IdMikrotik = (int)reader["IdMikrotik"],
                Nombre = (string)reader["Nombre"],
                Precio = Convert.IsDBNull(reader["Precio"]) ? 0 : (decimal)reader["Precio"],
                Velocidad = Convert.IsDBNull(reader["Velocidad"]) ? string.Empty : (string)reader["Velocidad"],
                Estatus = Convert.IsDBNull(reader["Estatus"]) ? false : (bool)reader["Estatus"],
                IsAntena = Convert.IsDBNull(reader["IsAntena"]) ? false : (bool)reader["IsAntena"],
            };
        }
        public async Task<int> SavePlan(PlanModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SavePlan", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", obj.IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", obj.Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Precio", obj.Precio));
                        cmd.Parameters.Add(new SqlParameter("@Velocidad", obj.Velocidad));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", obj.IsAntena));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;

                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<int> SavePlanByMigracion(PlanModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SavePlanByMigracion", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", obj.IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@Velocidad", obj.Velocidad));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", obj.IsAntena));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;

                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<bool> UpdateIdPlanInterno(int Id, string IdPlanInterno)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateIdPlanInterno", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@IdPlanInterno", IdPlanInterno));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<int> SavePlanAnidadoByMigracion(PlanAnidadoModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SavePlanAnidadoByMigracion", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", obj.IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IdPlanInterno", obj.IdPlanInterno));
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", obj.IdPlan));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", obj.IsAntena));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;

                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<bool> UpdateStatusPlanesAnidado(int IdPlanAnidado, bool Estatus)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateStatusPlanesAnidado", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", IdPlanAnidado));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", Estatus));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<PlanAnidadoModel> GetPlanesAnidadosbyParametros(int IdMikrotik, int IdPlan)
        {
            PlanAnidadoModel response = new PlanAnidadoModel();
            List<PlanAnidadoModel> list = new List<PlanAnidadoModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetPlanesAnidadosbyParametros", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", IdPlan));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToPlanesAnidados(reader));
                            }
                            response = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return response;
        }
        private PlanAnidadoModel MapToPlanesAnidados(SqlDataReader reader)
        {
            return new PlanAnidadoModel()
            {
                Id = (int)reader["Id"],
                IdMikrotik = (int)reader["IdMikrotik"],
                IdPlanInterno = Convert.IsDBNull(reader["IdPlanInterno"]) ? string.Empty : (string)reader["IdPlanInterno"],
                IdPlan = (int)reader["IdPlan"],
                IsAntena = Convert.IsDBNull(reader["IsAntena"]) ? false : (bool)reader["IsAntena"],
            };
        }

        #endregion
        #region Users
        public async Task<UserModel> GetUserbyNameAndPassword(string Usuario, string Password)
        {
            UserModel response = new UserModel();
            List<UserModel> list = new List<UserModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUserbyNameAndPassword", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Usuario", Usuario));
                        cmd.Parameters.Add(new SqlParameter("@Password", Password));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToUser(reader));
                            }
                            response = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        private UserModel MapToUser(SqlDataReader reader)
        {
            return new UserModel()
            {
                Id = (int)reader["Id"],
                Usuario = (string)reader["Usuario"],
                Password = (string)reader["Password"],
                Estatus = (bool)reader["Estatus"],
                IdTipoUsuario = Convert.IsDBNull(reader["IdTipoUsuario"]) ? 0 : (int)reader["IdTipoUsuario"],
            };
        }

        #endregion
        #region Mikrotiks
        public async Task<bool> DesactivarMikrotik(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("DesactivarMikrotik", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> SaveMikrotik(MikrotikModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveMikrotik", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", obj.Nombre));
                        cmd.Parameters.Add(new SqlParameter("@IP", obj.IP));
                        cmd.Parameters.Add(new SqlParameter("@Port", obj.Port));
                        cmd.Parameters.Add(new SqlParameter("@Usuario", obj.Usuario));
                        cmd.Parameters.Add(new SqlParameter("@Password", obj.Password));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", obj.Estatus));
                        cmd.Parameters.Add(new SqlParameter("@Limite_Alcanzado", obj.Limite_Alcanzado));
                        cmd.Parameters.Add(new SqlParameter("@PlanAceptado", obj.PlanAceptado));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<MikrotikModel> GetMikrotikById(int Id)
        {
            MikrotikModel response = new MikrotikModel();
            List<MikrotikModel> list = new List<MikrotikModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMikrotikById", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToMikrotik(reader));
                            }
                            response = list.Count() > 0 ? list[0] : new MikrotikModel();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = new MikrotikModel();
            }
            return response;
        }
        public async Task<List<ListMikrotikModel>> GetMikrotikByIP(string IP)
        {
            List<ListMikrotikModel> list = new List<ListMikrotikModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMikrotikByIP", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IP", IP));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListMikrotiks(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<MikrotikModel> GetMikrotikbyIPFibra(string IP)
        {
            MikrotikModel response = new MikrotikModel();
            List<MikrotikModel> list = new List<MikrotikModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMikrotikbyIPFibra", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IP", IP));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToMikrotik(reader));
                            }

                            response = list.Count() > 0 ? list[0] : new MikrotikModel();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = new MikrotikModel();
            }
            return response;
        }
        public async Task<MikrotikModel> GetMikrotikbyIPAntena(string IP)
        {
            MikrotikModel response = new MikrotikModel();
            List<MikrotikModel> list = new List<MikrotikModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMikrotikbyIPAntena", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IP", IP));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToMikrotik(reader));
                            }

                            response = list.Count() > 0 ? list[0] : new MikrotikModel();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = new MikrotikModel();
            }
            return response;
        }
        public async Task<List<ListMikrotikModel>> GetMikrotiks()
        {
            List<ListMikrotikModel> list = new List<ListMikrotikModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMikrotiks", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListMikrotiks(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<ListMikrotikModel>> GetMikrotiksByIdPlan(int IdPlan, bool All)
        {
            List<ListMikrotikModel> list = new List<ListMikrotikModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMikrotiksByIdPlan", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", IdPlan));
                        cmd.Parameters.Add(new SqlParameter("@All", All));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListMikrotiks(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<MikrotikModel>> GetMikrotiksActivos(string PlanAceptado)
        {
            List<MikrotikModel> list = new List<MikrotikModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetMikrotiksActivos", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@PlanAceptado", PlanAceptado));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToMikrotik(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private MikrotikModel MapToMikrotik(SqlDataReader reader)
        {
            return new MikrotikModel()
            {
                Id = (int)reader["Id"],
                Nombre = (string)reader["Nombre"],
                IP = (string)reader["IP"],
                Port = (string)reader["Port"],
                Usuario = (string)reader["Usuario"],
                Password = (string)reader["Password"],
                Estatus = (bool)reader["Estatus"],
                Limite_Alcanzado = (bool)reader["Limite_Alcanzado"],
                PlanAceptado = (string)reader["PlanAceptado"],
            };
        }
        private ListMikrotikModel MapToListMikrotiks(SqlDataReader reader)
        {
            return new ListMikrotikModel()
            {
                Id = (int)reader["Id"],
                Nombre = (string)reader["Nombre"],
                IP = (string)reader["IP"],
                PlanAceptado = (string)reader["PlanAceptado"],
                Estatus = (string)reader["Estatus"],
                Limite_Alcanzado = (string)reader["Limite"],
            };
        }

        #endregion
        #region Ubicacion
        public async Task<List<UbicacionesCercanas>> GetUbicacionesCercanas(string Latitud, string Longitud)
        {
            List<UbicacionesCercanas> list = new List<UbicacionesCercanas>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUbicacionesCercanas", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Latitud", Latitud));
                        cmd.Parameters.Add(new SqlParameter("@Longitud", Longitud));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToUbicacionesCercanas(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private UbicacionesCercanas MapToUbicacionesCercanas(SqlDataReader reader)
        {
            return new UbicacionesCercanas()
            {
                Id = (int)reader["Id"],
                Servicio = (string)reader["Servicio"],
                Address = (string)reader["Address"],
                Estatus = (string)reader["Estatus"],
                Mikrotik = (string)reader["Mikrotik"],
                Latitud = (string)reader["Latitud"],
                Longitud = (string)reader["Longitud"],
            };
        }
        public async Task<bool> SaveUbicacion(UbicacionModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveUbicacion", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Direccion", obj.Direccion));
                        cmd.Parameters.Add(new SqlParameter("@Direccion_Oficial", obj.Direccion_Oficial));
                        cmd.Parameters.Add(new SqlParameter("@Latitud", obj.Latitud));
                        cmd.Parameters.Add(new SqlParameter("@Longitud", obj.Longitud));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", obj.IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", obj.IdUsuario));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<UbicacionModel> GetUbicacionByIds(int IdMikrotik, int IdUsuario)
        {
            UbicacionModel response = new UbicacionModel();
            List<UbicacionModel> list = new List<UbicacionModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUbicacionByIds", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", IdUsuario));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToUbicacion(reader));
                            }
                            response = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        private UbicacionModel MapToUbicacion(SqlDataReader reader)
        {
            return new UbicacionModel()
            {
                Id = (int)reader["Id"],
                Direccion = (string)reader["Direccion"],
                Direccion_Oficial = (string)reader["Direccion_Oficial"],
                Latitud = (string)reader["Latitud"],
                Longitud = (string)reader["Longitud"],
                IdMikrotik = (int)reader["IdMikrotik"],
                IdUsuario = (int)reader["IdUsuario"],
            };
        }

        #endregion
        #region UsuariosGeneral
        public async Task<List<ListUsuariosByPlanModel>> GetUsuariosMikrotiksByPlan(int IdPlan, int IdMikoritk)
        {
            List<ListUsuariosByPlanModel> list = new List<ListUsuariosByPlanModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuariosMikrotiksByPlan", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", IdPlan));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikoritk));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToListUsuariosMikrotikByPlanes(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListUsuariosByPlanModel MapToListUsuariosMikrotikByPlanes(SqlDataReader reader)
        {
            return new ListUsuariosByPlanModel()
            {
                Id = (int)reader["Id"],
                IdInterno = (string)reader["IdInterno"],
                Nombre = (string)reader["Nombre"],
            };
        }
        public async Task<List<ListUsuariosGeneralModel>> GetUsuariosMikrotiksByName(string Nombre, int IdMikrotik, bool IsAntena)
        {
            List<ListUsuariosGeneralModel> list = new List<ListUsuariosGeneralModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuariosMikrotiksByName", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));

                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToUsuariosGeneral(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<ListUsuariosGeneralModel>> GetUsuariosMikrotiksByIP(string IP, int IdMikrotik, bool IsAntena)
        {
            List<ListUsuariosGeneralModel> list = new List<ListUsuariosGeneralModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuariosMikrotiksByIP", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IP", IP));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));

                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToUsuariosGeneral(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<ListUsuariosGeneralModel>> GetUsuariosMikrotiksByName2(string Nombre, int IdMikrotik, string Titular)
        {
            List<ListUsuariosGeneralModel> list = new List<ListUsuariosGeneralModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuariosMikrotiksByName2", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@Titular", Titular));

                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToUsuariosGeneral(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<UsuariosGeneralModel> GetUsuariosMikrotiksById(int Id)
        {
            UsuariosGeneralModel response = new UsuariosGeneralModel();
            List<UsuariosGeneralModel> list = new List<UsuariosGeneralModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuariosMikrotiksById", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToUsuarioMikrotik(reader));
                            }
                            response = list.Count() > 0 ? list[0] : new UsuariosGeneralModel();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return response;
        }
        private UsuariosGeneralModel MapToUsuarioMikrotik(SqlDataReader reader)
        {
            return new UsuariosGeneralModel()
            {
                Id = (int)reader["Id"],
                Nombre = (string)reader["Nombre"],
                IdMikrotik = (int)reader["IdMikrotik"],
                Address = (string)reader["Address"],
                IdInterno = (string)reader["IdInterno"],        
                Estatus = (string)reader["Estatus"],
                IdCliente = Convert.IsDBNull(reader["IdCliente"]) ? 0 : (int)reader["IdCliente"],
                IdPlan = (int)reader["IdPlan"], 
                IdPlanOriginal = (int)reader["IdPlanOriginal"],
                IdMikrotikOriginal = (int)reader["IdMikrotikOriginal"],
            };
        }
        public async Task<List<ListUsuariosGeneralModel>> GetUsuariosMikrotiksByIdCliente(int IdCliente)
        {
            List<ListUsuariosGeneralModel> list = new List<ListUsuariosGeneralModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuariosMikrotiksByIdCliente", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdCliente", IdCliente));

                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToUsuariosGeneralServicio(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListUsuariosGeneralModel MapToUsuariosGeneral(SqlDataReader reader)
        {
            return new ListUsuariosGeneralModel()
            {
                Id = (int)reader["Id"],
                IdInterno = (string)reader["IdInterno"],
                Tipo = (string)reader["Tipo"],
                Usuario = (string)reader["Nombre"],
                Address = (string)reader["Address"],
                Estatus = (string)reader["Estatus"],
                IdPlan = (int)reader["IdPlan"],
                Plan = (string)reader["Plan"],
                IdPlanOriginal = (int)reader["IdPlanOriginal"],
                PlanOriginal = (string)reader["PlanOriginal"],
                UploadDownload = (string)reader["UploadDownload"],
                IdMikrotik = (int)reader["IdMikrotik"],
                Mikrotik = (string)reader["Mikrotik"],
                IdMikrotikOriginal = (int)reader["IdMikrotikOriginal"],
                MikrotikOriginal= (string)reader["MikrotikOriginal"],
                IdCliente = Convert.IsDBNull(reader["IdCliente"]) ? (int?)null : (int)reader["IdCliente"],
                Titular = Convert.IsDBNull(reader["Titular"]) ? string.Empty : (string)reader["Titular"],
            };
        }

        private ListUsuariosGeneralModel MapToUsuariosGeneralServicio(SqlDataReader reader)
        {
            return new ListUsuariosGeneralModel()
            {
                Id = (int)reader["Id"],
                IdInterno = (string)reader["IdInterno"],
                Tipo = (string)reader["Tipo"],
                Usuario = (string)reader["Nombre"],
                Address = (string)reader["Address"],
                Estatus = (string)reader["Estatus"],
                IdPlan = (int)reader["IdPlan"],
                IdPlanOriginal = (int)reader["IdPlanOriginal"],
                Plan = (string)reader["Plan"],
                UploadDownload = (string)reader["UploadDownload"],
                IdMikrotik = (int)reader["IdMikrotik"],
                Mikrotik = (string)reader["Mikrotik"],
                IdCliente = Convert.IsDBNull(reader["IdCliente"]) ? (int?)null : (int)reader["IdCliente"],
                Titular = Convert.IsDBNull(reader["Titular"]) ? string.Empty : (string)reader["Titular"],
            };
        }

        public async Task<bool> SaveUsuariosGeneral(UsuariosGeneralModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveUsuariosGeneral", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", obj.Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Address", obj.Address));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", obj.IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IdInterno", obj.IdInterno));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", obj.Estatus));
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", obj.IdPlan));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> SaveServicio(ServicioModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveServicio", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@IdInterno", obj.IdInterno));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", obj.Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Address", obj.Address));
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", obj.IdPlan));
                        cmd.Parameters.Add(new SqlParameter("@IdPlanOriginal", obj.IdPlanOriginal));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", obj.IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotikOriginal", obj.IdMikrotikOriginal));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", obj.Estatus));

                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<int> SaveUsuariosNuevo(UsuariosGeneralModel obj, int IdUsuario, int IdCliente)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveUsuariosNuevo", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", obj.Id));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", obj.Nombre));
                        cmd.Parameters.Add(new SqlParameter("@Address", obj.Address));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", obj.IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IdInterno", obj.IdInterno));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", obj.Estatus));
                        cmd.Parameters.Add(new SqlParameter("@IdPlan", obj.IdPlan));
                        cmd.Parameters.Add(new SqlParameter("@Responsable", IdUsuario));
                        cmd.Parameters.Add(new SqlParameter("@IdCliente", IdCliente));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;

                        return idGenerado;
                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<bool> UpdateEstatusGeneral(int Id, string Estatus, int Responsable)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusGeneral", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", Estatus));
                        cmd.Parameters.Add(new SqlParameter("@Responsable", Responsable));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdateOriginalesbyIdUsuarioM(int Id, int IdPlanOriginal, int IdMikrotikOriginal)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateOriginalesbyIdUsuarioM", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@IdPlanOriginal", IdPlanOriginal));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotikOriginal", IdMikrotikOriginal));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdateEstatusGeneralbyNombre(int IdMikrotik, string Nombre, bool IsAntena, string Estatus,string IP)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusGeneralbyNombre", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", Estatus));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion
        #region Wireless
        public async Task<bool> UpdateEstatusWireless(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusWireless", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> UpdateCompletado(int Id, bool IsAntena)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateCompletado", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        cmd.Parameters.Add(new SqlParameter("@IsAntena", IsAntena));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<List<ListWirelessModel>> GetWireless()
        {
            List<ListWirelessModel> list = new List<ListWirelessModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetWireless", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToWireless(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<ListWirelessModel>> GetWirelessbyIdMikrotik(int IdMikrotik, bool Faltantes)
        {
            List<ListWirelessModel> list = new List<ListWirelessModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetWirelessbyIdMikrotik", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@Completado", Faltantes));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToWireless(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListWirelessModel MapToWireless(SqlDataReader reader)
        {
            return new ListWirelessModel()
            {
                Id = (int)reader["Id"],
                Address = (string)reader["Address"],
                Comment = (string)reader["Comment"],
                Mikrotik = (string)reader["Mikrotik"],
                Estatus = (string)reader["Estatus"],
                Completado = (string)reader["Completado"],
            };
        }
        public async Task<bool> SaveWireless(InsertListWirelessModel obj)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveWireless", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Address", obj.Address));
                        cmd.Parameters.Add(new SqlParameter("@Comment", obj.Comment));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", obj.IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@Estatus", obj.Estatus));
                        cmd.Parameters.Add(new SqlParameter("@IdInterno", obj.IdInterno));
                        cmd.Parameters.Add(new SqlParameter("@Completado", obj.Completado));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> DesactivarWireless(int IdMikrotik)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("DesactivarWireless", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion
        #region Clientes
        public async Task<bool> SaveClienteInGeneral(int IdUsuario, string Nombre)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveClienteInGeneral", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdUsuario", IdUsuario));
                        cmd.Parameters.Add(new SqlParameter("@Nombre", Nombre));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<List<ListClientesModel>> GetClientesSinServicios()
        {
            List<ListClientesModel> list = new List<ListClientesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetClientesSinServicios", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToClientes(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListClientesModel MapToClientes(SqlDataReader reader)
        {
            return new ListClientesModel()
            {
                Id = (int)reader["Id"],
                Negocio = (string)reader["Negocio"],
                Titular = (string)reader["Titular"],
                Estatus = (string)reader["Estatus"],
                TotalServicios = Convert.IsDBNull(reader["TotalServicios"]) ? 0 : (int)reader["TotalServicios"],
            };
        }
        public async Task<List<ListClientesModel>> GetClientesbyNegocio(string Negocio, int IdMikrotik)
        {
            List<ListClientesModel> list = new List<ListClientesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetClientesbyNegocio", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Negocio", Negocio));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));

                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToClientes(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<List<ListClientesModel>> GetClientesbyName(int IdMikrotik, string Negocio, string Titular, string Servicio)
        {
            List<ListClientesModel> list = new List<ListClientesModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetClientesbyName", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@Negocio", Negocio));
                        cmd.Parameters.Add(new SqlParameter("@Titular", Titular));
                        cmd.Parameters.Add(new SqlParameter("@Servicio", Servicio));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToClientes(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        public async Task<ClienteModel> GetClienteById(int Id)
        {
            ClienteModel response = new ClienteModel();
            List<ClienteModel> list = new List<ClienteModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetClienteById", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToCliente(reader));
                            }
                            response = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<ClienteyServicioModel> GetClienteExistente(int IdMikrotik, string Negocio, string Titular, string Servicio)
        {
            ClienteyServicioModel response = new ClienteyServicioModel();
            List<ClienteyServicioModel> list = new List<ClienteyServicioModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetClienteExistente", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@Negocio", Negocio));
                        cmd.Parameters.Add(new SqlParameter("@Titular", Titular));
                        cmd.Parameters.Add(new SqlParameter("@Servicio", Servicio));
                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToClienteyServicio(reader));
                            }
                            response = list.Count() > 0 ? list[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        private ClienteModel MapToCliente(SqlDataReader reader)
        {
            return new ClienteModel()
            {
                Id = (int)reader["Id"],
                Negocio = (string)reader["Negocio"],
                Titular = (string)reader["Titular"],
                Telefono1 = Convert.IsDBNull(reader["Telefono1"]) ? string.Empty : (string)reader["Telefono1"],
                Telefono2 = Convert.IsDBNull(reader["Telefono2"]) ? string.Empty : (string)reader["Telefono2"],
                Correo = Convert.IsDBNull(reader["Correo"]) ? string.Empty : (string)reader["Correo"],
                TitularAnterior = (string)reader["TitularAnterior"],
                Estatus = (bool)reader["Estatus"],
            };
        }
        private ClienteyServicioModel MapToClienteyServicio(SqlDataReader reader)
        {
            return new ClienteyServicioModel()
            {
                Id = (int)reader["Id"],
                Negocio = (string)reader["Negocio"],
                Titular = (string)reader["Titular"],
                IdServicio = (int)reader["Id"],
                Servicio = (string)reader["Servicio"],
            };
        }
        public async Task<int> SaveCliente(ClienteModel Cliente)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("SaveCliente", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Cliente.Id));
                        cmd.Parameters.Add(new SqlParameter("@Negocio", Cliente.Negocio));
                        cmd.Parameters.Add(new SqlParameter("@Titular", Cliente.Titular));
                        cmd.Parameters.Add(new SqlParameter("@Correo", Cliente.Correo));
                        cmd.Parameters.Add(new SqlParameter("@Telefono1", Cliente.Telefono1));
                        cmd.Parameters.Add(new SqlParameter("@Telefono2", Cliente.Telefono2));
                        cmd.Parameters.Add(new SqlParameter("@TitularAnterior", Cliente.TitularAnterior));
                        SqlParameter outputParam = new SqlParameter("@VResp", System.Data.SqlDbType.Int)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outputParam);
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        int idGenerado = (outputParam.Value != DBNull.Value) ? Convert.ToInt32(outputParam.Value) : 0;

                        return idGenerado;

                    }
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public async Task<bool> UpdateEstatusCliente(int Id)
        {
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateEstatusCliente", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));
                        await sql.OpenAsync().ConfigureAwait(false);
                        await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<List<ListClientesDescargaModel>> GetUsuariosAll(string Titular, int IdMikrotik, string Usuario)
        {
            List<ListClientesDescargaModel> list = new List<ListClientesDescargaModel>();
            try
            {
                using (SqlConnection sql = new SqlConnection(MikrotikConnection))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUsuariosAll", sql))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@Titular", Titular));
                        cmd.Parameters.Add(new SqlParameter("@IdMikrotik", IdMikrotik));
                        cmd.Parameters.Add(new SqlParameter("@Usuario", Usuario));

                        await sql.OpenAsync().ConfigureAwait(false);
                        using (var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                list.Add(MapToClientesDescarga(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return list;
        }
        private ListClientesDescargaModel MapToClientesDescarga(SqlDataReader reader)
        {
            return new ListClientesDescargaModel()
            {
                IdCliente = (int)reader["IdCliente"],
                Titular = (string)reader["Titular"],
                IdUsuarioM = (int)reader["IdUsuarioM"],
                Usuario = (string)reader["Usuario"],
                IP = (string)reader["IP"],
                Mikrotik = (string)reader["Mikrotik"],
                PlanOriginal = (string)reader["PlanOriginal"],
            };
        }
        #endregion
    }
}
