using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;



namespace productowcfservice
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "Service1" en el código, en svc y en el archivo de configuración.
    // NOTE: para iniciar el Cliente de prueba WCF para probar este servicio, seleccione Service1.svc o Service1.svc.cs en el Explorador de soluciones e inicie la depuración.





    public class ProductoService : IProductosService
    {

        public DataSet SP_ListarProducto()
        {

          DataSet    ds = new DataSet  ();
            try
            {
                using (SqlConnection conexion = new cconexion().GetConnection())
                {
                    
                    using (SqlCommand cm = new SqlCommand("SP_LISTARPRODUCTO", conexion))
                    {
                        cm.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter Da = new SqlDataAdapter(cm))
                        {
                            conexion.Open();
                            Da.Fill(ds);
                            ds.Tables[0].TableName = "Productos"; //cambio el nombre de la tabla 0 
                            return ds;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new FaultException("Error en SP_ListarProducto: " + ex.ToString());
            }

        }


        public DataSet SP_BuscarProducto(cproducto producto)
        {
            DataSet ds = new DataSet();

            if (producto.descripcion.ToString().Length > 50)
                throw new Exception("La descripción no puede exceder 50 caracteres");

            using (SqlConnection conexion = new cconexion().GetConnection())
            {
                conexion.Open();
                using (SqlDataAdapter Da = new SqlDataAdapter("SP_BUSCARPRODUCTO_NOMBRE", conexion))
                {
                    Da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    Da.SelectCommand.Parameters.Add("@DESCRIPCION", SqlDbType.VarChar, 50).Value = producto.descripcion;
                    Da.Fill(ds, "tbproducto");
                    return ds;

                }
            }

        }

        public DataSet SP_BuscarProductopaginado(int pagina, int cantidad, string descrpcion)
        {
            DataSet ds = new DataSet();

           

            using (SqlConnection conexion = new cconexion().GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SP_LISTARPRODUCTO_PAGINADO", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
                    cmd.Parameters.Add("@Cantidad", SqlDbType.Int).Value = cantidad;
                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 50).Value = descrpcion;
                    using (SqlDataAdapter Da = new SqlDataAdapter(cmd))
                    {
                        conexion.Open(); 
                       
                        Da.Fill(ds);
                        ds.Tables[0].TableName = "Productos"; 
                        return ds;

                    }
                }

            }
               
        }


        public void SP_INSERTARPRODUCTO(cproducto vproducto)
        {
            if (vproducto == null)
                throw new ArgumentNullException(nameof(vproducto), "El producto no puede ser nulo.");

            if (string.IsNullOrEmpty(vproducto.descripcion))
                throw new Exception("La descripción es obligatoria");

            if (vproducto.descripcion.Length > 50)
                throw new Exception("La descripción no puede exceder 50 caracteres");



            try
            {
                using (SqlConnection conexion = new cconexion().GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("SP_INSERTARPRODUCTO", conexion))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@DES", SqlDbType.VarChar, 50).Value = vproducto.descripcion;
                        command.Parameters.Add("@STK", SqlDbType.Int).Value = vproducto.stock;
                        command.Parameters.Add("@PRE", SqlDbType.Decimal).Value = vproducto.precio;
                        command.Parameters.Add("@FV", SqlDbType.Date).Value = vproducto.fechaven;

                        conexion.Open();
                        command.ExecuteNonQuery();
                    }

                }
            }
            catch (Exception ex)
            {

                throw new Exception("Ocurrió un error al insertar el producto.", ex);
            }
        }

        public void SP_ACTUALIZARPRODUCTO(cproducto vproducto)
        {
            if (vproducto == null)
                throw new ArgumentNullException(nameof(vproducto), "El producto no puede ser nulo");

            if (String.IsNullOrEmpty(vproducto.descripcion))
                throw new Exception("La descripción es obligatoria");

            if (vproducto.descripcion.Length > 50)
                throw new Exception("La descripción no puede exceder 50 caracteres");

            if (vproducto.stock <= 0 || vproducto.stock > 1000)
                throw new Exception("El stock esta fuera de rango");

            if (vproducto.precio <= 0 || vproducto.precio > 10000)
                throw new Exception("El precio esta fuera de rango");

            try
            {
                using (SqlConnection conexion = new cconexion().GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("SP_ACTUALIZARPRODUCTO", conexion))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ID", SqlDbType.Int).Value = vproducto.id;
                        command.Parameters.Add("@DES", SqlDbType.VarChar, 50).Value = vproducto.descripcion;
                        command.Parameters.Add("@STK", SqlDbType.Int).Value = vproducto.stock;
                        command.Parameters.Add("@PRE", SqlDbType.Decimal).Value = vproducto.precio;
                        command.Parameters.Add("@FV", SqlDbType.Date).Value = vproducto.fechaven;

                        conexion.Open();
                        command.ExecuteNonQuery();

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ocurrió un error al momento de actualizar el producto", ex);
            }
        }

        public void SP_ELIMINARPRODUCTO(cproducto vproducto)
        {
            if (vproducto.id == 0)
                throw new Exception("El id no debe de venir vacio");

            try
            {
                using (SqlConnection conexion = new cconexion().GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("SP_ELIMINARPRODUCTO", conexion))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add("@ID", SqlDbType.Int).Value = vproducto.id;

                        conexion.Open();
                        command.ExecuteNonQuery();

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ha sucedido un error al eliminar un producto", ex);
            }
        }







        public string GetData(int value)
        {
            return string.Format("You entered: {0}", value);
        }

        public CompositeType GetDataUsingDataContract(CompositeType composite)
        {
            if (composite == null)
            {
                throw new ArgumentNullException("composite");
            }
            if (composite.BoolValue)
            {
                composite.StringValue += "Suffix";
            }
            return composite;
        }
    }
}
