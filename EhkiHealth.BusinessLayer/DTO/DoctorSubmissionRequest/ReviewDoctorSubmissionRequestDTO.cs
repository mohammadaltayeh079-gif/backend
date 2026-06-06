using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorSubmissionRequest
{
    public class ReviewDoctorSubmissionRequestDTO
    {
        // approved / rejected
        public string Status { get; set; }

        public string? ReviewNotes { get; set; }

        public int? ApprovedByAdminId { get; set; }
    }
}
