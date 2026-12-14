using EMedicineBE.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EMedicineBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private IConfiguration _conf;
        DAL dal = new DAL();
        public AdminController(IConfiguration config)
        {
            _conf = config;
        }

        [HttpPost]
        [Route("addUpdateMedicine")]
        [AutoValidateAntiforgeryToken]
        public Response addUpdateMedicine(Medicine medicine)
        {
            Response response = new Response();
            SqlConnection con = new SqlConnection(_conf.GetConnectionString("EMedCine").ToString());
            response = dal.AddUpdateMedicine(medicine, con);
            return response;

        }

        [HttpPost]
        [Route("userList")]
        public Response userList()
        {
            Response response = new Response();
            SqlConnection con = new SqlConnection(_conf.GetConnectionString("EMedCine").ToString());
            response = dal.userList(con);
            return response;

        }
    }
}
