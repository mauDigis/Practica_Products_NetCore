using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Category
    {
        public static ML.Result GetAll()
        {
            ML.Result resultGetAllCategories = new ML.Result();

            try
            {
                using (DL.NorthwindContext context = new DL.NorthwindContext())
                {
                    var queryResult = (from CategoryDb in context.Categories
                                       select CategoryDb).ToList();

                    if (queryResult != null)
                    {
                        resultGetAllCategories.Objects = new List<object>();

                        foreach (DL.Category categoryDB in queryResult)
                        {
                            ML.Category category = new ML.Category();

                            category.CategoryID = categoryDB.CategoryId;
                            category.CategoryName = categoryDB.CategoryName;

                            resultGetAllCategories.Objects.Add(category);

                        }

                        resultGetAllCategories.Correct = true;

                    }
                    else
                    {
                        resultGetAllCategories.Correct = false;
                    }
                }

            }
            catch (Exception ex)
            {
                resultGetAllCategories.Correct = false;
                resultGetAllCategories.ErrorMessage = ex.Message;
                resultGetAllCategories.Ex = ex;
            }

            return resultGetAllCategories;
        }
    }
}
