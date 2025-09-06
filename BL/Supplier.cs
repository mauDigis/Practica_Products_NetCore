using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Supplier
    {
        public static ML.Result GetAll()
        {
            ML.Result resultGetAllSuppliers = new ML.Result();

            try
            {
                using (DL.NorthwindContext context = new DL.NorthwindContext())
                {
                    var queryResult = (from SupplierDb in context.Suppliers
                                       select SupplierDb).ToList();

                    if (queryResult != null)
                    {
                        resultGetAllSuppliers.Objects = new List<object>();

                        foreach (DL.Supplier supplierDb in queryResult)
                        {
                            ML.Supplier supplier = new ML.Supplier();

                            supplier.SupplierID = supplierDb.SupplierId;
                            supplier.CompanyName = supplierDb.CompanyName;

                            resultGetAllSuppliers.Objects.Add(supplier);

                        }

                        resultGetAllSuppliers.Correct = true;

                    }
                    else
                    {
                        resultGetAllSuppliers.Correct = false;
                    }
                }

            }
            catch (Exception ex)
            {
                resultGetAllSuppliers.Correct = false;
                resultGetAllSuppliers.ErrorMessage = ex.Message;
                resultGetAllSuppliers.Ex = ex;
            }

            return resultGetAllSuppliers;
        }
    }
}
