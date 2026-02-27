using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjects
{
    public class CreatRequestBorrowDTO
    {
        public Guid Id { get; set; }

        public string UserId { get; set; } = null!;

        public Guid BookId { get; set; }
        public int StatusId { get; set; }
        public DateTime? BorrowDate { get; set; }

        public DateTime? PickupDeadline { get; set; }
    }
}
