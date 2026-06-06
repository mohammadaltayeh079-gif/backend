using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Admin
{
    public class AdminDTO
    {
        public int AdminId { get; set; }

        public string FullName { get; set; }= string.Empty;

        public string Email { get; set; }= string.Empty;
    }
}
