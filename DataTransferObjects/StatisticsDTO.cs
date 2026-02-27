using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjects
{
    public class StatisticsDTO
    {
        public int TotalUsers { get; set; }
        public int TotalBooks { get; set; }
        public decimal TotalFineAmount { get; set; }

        public int TotalBookCategories { get; set; } = 0;

        public List<BorrowRecordDTO> BorrowDetails { get; set; }
    }
}
