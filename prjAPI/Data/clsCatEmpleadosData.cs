using prjAPI.Models.catEmpleados;
using System.Data;
using System.Data.SqlClient;

namespace prjAPI.Data
{

    public class clsCatEmpleadosData
    {
        private readonly string conexion;

        public clsCatEmpleadosData(IConfiguration configuration)
        {
            conexion = configuration.GetConnectionString("CadenaSQL")!;
        }


        public async Task<List<clsCatEmpleados>> ListaEmpleados()
        {
            List<clsCatEmpleados> lista = new List<clsCatEmpleados>();

            using (var con = new SqlConnection(conexion))
            {
                using (var cmd = new SqlCommand("sp_listarEmpleados", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    await con.OpenAsync(); 

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new clsCatEmpleados
                            {
                                intIdEmpleado = reader.GetInt32(reader.GetOrdinal("idEmpleado")),
                                strNombreCompleto = reader["NombreCompleto"].ToString() ?? string.Empty,
                                strCorreo = reader["Correo"].ToString() ?? string.Empty,
                                dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                                strFechaContratacion = reader["FechaContrato"].ToString() ?? string.Empty,
                                strEstatus = reader["Estatus"].ToString() ?? string.Empty
                            });
                        }
                    }
                } 
            } 

            return lista;
        }

        public async Task<clsCatEmpleados> ObtenerEmpleado(int pintIdEmpleado) 
        {
            clsCatEmpleados objEmpleado = null;

            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();

                using (var cmd = new SqlCommand("dbo.sp_obtenEmpleado", con))
                {
                    cmd.Parameters.AddWithValue("@idEmpleado", pintIdEmpleado);

                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync()) 
                        {
                            objEmpleado = new clsCatEmpleados
                            {
                                intIdEmpleado = Convert.ToInt32(reader["idEmpleado"]),
                                strNombreCompleto = reader["NombreCompleto"].ToString(),
                                strCorreo = reader["Correo"].ToString(),
                                dblSueldo = Convert.ToDouble(reader["Sueldo"]),
                                strFechaContratacion = reader["FechaContrato"].ToString(),
                                strEstatus = reader["Estatus"].ToString()
                            };
                        }
                    }
                }
            }
            return objEmpleado;
        }

        public async Task<bool> CrearEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            bool bolRespuesta = true;

            using (var con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_crearEmpleado", con);

                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpleado.dblSueldo);
                cmd.Parameters.AddWithValue("@FechaContrato", pobjCatEmpleado.strFechaContratacion);
                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus);

                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0 ? true : false;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }

            return bolRespuesta;

        }

        public async Task<bool> EditarEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            using (var con = new SqlConnection(conexion))
            {
                using (var cmd = new SqlCommand("sp_editaEmpleado", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idEmpleado", pobjCatEmpleado.intIdEmpleado);
                    cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto);
                    cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo);
                    cmd.Parameters.Add("@Sueldo", SqlDbType.Money).Value = pobjCatEmpleado.dblSueldo;
                    cmd.Parameters.Add("@FechaContrato", SqlDbType.VarChar, 10).Value = pobjCatEmpleado.strFechaContratacion;
                    cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus);

                    try
                    {
                        await con.OpenAsync();
                        await cmd.ExecuteNonQueryAsync();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error al editar empleado: {ex.Message}");
                        return false;
                    }
                }
            }
        }

        public async Task<bool> EliminarEmpleado(int pintIdEmpleado)
        {
            using (var con = new SqlConnection(conexion))
            {
                using (var cmd = new SqlCommand("sp_eliminaEmpleado", con))
                {
                    cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);
                    cmd.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        await con.OpenAsync();

                        await cmd.ExecuteNonQueryAsync();
                        return true;
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                }
            }
        }
    }
        
}