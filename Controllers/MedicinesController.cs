using EMedicineBE.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EMedicineBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicinesController : ControllerBase
    {
        private IConfiguration _conf;
        DAL dal = new DAL();
        public MedicinesController(IConfiguration config)
        {
            _conf = config;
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
