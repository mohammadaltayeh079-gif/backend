using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorFaq
{
    public class DoctorFaqDTO
    {
        public int FaqId { get; set; }

        public int DoctorId { get; set; }

        public string Question { get; set; } = string.Empty;

        public string Answer { get; set; } = string.Empty;
    }
}