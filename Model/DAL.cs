using EMedicineBE.Model;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EMedicineBE.Model
{
    public class DAL
    {

        public DAL()
        {


        }




        public Response UserRegistration(Users users, SqlConnection con)
        {
            Response response = new Response();

            SqlCommand cmd = new SqlCommand("sp_registratoin", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FirstName", users.FirstName);
            cmd.Parameters.AddWithValue("@Lastname", users.Lastname);
            cmd.Parameters.AddWithValue("@Password", users.Password);
            cmd.Parameters.AddWithValue("@Email", users.Email);
            cmd.Parameters.AddWithValue("@Fund", 0);
            cmd.Parameters.AddWithValue("@Type", "Users");
            cmd.Parameters.AddWithValue("@Status", 0);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Registration successfully";
            }
            else
            {
                {
                    response.StatusCode = 100;
                    response.StatusMessage = "Registration fail";
                }
            }

            return response;
        }
        public Response UserLogin(Users users, SqlConnection con)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_login", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Password", users.Password);
            cmd.Parameters.AddWithValue("@Email", users.Email);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Login successfully";
            }
            else
            {

                response.StatusCode = 100;
                response.StatusMessage = "login fail";

            }

            return response;
        }
        public Response ViewUser(int Id, SqlConnection con)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_ViwUser", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", Id);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Login successfully";
                response.UserList = dt.AsEnumerable()
              .Select(row => new Users
              {
                  Id = row.Field<int>("Id"),
                  FirstName = row.Field<string>("FirstName") ?? "",
                  Lastname = row.Field<string>("Lastname") ?? "",
                  Password = row.Field<string>("Password") ?? "",
                  Email = row.Field<string>("Email") ?? "",
                  Fund = row.Field<decimal>("Fund"),
                  Type = row.Field<string>("Type") ?? "",
                  Status = row.Field<int?>("Status") ?? 0  // DBNull → null automatically
              })
             .ToList();


            }
            else
            {

                response.StatusCode = 100;
                response.StatusMessage = "login fail";

            }

            return response;
        }

        public Response UpdateUser(Users users, SqlConnection con)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_updateUser", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", users.Id);
            cmd.Parameters.AddWithValue("@FirstName", users.FirstName);
            cmd.Parameters.AddWithValue("@Lastname", users.Lastname);
            cmd.Parameters.AddWithValue("@Password", users.Password);
            cmd.Parameters.AddWithValue("@Email", users.Email);
            cmd.Parameters.AddWithValue("@Fund", users.Fund);
            cmd.Parameters.AddWithValue("@Type", users.Type);
            cmd.Parameters.AddWithValue("@Status", users.Status);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "User update successfully";
            }
            else
            {

                response.StatusCode = 100;
                response.StatusMessage = "User update fail";
            }

            return response;
        }

        public Response AddtoCart(Cart cart, SqlConnection con)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_addtoCart", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", cart.UserId);
            cmd.Parameters.AddWithValue("@MedicineId", cart.MedicineId);
            cmd.Parameters.AddWithValue("@UnitPrice", cart.UnitPrice);
            cmd.Parameters.AddWithValue("@Discount", cart.Discount);
            cmd.Parameters.AddWithValue("@Quntity", cart.Quantity);
            cmd.Parameters.AddWithValue("@TotolPrice", cart.TotolPrice);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "add to cart successfully";
            }
            else
            {

                response.StatusCode = 100;
                response.StatusMessage = "add to cart  fail";
            }

            return response;
        }
        public Response PleceOrder(Users users, SqlConnection con)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_placeOrder", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", users.Id);
            //cmd.Parameters.AddWithValue("@MedicineId", cart.MedicineId);
            //cmd.Parameters.AddWithValue("@UnitPrice", cart.UnitPrice);
            //cmd.Parameters.AddWithValue("@Discount", cart.Discount);
            //cmd.Parameters.AddWithValue("@Quntity", cart.Quantity);
            //cmd.Parameters.AddWithValue("@TotolPrice", cart.TotolPrice);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Order is pleace  successfully";
            }
            else
            {

                response.StatusCode = 100;
                response.StatusMessage = "Order is pleace is  failed";
            }

            return response;
        }
        public Response ViewOrdersList(Users users, SqlConnection con)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_viewUserOrder", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Type", users.Type);
            cmd.Parameters.AddWithValue("@Id", users.Id);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "order get successfully";
                response.OrdersList = dt.AsEnumerable()
              .Select(row => new Orders
              {
                  Id = row.Field<int>("Id"),
                  UserId = row.Field<int>("UserId"),
                  OrderNo = row.Field<string>("OrderNo") ?? "",
                  OrderTotal = row.Field<decimal>("OrderTotal") ,
                  OrderStatus = row.Field<string>("OrderStatus") ?? ""
                  
              })
             .ToList();


            }
            else
            {

                response.StatusCode = 100;
                response.StatusMessage = "Order geting fail";

            }

            return response;
        }

        public Response AddUpdateMedicine(Medicine medicine, SqlConnection con)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_addUpdateMedicine", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", medicine.Id);
            cmd.Parameters.AddWithValue("@Name", medicine.Name);
            cmd.Parameters.AddWithValue("@Manufacturer", medicine.Manufacturer);
            cmd.Parameters.AddWithValue("@UnitPrice", medicine.UnitPrice);
            cmd.Parameters.AddWithValue("@Discount", medicine.Discount);
            cmd.Parameters.AddWithValue("@Quantity", medicine.Quantity);
            cmd.Parameters.AddWithValue("@ExpDate", medicine.ExpDate);
            cmd.Parameters.AddWithValue("@ImageUrl", medicine.ImageUrl);
            cmd.Parameters.AddWithValue("@Status", medicine.Status);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Medicine update successfully";
            }
            else
            {

                response.StatusCode = 100;
                response.StatusMessage = "Medicine update fail";
            }

            return response;
        }
        
        public Response userList(SqlConnection con)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_UserList", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
         

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                response.StatusCode = 200;
                response.StatusMessage = "Get User List successfully";
                response.UserList = dt.AsEnumerable()
              .Select(row => new Users
              {
                  Id = row.Field<int>("Id"),
                  FirstName = row.Field<string>("FirstName") ?? "",
                  Lastname = row.Field<string>("Lastname") ?? "",
                  Password = row.Field<string>("Password") ?? "",
                  Email = row.Field<string>("Email") ?? "",
                  Fund = row.Field<decimal>("Fund"),
                  Type = row.Field<string>("Type") ?? "",
                  Status = row.Field<int?>("Status") ?? 0  // DBNull → null automatically
              })
             .ToList();


            }
            else
            {

                response.StatusCode = 100;
                response.StatusMessage = "Fail UserList ";

            }

            return response;
        }


    
    
    }
}
