using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjects
{
    public class CreateUserByAdminDTO
    {
        public string Email { get; set; }
        public string FullName { get; set; }

        public int RoleId { get; set; }
    }
}
