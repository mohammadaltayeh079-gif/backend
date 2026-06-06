using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorSubmissionRequest
{
    public class CreateDoctorSubmissionRequestDTO
    {
        public int DoctorId { get; set; }

        // article / course / treatment_plan
        public string RequestType { get; set; }

        public string? ReviewNotes { get; set; }
    }
}
