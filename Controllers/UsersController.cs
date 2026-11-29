using EMedicineBE.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace EMedicineBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private IConfiguration _conf;
        DAL dal = new DAL();
        public UsersController(IConfiguration config)
        {
            _conf = config;
        }

        [HttpPost]
        [Route("Registration")]
        public Response Registrion(Users user)
        {
            Response response = new Response();
            SqlConnection con = new SqlConnection(_conf.GetConnectionString("EMedCine").ToString());
            response = dal.UserRegistration(user,con);
            return response;
        }

        [HttpPost]
        [Route("login")]
        public Response Login(Users user)
        {
            Response response = new Response();
            SqlConnection con = new SqlConnection(_conf.GetConnectionString("EMedCine").ToString());
            response = dal.UserLogin(user, con);
            return response;
        }

        [HttpPost]
        [Route("viewUser")]
        public Response ViewUser(Users user)
        {
            Response response = new Response();
            SqlConnection con = new SqlConnection(_conf.GetConnectionString("EMedCine").ToString());
            response = dal.ViewUser(user.Id, con);
            return response;
        }

        [HttpPost]
        [Route("updateUser")]
        public Response UserUpdate(Users user)
        {
            Response response = new Response();
            SqlConnection con = new SqlConnection(_conf.GetConnectionString("EMedCine").ToString());
            response = dal.UpdateUser(user, con);
            return response;
        }


    }
}
