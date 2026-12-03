using System;

namespace PillWatch.Models
{
    public class Medicine
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Category { get; set; } = "";

        public int Quantity { get; set; }

        public DateTime ExpiryDate { get; set; }

        public string StorageLocation { get; set; } = "";

        public string Notes { get; set; } = "";

        public DateTime CreatedAt { get; set; }
    }
}