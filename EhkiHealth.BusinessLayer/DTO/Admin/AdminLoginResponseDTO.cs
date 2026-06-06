using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EhkiHealth.BusinessLayer.DTO.Admin
{
    public class AdminLoginResponseDTO
    {
        public int AdminId { get; set; }

        public string FullName { get; set; }= string.Empty;

        public string Email { get; set; }= string.Empty;

        public string Token { get; set; }= string.Empty;
    }
}
