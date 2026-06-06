using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorSubmissionRequest
{
    public class DoctorSubmissionRequestDTO
    {
        public int RequestId { get; set; }
        public int DoctorId { get; set; }

        // article / course / treatment_plan
        public string RequestType { get; set; }

        // pending / approved / rejected
        public string Status { get; set; }

        public string? ReviewNotes { get; set; }

        public DateTime SubmittedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }

        public int? ApprovedByAdminId { get; set; }
    }
}
