using DL;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.OleDb;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace BL
{
    public class Products
    {
        //GetAll con LINQ
        public static ML.Result GetAllLINQ()
        {
            ML.Result resultGetAll = new ML.Result();

            try
            {
                using (DL.NorthwindContext context = new DL.NorthwindContext())
                {
                    var queryResult = (from ProductsDb in context.Products
                                       join SupplierDb in context.Suppliers on ProductsDb.SupplierId equals SupplierDb.SupplierId
                                       join CategoryDb in context.Categories on ProductsDb.CategoryId equals CategoryDb.CategoryId
                                       select ProductsDb).ToList();

                    if (queryResult != null)
                    {
                        resultGetAll.Objects = new List<object>();

                        foreach (var productDB in queryResult)
                        {
                            ML.Products products = new ML.Products();

                            products.ProductID = productDB.ProductId;
                            products.ProductName = productDB.ProductName;

                            products.Supplier = new ML.Supplier();
                            products.Supplier.SupplierID = productDB.SupplierId.Value;
                            products.Supplier.CompanyName = productDB.Supplier.CompanyName;

                            products.Category = new ML.Category();
                            products.Category.CategoryID = productDB.CategoryId.Value;
                            products.Category.CategoryName = productDB.Category.CategoryName;

                            products.QuantityPerUnit = productDB.QuantityPerUnit;
                            products.UnitPrice = productDB.UnitPrice.Value;
                            products.UnitsInStock = productDB.UnitsInStock.Value;
                            products.UnitsOnOrder = productDB.UnitsOnOrder.Value;
                            products.ReorderLevel = productDB.ReorderLevel.Value;
                            products.Discontinued = productDB.Discontinued;

                            resultGetAll.Objects.Add(products);
                        }

                        resultGetAll.Correct = true;
                    }
                    else
                    {
                        resultGetAll.Correct = false;
                    }
                }
            }
            catch (Exception e)
            {
                resultGetAll.Correct = false;
                resultGetAll.ErrorMessage = e.Message;
                resultGetAll.Ex = e;
            }

            return resultGetAll;
        }
        public static ML.Result GetByIdLINQ(int ProductID)
        {
            ML.Result resultGetById = new ML.Result();

            try
            {
                using (DL.NorthwindContext context = new DL.NorthwindContext())
                {
                    var queryResult = (from ProductsDB in context.Products
                                       join SupplierDb in context.Suppliers on ProductsDB.SupplierId equals SupplierDb.SupplierId
                                       join CategoryDb in context.Categories on ProductsDB.CategoryId equals CategoryDb.CategoryId
                                       where ProductsDB.ProductId == ProductID
                                       select ProductsDB).SingleOrDefault();

                    if (queryResult != null)
                    {
                        ML.Products product = new ML.Products();

                        product.ProductID = queryResult.ProductId;
                        product.ProductName = queryResult.ProductName;

                        product.Supplier = new ML.Supplier();
                        product.Supplier.SupplierID = queryResult.SupplierId.Value;

                        product.Category = new ML.Category();
                        product.Category.CategoryID = queryResult.CategoryId.Value;

                        product.QuantityPerUnit = queryResult.QuantityPerUnit;
                        product.UnitPrice = queryResult.UnitPrice.Value;
                        product.UnitsInStock = queryResult.UnitsInStock.Value;
                        product.UnitsOnOrder = queryResult.UnitsOnOrder.Value;
                        product.ReorderLevel = queryResult.ReorderLevel.Value;
                        product.Discontinued = queryResult.Discontinued;

                        resultGetById.Object = product;
                        resultGetById.Correct = true;
                    }
                }
            }
            catch (Exception ex)
            {
                resultGetById.Correct = false;
                resultGetById.ErrorMessage = ex.Message;
                resultGetById.Ex = ex;
            }

            return resultGetById;
        }
        public static ML.Result AddSPEF(ML.Products product)
        {
            ML.Result resultAdd = new ML.Result();

            try
            {
                DL.NorthwindContext context = new DL.NorthwindContext();
                
                var queryResult = context.Products.FromSqlInterpolated(
                    $"EXECUTE ProductsAdd @ProductName={product.ProductName}, @SupplierID={product.Supplier.SupplierID}, @CategoryID={product.Category.CategoryID}, @QuantityPerUnit={product.QuantityPerUnit}, @UnitPrice={product.UnitPrice}, @UnitsInStock={product.UnitsInStock}, @UnitsOnOrder={product.UnitsOnOrder}, @ReorderLevel={product.ReorderLevel}, @Discontinued={product.Discontinued}")
                    .ToList();
              
                if (queryResult.Count > 0)
                {
                    resultAdd.Correct = true;
                }
                else
                {
                    resultAdd.Correct = false;
                }

            }
            catch (Exception e)
            {
                resultAdd.Correct = false;
                resultAdd.ErrorMessage = e.Message;
                resultAdd.Ex = e;
            }

            return resultAdd;
        }
        public static ML.Result UpdateSPEF(ML.Products product)
        {
            ML.Result resultAdd = new ML.Result();

            try
            {
                DL.NorthwindContext context = new DL.NorthwindContext();

                var queryResult = context.Products.FromSqlInterpolated(
                   $"EXECUTE ProducstUpdate @ProductID={product.ProductID}, @ProductName={product.ProductName}, @SupplierID={product.Supplier.SupplierID}, @CategoryID={product.Category.CategoryID}, @QuantityPerUnit={product.QuantityPerUnit}, @UnitPrice={product.UnitPrice}, @UnitsInStock={product.UnitsInStock}, @UnitsOnOrder={product.UnitsOnOrder}, @ReorderLevel={product.ReorderLevel}, @Discontinued={product.Discontinued}")
                   .ToList();

                if (queryResult.Count > 0)
                {
                    resultAdd.Correct = true;
                }
                else
                {
                    resultAdd.Correct = false;
                }

            }
            catch (Exception e)
            {
                resultAdd.Correct = false;
                resultAdd.ErrorMessage = e.Message;
                resultAdd.Ex = e;
            }

            return resultAdd;
        }
        public static ML.Result DeleteSPEF(int ProductID)
        {
            ML.Result resultAdd = new ML.Result();

            try
            {
                DL.NorthwindContext context = new DL.NorthwindContext();

                var queryResult = context.Products.FromSqlInterpolated(
                $"EXECUTE ProducstDelete @ProductID={ProductID}")
                .ToList();

                if (queryResult.Count > 0)
                {
                    resultAdd.Correct = true;
                }
                else
                {
                    resultAdd.Correct = false;
                }
            }
            catch (Exception e)
            {
                resultAdd.Correct = false;
                resultAdd.ErrorMessage = e.Message;
                resultAdd.Ex = e;
            }

            return resultAdd;
        }
    }
}
