using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace SL_ApiProducts.Controllers
{
    [Route("api/[controller]")] //api/Products
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // Métodos para la API de Product

        [HttpGet("GetAll")]
        public ActionResult<ML.Result> GetAll()
        {
            ML.Result resultGetAllAPI = BL.Products.GetAllLINQ();

            if (resultGetAllAPI.Correct)
            {
                return Ok(resultGetAllAPI);
            }
            else
            {
                return StatusCode(406, "No se encontraron productos.");
            }
        }

        [HttpGet("GetById/{ProductID}")]
        public ActionResult<ML.Result> GetById(int ProductID)
        {
            ML.Result resultGetByIdAPI = BL.Products.GetByIdLINQ(ProductID);

            if (resultGetByIdAPI.Correct)
            {
                return Ok(resultGetByIdAPI);
            }
            else
            {
                return StatusCode(406, "No se encontró el producto.");
            }
        }

        [HttpPost("Add")]
        public ActionResult<ML.Result> Add([FromBody] ML.Products products)
        {
            ML.Result resultAddAPI = BL.Products.AddSPEF(products);

            if (resultAddAPI.Correct)
            {
                return Ok(resultAddAPI);
            }
            else
            {
                return StatusCode(406, "Verifica los datos.");
            }
        }

        [HttpPut("Update")]
        public ActionResult<ML.Result> Update([FromBody] ML.Products products)
        {
            ML.Result resultUpdateAPI = BL.Products.UpdateSPEF(products);

            if (resultUpdateAPI.Correct)
            {
                return Ok(resultUpdateAPI);
            }
            else
            {
                return StatusCode(406, "Verifica los datos.");
            }
        }

        [HttpDelete("Delete/{ProductID}")]
        public ActionResult<ML.Result> Delete(int ProductID)
        {
            ML.Result resultDeleteAPI = BL.Products.DeleteSPEF(ProductID);

            if (resultDeleteAPI.Correct)
            {
                return Ok(resultDeleteAPI);
            }
            else
            {
                return StatusCode(406, "Verifica que el ProductID exista.");
            }
        }
    }
}

