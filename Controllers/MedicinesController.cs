using EMedicineBE.Model;
using EMedicineBE.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace EMedicineBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicinesController : ControllerBase
    {
        private IConfiguration _conf;
        private readonly ISupplierClient _supplier;
        DAL dal = new DAL();
        public MedicinesController(IConfiguration config, ISupplierClient supplier)
        {
            _conf = config;
            _supplier = supplier;
        }

        // GET: api/Medicines/5/supplierStock
        // Asks the external supplier how many units of a medicine it has.
        [HttpGet("{id:int}/supplierStock")]
        public async Task<IActionResult> GetSupplierStock(int id, CancellationToken ct)
        {
            try
            {
                var stock = await _supplier.GetStockAsync(id, ct);
                return Ok(new { medicineId = id, supplierStock = stock });
            }
            catch (Exception ex) when (ex is HttpRequestException
                                          or TimeoutRejectedException
                                          or BrokenCircuitException
                                          or InvalidOperationException)
            {
                // Supplier is down, too slow, the circuit breaker is open, or the reply was invalid:
                // answer quickly with a clear status instead of failing the whole page.
                return StatusCode(StatusCodes.Status503ServiceUnavailable,
                    new { medicineId = id, message = "Supplier stock is unavailable right now." });
            }
        }

        [HttpPost]
        [Route("addToCart")]
        public Response AddtoCart(Cart cart)
        {
            Response response = new Response();
            SqlConnection con = new SqlConnection(_conf.GetConnectionString("EMedCine").ToString());
            response= dal.AddtoCart(cart, con);

            return response;
        }


        [HttpPost]
        [Route("PlaceOrder")]
        public Response PlaceOrder(Users users)
        {
            Response response = new Response();
            SqlConnection con = new SqlConnection(_conf.GetConnectionString("EMedCine").ToString());
            response = dal.PleceOrder(users, con);

            return response;
        }

        [HttpPost]
        [Route("OrderList")]
        public Response OrderList(Users users)
        {
            Response response = new Response();
            SqlConnection con = new SqlConnection(_conf.GetConnectionString("EMedCine").ToString());
            response = dal.ViewOrdersList(users, con);

            return response;
        }

    }
}
