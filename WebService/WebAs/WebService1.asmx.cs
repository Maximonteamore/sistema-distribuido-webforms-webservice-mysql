using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using MySql.Data;
using MySql.Data.MySqlClient;
using ZstdSharp.Unsafe;
using Mysqlx.Cursor;
using System.Drawing;
using System.Security.Cryptography;
using System.IO;
using System.Web.Services.Description;
using System.Reflection;
using System.Web.UI.WebControls;
using System.ComponentModel;
using Google.Protobuf.WellKnownTypes;
using System.Runtime.InteropServices;
using System.Linq.Expressions;
using System.Runtime.ConstrainedExecution;
namespace WebAs
{ 
    /// <summary>
    /// Summary description for WebService1  
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WebService1 : System.Web.Services.WebService
    {   
        //Cadena de conexcion a la base de datos
        string connectionString = "Server=poner ip donde se aloja la base de datos;Database=nombre de la base de datos;Uid=nombre de usuario;Pwd=password;";
        
        // Ruta donde se guardaran los archivos de log.
        string logFolderPath = @"C:\log";
         
        public WebService1()
        {
            //Verifico si la carpeta de logs existe, si no la creo.
            if (!Directory.Exists(logFolderPath))
            {
                Directory.CreateDirectory(logFolderPath);
            }
        }

          //Metodo para registrar errores,recibe el metodo y la expecion.
        private void LogError(string methodName, Exception ex)
        {
            //creao la ruta al archivo de registro. 
            string logFilePath = Path.Combine(logFolderPath, "errores.log");

            //Abro el archivo de registro en modo de escritura, en ture añadiendo al final si ya existe.
            using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    //Escribo el archivo.
                    writer.WriteLine($"Fecha y hora: {DateTime.Now}");
                    writer.WriteLine($"Método: {methodName}");
                    writer.WriteLine($"Mensaje de error: {ex.Message}");
                    writer.WriteLine($"Stack Trace: {ex.StackTrace}");
                    writer.WriteLine(new string('-', 20));
                }
            
             
        }

