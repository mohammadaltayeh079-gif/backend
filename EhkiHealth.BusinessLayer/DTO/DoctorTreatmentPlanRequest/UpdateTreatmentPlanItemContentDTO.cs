using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class UpdateTreatmentPlanItemContentDTO
    {
        public IFormFile? VideoFile { get; set; }

        public DateTime? SessionDate { get; set; }

        public TimeSpan? SessionTime { get; set; }

        public int? DurationMinutes { get; set; }

        public string? ActivityInstructions { get; set; }
        public bool IsAvailable { get; set; }
    }
}
