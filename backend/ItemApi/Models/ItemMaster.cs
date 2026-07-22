namespace ItemApi.Models
{
    public class ItemMaster
    {
        public string? ItemCode { get; set; }

        public string ItemName { get; set; } = "";
        public int CategoryCode { get; set; }

        public DateTime WarrantyStartDate { get; set; }
        public DateTime WarrantyEndDate { get; set; }

        public string ItemType { get; set; } = "";
        public string IsActive { get; set; } = "";

        public string? CategoryName { get; set; }
    }
}