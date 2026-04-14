using MiniMedicalSuppliesAPI.Models;

namespace MiniMedicalSuppliesAPI.Services
{
    public class MedicalSupplyService
    {

        // Hard-code data
        private readonly List<MedicalSupply> _supplies = new()
        {
            new MedicalSupply { Id = 1, Name = "Paracetamol 500mg", Category = "Thuốc giảm đau", Quantity = 500, ExpiryYear = 2026 },
            new MedicalSupply { Id = 2, Name = "Khẩu trang y tế N95", Category = "Vật tư tiêu hao", Quantity = 30, ExpiryYear = 2028 },
            new MedicalSupply { Id = 3, Name = "Cồn sát trùng 90 độ", Category = "Dung dịch sát khuẩn", Quantity = 0, ExpiryYear = 2025 },
            new MedicalSupply { Id = 4, Name = "Băng gạc vô trùng", Category = "Vật tư tiêu hao", Quantity = 120, ExpiryYear = 2027 }
        };

        public IEnumerable<MedicalSupply> GetAll() => _supplies;

        public object GetStats()
        {
            return new
            {
                TotalCategories = _supplies.Select(s => s.Category).Distinct().Count(),
                TotalQuantity = _supplies.Sum(s => s.Quantity),
                AvailableItems = _supplies.Count(s => s.Quantity > 0),
                OutOfStockItems = _supplies.Count(s => s.Quantity == 0)
            };
        }
    }
}