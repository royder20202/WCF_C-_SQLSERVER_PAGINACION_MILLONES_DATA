using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace productowcfservice
{
	[DataContract]
    public class cproducto
    {


		private int _id;
		[DataMember ]
		public int id
		{
			get { return _id; }
			set { _id = value; }
		}


		private string _descripcion;
		[DataMember]
		public String  descripcion
		{
			get { return _descripcion; }
			set { _descripcion = value; }
		}


		private int _stock;
		[DataMember]
		public int	stock
		{
			get { return _stock; }
			set { _stock = value; }
		}


		private decimal  _precio;
		[DataMember]
		public decimal precio
		{
			get { return _precio; }
			set { _precio = value; }
		}


		private DateTime  _fechaven;
		[DataMember]
		public DateTime  fechaven
		{
			get { return _fechaven; }
			set { _fechaven = value; }
		}






	}
}