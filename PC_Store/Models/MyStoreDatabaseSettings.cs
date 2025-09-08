namespace PC_Store.Models
{
    public class MyStoreDatabaseSettings
    {
        public string ConnectionString { get; set; } 
        public string Database { get; set; } 
        public string Products { get; set; } = "products";
        public string Brands { get; set; } = "brands"; 
        public string Categories { get; set; } = "categories";
    }
}
