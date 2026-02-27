using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjects
{
    public class ListRequestBorrowByStudentDTO
    {
        public string Title { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? StudentCode { get; set; }
        public DateTime? BorrowDate { get; set; }
        public DateTime? PickupDeadline { get; set; }
        public string StatusName { get; set; } = null!;
        public Guid BookId { get; set; }
        public Guid Id { get; set; }
        public string? Reason { get; set; }
        public string? FullName { get; set; }

        public DateTime? ApprovedDate { get; set; }
        public DateTime? DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }
        public decimal? FineAmount { get; set; }
    }
}
