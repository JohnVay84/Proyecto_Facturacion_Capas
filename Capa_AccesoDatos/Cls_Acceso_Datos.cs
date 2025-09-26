using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_AccesoDatos
{
    public class Cls_parametros
    {   //Definimos parametros atributos
        public string Nombre { get; set; }
        public object Valor { get; set; }
        public SqlDbType TipoDato { get; set; }
        public Int32 Tamaño { get; set; }   
        public ParameterDirection Direccionparametro { get; set; }

        // Constructor para parámetros de entrada
        public Cls_parametros(string Objnombre, object ObjValor)
        {
            Nombre = Objnombre;
            Valor = ObjValor;
            Direccionparametro = ParameterDirection.Input; // Parámetro de entrada por defecto
        }

        // Constructor para parametros de salida    
        public Cls_parametros(string Objnombre, SqlDbType ObjTipoDato, Int32 ObjTamaño)
        {
            Nombre = Objnombre;
            TipoDato = ObjTipoDato;
            Tamaño = ObjTamaño;
            Direccionparametro = ParameterDirection.Output; // Parámetro de salida
        }


    }
    public class Cls_Acceso_Datos
    {
        SqlConnection conexion; // Se define la variable para la conexion de tipo SqlConnection
        SqlCommand cmd; // Se define la variable para realizar comandos en la BD
        SqlDataReader LectorDatos = null; // Utilizados para leer datos ,suele ir acompañado de un objeto Command que contine la consulta a la BD
        SqlDataAdapter da; // Se utiliza como un puente entre Dataset y SQL Server para recuperar y guardar datos
        DataTable dt; // Representa una tabla de datos relacionales en memoria

        // método para Abrir la base de datos
        public string AbrirBd()
        {
            string resultado = "";
            try
            {
                // Permite captura de un error en caso de que se presente
                // Creamos un objeto de tipo conexion a la base de datos y se pasa como parametro la cadena de conexion
                conexion = new SqlConnection("Data Source=JOHNDASH24\\SQLEXPRESS;Initial Catalog=[DB_FACTURAS];Integrated Security=true");
                conexion.Open(); // Invocamos metodo para abrir la base de datos
            }
            catch (Exception ex) // Si hay error retornamos el siguiente mensaje
            {
                resultado = "ERROR: No se establecio la conexion con la Base de Datos" + ex;
            }
            return resultado;
        }

        // método para Cerrar la base de datos
        public string CerrarrBd() 
        {
            string resultado = "";
            try // permite captura de un error en caso de que se presente
            {
                conexion.Close(); // invocamos método para Cerrar la base de datos
            }
            catch (Exception ex) // si hay error presenta el siguiente mensaje
            {
                resultado = "ERROR: fallo al Cerrar la conexion " + ex;
            }
            return resultado;
        }

        // Procedimiento para ejecutar sentencias de tipo Insert, Update, Delete

        public string Ejecutar_procedimiento(string procedimiento, List<Cls_parametros> lst)
        {
            string salida = "";
            int retornado;
            try
            {
                AbrirBd();
                // creamos el objeto comando con el nombre del procedimiento a ejecutar y la conexion
                SqlCommand comando = new SqlCommand(procedimiento, conexion);
                comando.CommandType = CommandType.StoredProcedure;

                // Asignamos al Comando los valores de los parametros recibidos en la variable lst
                if (lst != null)
                {
                    for (int i = 0; i < lst.Count; i++) // recorremos la lista de parametros recibidos en lst
                    {
                        // analiza si el parametro es de entrada, osea que se lo enviamos a la base de datos
                        if (lst[i].Direccionparametro == ParameterDirection.Input)
                        {
                            // asignamos los valores con el nombre del parametro y el valor
                            comando.Parameters.AddWithValue(lst[i].Nombre, lst[i].Valor);
                        }

                        // identifica si el parametro es el que recibe el valor de filas afectadas en la base de datos
                        if (lst[i].Direccionparametro == ParameterDirection.Output)
                        {
                            comando.Parameters.Add(lst[i].Nombre, lst[i].TipoDato, lst[i].Tamaño).Direction = ParameterDirection.Output;
                        }
                    }
                }

                retornado = comando.ExecuteNonQuery(); // ejecutamos el procedimiento con sus parametros
                CerrarrBd();

                if (retornado > 0)
                {
                    salida = "Los datos fueron Actualizados";
                }
                else
                {
                    salida = "Los datos no fueron Actualizados";
                }
            }
            catch (Exception ex)
            {
                salida = "ERROR: fallo la Operación: " + ex;
            }
            return salida;
        }

        // RECIBE UNA SENTENCIA SQL O UN PROCEDIMIENTO PARA UPDATE, INSERT Y DELETE, RETORNA MENSAJE INDICANDO SI ACTUALIZO O NO
        public string EjecutarComando(string sentencia)
        {
            string salida = "";
            try
            {
                int retornado;
                AbrirBd();
                cmd = new SqlCommand(sentencia, conexion); // Indicamos la sentencia a ejecutar y la conexion a la base de datos
                retornado = cmd.ExecuteNonQuery(); // En retornado recibe el Nro de filas afectadas
                CerrarrBd();

                if (retornado > 0)
                {
                    salida = "Los datos fueron Actualizados";
                }
                else
                {
                    salida = "Los datos no fueron Actualizados";
                }
            }
            catch (Exception ex)
            {
                salida = "ERROR: fallo Operación: " + ex;
            }
            return salida;
        }

        //METODO QUE PERMITE REALIZAR UNA CONSULTA EN UNA O VARIAS TABLAS
        // Y RETORNA UN CONJUNTO DE REGISTROS EN UN DATATABLE(IDEAL PARA LLENAR EL DATAGRID Y LOS COMBOS
        public DataTable EjecutarConsulta(string cmd)
        {
            try
            {
                AbrirBd();
                da = new SqlDataAdapter(cmd, conexion);
                dt = new DataTable();
                da.Fill(dt);
                CerrarrBd();
                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}
