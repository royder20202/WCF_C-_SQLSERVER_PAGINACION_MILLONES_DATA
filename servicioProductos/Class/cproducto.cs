using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace servicioProductos.Class
{
	[DataContract]
    public class cproducto
    {


		private int _id;

		public int id
		{
			get { return _id; }
			set { _id = value; }
		}

        public int  ids{ get; set; }


		private int _descripcion;
		[DataMember]
		public int descripcion
		{
			get { return _descripcion; }
			set { _descripcion = value; }
		}


        private int _stock;
		[DataMember]
        public int stock
        {
            get { return _stock; }
            set { _stock = value; }
        }

        private int _precio;
		[DataMember]
		public int precio
		{
			get { return _precio; }
			set { _precio = value; }
		}


		private DateTime _fechaven;
		[DataMember]
		public DateTime  fechaven
		{
			get { return _fechaven; }
			set { _fechaven = value; }
		}








	}
}