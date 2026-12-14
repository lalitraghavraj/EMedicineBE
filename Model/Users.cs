using Microsoft.AspNetCore.Http.HttpResults;

namespace EMedicineBE.Model
{
    public class Users
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string Lastname { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public decimal Fund { get; set; }
        public string Type { get; set; }
        public int Status { get; set; }
        public DateTime CreateOn { get; set; }




    }
}
