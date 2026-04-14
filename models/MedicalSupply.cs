namespace MiniMedicalSuppliesAPI.Models
{
    public class MedicalSupply
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int ExpiryYear { get; set; }
        
        public string Status 
        {
            get 
            {
                if (Quantity == 0) return "Out of stock";
                if (Quantity < 50) return "Low stock";
                return "Available";
            }
        }
    }
}