        //Metodo para registrar datos de operacion exitosa,recibe el metodo y un mensaje generado por el metodo que se utiliso.
        private void LogOperacionExitosa(string methodName, string mensaje)
        {
            //creao la ruta al archivo de registro. 
            string logFilePath = Path.Combine(logFolderPath, "operaciones_exitosas.log");

            //Abro el archivo de registro en modo de escritura, en ture añadiendo al final si ya existe.
            using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    //Escribo el archivo.
                    writer.WriteLine($"Fecha y hora: {DateTime.Now}");
                    writer.WriteLine($"Método: {methodName}");
                    writer.WriteLine($"Mensaje: {mensaje}");
                    writer.WriteLine(new string('-', 20));
                }
            
        }



        [WebMethod]
        //Metodo que consulta y trae toda los datos de una tabla.
        public DataSet GetDatos()
        {
           try
           {
                //creo la conexion a la BD.
                using (MySqlConnection con = new MySqlConnection(connectionString))
             {
                //adaptador de datos para ejecutar la consulta.
                using (MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM productos", con))
                {      
                        DataSet ds = new DataSet();
                        da.Fill(ds);//lleno el dataset con el resultado de la consulta.

                        //Verificar si el DataSet tiene alguna tabla y si esa tabla tiene filas.
                        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            // Registro de operacion exitosa
                            string mensaje = "Consulta exitosa de datos";
                            LogOperacionExitosa(nameof(GetDatos), mensaje);
                        }
                        else
                        {
                            // Registro de que no se encontraron datos
                            string mensajeError = "No se encontraron datos en la consulta";
                            LogError(nameof(GetDatos), new Exception(mensajeError));
                        }

                        return ds;
                }
                 
             }
             
           }
                  catch (Exception ex)
              {   
                 //Mando a llamar el metodo LogError para escribir los errores.
                 LogError("GetDatos", ex);
                 throw new Exception("Error al obtener datos: " + ex.Message);
              }
        }

        [WebMethod]
        //Metodo que consulta y trae los datos especifico de una tabla recibiendo un parametro.
        public DataSet GetDatosparametros(int codigo)
        {
            
            try
          {
                //creo la conexion a la BD.
                using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                string query = "SELECT * FROM productos WHERE Codigo = @codigo";

                    //adaptador de datos para ejecutar la consulta.
                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                {
                    //Asigno valor al parametro @codigo en el SelectCommand.
                    da.SelectCommand.Parameters.AddWithValue("@codigo", codigo);  
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                        
                        //Verifico si el DataSet tiene alguna tabla y si esa tabla tiene filas.
                        if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                        {
                            // Registro de operacion exitosa
                            string mensaje = $"Consulta exitosa de datos con parámetro Codigo = {codigo}";
                            LogOperacionExitosa(nameof(GetDatosparametros), mensaje);
                        }
                        else
                        {
                            //Registro de que no se encontraron datos para el parametro ingresado.
                            string mensajeError = $"No se encontraron datos para el parámetro Codigo = {codigo}";
                            LogError(nameof(GetDatosparametros), new Exception(mensajeError));
                        }

                        return ds;
                }

            }

          }
            
                    catch (Exception ex)
                {
                    //Mando a llamar el metodo LogError para escribir los errores.
                    LogError("GetDatosparametros", ex);
                    throw new Exception("Error al obtener datos con parámetros: " + ex.Message);
                }
            
             
        }

        [WebMethod]
        //Metodo para hacer un insert en la tabla recibiendo los parametros.
        public bool insertarproducto(int codigo, string descripcion, float stockactual, float stockminimo
            , string unidadmedida, decimal preciounitario, DateTime fechaultimareposicion, DateTime fechareferenciapreciounitario)
        {

            try
            {
                //formateo la fecha en una cadena de texto con el formato "año - mes - dia".
                string fechau = fechaultimareposicion.ToString("yyyy-MM-dd");
                string fecharefe = fechareferenciapreciounitario.ToString("yyyy-MM-dd");

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    //VERIFICO QUE NO EXISTA UN REGISTRO EN LA TABLA CON EL MISMO CODIGO QUE EL INGRESA POR PARAMETROS
                    string verificaQuery = "SELECT COUNT(*) FROM productos WHERE Codigo = @Codigo";
                    //creo una instancia de la clase mysqlcommand.
                    using (MySqlCommand verificaCmd = new MySqlCommand(verificaQuery, con))
                    {
                        //asigno un valor al parametro
                        verificaCmd.Parameters.AddWithValue("@Codigo", codigo);

                        //ejecuto la consulta exctscalar devuelvo el primer valor de la primera columna,primera fila lo guardo en count.
                        int count = Convert.ToInt32(verificaCmd.ExecuteScalar());
                           
                        // si count es mayor a 0 ya existe un registro con ese codigo en la tabla!.
                            if (count > 0)
                            {
                                //Registro de operacion fallida por ejemplo, producto no encontrado para insertar.
                                string mensajeError = $"Error se encontró un producto con código {codigo} no se puede insertar el producto con el mismo codigo";
                                LogError(nameof(insertarproducto), new Exception(mensajeError));
                                return false;
                            }
                    }
                    //si no existe lo inserto en la tabla.
                    string query = "INSERT INTO productos (Codigo,Descripcion,StockActual,StockMinimo,UnidadMedida,PrecioUnitario,FechaUltumaReposicion,FechaReferenciaPrecioUnitario) VALUES  (@codigo,@descripcion,@stockactual,@stockminimo,@unidadmedida,@preciounitario,@fechaultimareposicion,@fechareferenciapreciounitario)";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {     //asigno valores a los parametros
                        cmd.Parameters.AddWithValue("@Codigo", codigo);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@StockActual", stockactual);
                        cmd.Parameters.AddWithValue("@StockMinimo", stockminimo);
                        cmd.Parameters.AddWithValue("@UnidadMedida", unidadmedida);
                        cmd.Parameters.AddWithValue("@PrecioUnitario", preciounitario);
                        cmd.Parameters.AddWithValue("@FechaUltimaReposicion", fechau);
                        cmd.Parameters.AddWithValue("@FechaReferenciaPrecioUnitario", fecharefe);

                        //ejecuto la consulta utilizando el comando cmd devuelvo en la variable fila la cantidad de filas afectadas.
                        int fila = cmd.ExecuteNonQuery();
                       
                        // Registro de operación exitosa
                        string mensaje = $"Se insertó el producto con código {codigo} y descripción '{descripcion}'";
                        LogOperacionExitosa(nameof(insertarproducto), mensaje);

                        return fila > 0;//devuelvo la cantidad de filas afectadas.

                    }

                }

            }
                      catch (Exception ex)
                      {
                          //Mando a llamar el metodo LogError para escribir los errores.
                          LogError("insertarproducto", ex);
                          throw new Exception("Error al insertar producto: " + ex.Message);
                      }
        }

            [WebMethod]
            //Metodo para actualizar un registro recibiendo parametros.
            public bool actualizarproducto(int codigo, string descripcion, float stockactual, float stockminimo
               , string unidadmedida, decimal preciounitario, DateTime fechaultimareposicion, DateTime fechareferenciapreciounitario)
            {
               
            try
                {   //formateo la fecha en una cadena de texto con el formato "año - mes - dia"
                    string fechau = fechaultimareposicion.ToString("yyyy-MM-dd");
                    string fecharefe = fechareferenciapreciounitario.ToString("yyyy-MM-dd");

                    using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE productos SET Descripcion = @descripcion,StockActual = @stockactual,StockMinimo = @stockminimo,UnidadMedida = @unidadmedida,PrecioUnitario = @preciounitario,FechaUltumaReposicion = @fechaultimareposicion,FechaReferenciaPrecioUnitario = @fechareferenciapreciounitario WHERE Codigo = @codigo";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@StockActual", stockactual);
                        cmd.Parameters.AddWithValue("@StockMinimo", stockminimo);
                        cmd.Parameters.AddWithValue("@UnidadMedida", unidadmedida);
                        cmd.Parameters.AddWithValue("@PrecioUnitario", preciounitario);
                        cmd.Parameters.AddWithValue("@FechaUltimaReposicion", fechau);
                        cmd.Parameters.AddWithValue("@FechaReferenciaPrecioUnitario", fecharefe);
                     
                        int fila = cmd.ExecuteNonQuery();

                        if (fila > 0)
                        {
                            //Registro de operacion exitosa.
                            string mensaje = $"Se actualizó el producto con código {codigo} y descripción '{descripcion}'";
                            LogOperacionExitosa(nameof(actualizarproducto), mensaje);
                        }
                        else
                        {
                            //Registro de operacion fallida por ejemplo, producto no encontrado para actualizar.
                            string mensajeError = $"Error no se encontró ningún producto con código {codigo} para actualizar";
                            LogError(nameof(actualizarproducto), new Exception(mensajeError));
                        }

                        
                            return fila > 0;//devuelvo la cantidad de filas afectadas.
                        }

                    }

               }
                       catch (Exception ex)
                      {
                            //Mando a llamar el metodo LogError para escribir los errores.
                            LogError("actualizarproducto", ex);
                            throw new Exception("Error al actualizar producto: " + ex.Message);
                      }
            }

        [WebMethod]
        //Metodo para eliminar un registro recibiendo el codigo como parametro.
        public bool deleteproducto(int codigo)
        {
          try
          {

                using (MySqlConnection con = new MySqlConnection(connectionString))
             {
                con.Open();
                string query = "DELETE  FROM productos WHERE Codigo= @codigo";

                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                        cmd.Parameters.AddWithValue("Codigo",codigo) ;
                        int fila = cmd.ExecuteNonQuery();

                        if (fila > 0)
                        {    // Registro de operacion exitosa
                            string mensaje = $"Se eliminó el producto con código {codigo}";
                            LogOperacionExitosa(nameof(deleteproducto), mensaje);

                        }
                        else
                        {
                            //Registro de operacion fallida por ejemplo, producto no encontrado para eliminar.
                            string mensajeError = $"Error no se encontró ningún producto con código {codigo} para Eliminar";
                            LogError(nameof(deleteproducto), new Exception(mensajeError));
                        }
                         
                       
                        return fila > 0;//devuelvo la cantidad de filas afectadas.
                }
             }
          }
             
                         catch (Exception ex)
                       {
                           LogError("deleteproducto", ex);
                           throw new Exception("Error al eliminar producto: " + ex.Message);
                       }
            
        }
    }

}
