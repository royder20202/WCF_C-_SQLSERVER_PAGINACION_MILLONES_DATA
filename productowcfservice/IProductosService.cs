using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace productowcfservice
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "IService1" en el código y en el archivo de configuración a la vez.
    [ServiceContract]

    public interface IProductosService
    {

        [OperationContract]
        string GetData(int value);

        [OperationContract]
        CompositeType GetDataUsingDataContract(CompositeType composite);

        // TODO: agregue aquí sus operaciones de servicio

        [OperationContract]
        DataSet SP_ListarProducto();

        [OperationContract]
        DataSet SP_BuscarProducto(cproducto producto);

        [OperationContract]
        void SP_INSERTARPRODUCTO(cproducto vproducto);

        [OperationContract]
        void SP_ACTUALIZARPRODUCTO(cproducto vproducto);

        [OperationContract]
        void SP_ELIMINARPRODUCTO(cproducto vproducto);

        [OperationContract]
        DataSet SP_BuscarProductopaginado(int pagina, int cantidad, string descrpcion);
    }


    // Utilice un contrato de datos, como se ilustra en el ejemplo siguiente, para agregar tipos compuestos a las operaciones de servicio.
    [DataContract]
    public class CompositeType
    {
        bool boolValue = true;
        string stringValue = "Hello ";

        [DataMember]
        public bool BoolValue
        {
            get { return boolValue; }
            set { boolValue = value; }
        }

        [DataMember]
        public string StringValue
        {
            get { return stringValue; }
            set { stringValue = value; }
        }
    }
}
