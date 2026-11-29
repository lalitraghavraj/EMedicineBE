namespace EMedicineBE.Model
{
    public class Response
    {
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }

        public List<Users> UserList {  get; set; }
        public Users User { get; set; }

        public List<Medicine> MedicineList { get; set; }
        public Medicine Medicine { get; set; }

        public List<Orders> OrdersList { get; set; }
        public Orders Order { get; set; }

        public List<Cart> cartList { get; set; }
    
        public List<OrderItem> OrderItemList { get; set; }
        public OrderItem OrderItem { get; set; }

    }
}
