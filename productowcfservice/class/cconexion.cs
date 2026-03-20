using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace productowcfservice
{
   

    public class cconexion
    {
        private readonly String cadena = "SERVER=(localdb)\\MSSQLLocalDB;DATABASE=dbpractica;INTEGRATED SECURITY=TRUE;";
        /// <summary>
        /// Metodo: GetConnection
        /// 
        /// Proposito: 
        ///     Establece la conexión se utiliza con el Using para liberar rendimiento
        ///         
        /// </summary>
        /// <returns></returns>
        public SqlConnection GetConnection() {
            return new SqlConnection(cadena);
        }


    }
}