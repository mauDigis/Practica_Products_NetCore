using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Products
    {
        //Propiedades de Products

        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public Supplier Supplier { get; set; }

        public Category Category { get; set; }

        public string QuantityPerUnit { get; set; }

        public decimal UnitPrice { get; set; }

        public short UnitsInStock { get; set; }

        public short UnitsOnOrder { get; set; }

        public short ReorderLevel {get; set; }

        public bool Discontinued { get; set; }

        public List<object> ProductsList { get; set; }

    }
}
