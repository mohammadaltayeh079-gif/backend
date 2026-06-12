using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Patient
{
    public class RecoverAccountRequest
    {
        public string AppUuid { get; set; } = "";
        public string RecoveryCode { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
