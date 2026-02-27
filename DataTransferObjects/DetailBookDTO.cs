using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjects
{
    public class DetailBookDTO
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = null!;

        public string Author { get; set; } = null!;

        public int? PublishedYear { get; set; }

        public string Description { get; set; } = null!;

        public int? Quantity { get; set; }

        public int? BorrowedQuantity { get; set; }

        public int? AvailableQuantity { get; set; }

        public string? Image { get; set; }

        public string Language { get; set; } = null!;

        public bool IsActive { get; set; }

        public decimal Price { get; set; }

        public string CategoryName { get; set; }

        public int CategoryId { get; set; }

        public string? AddedById { get; set; }
    }
}
