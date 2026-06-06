using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class DoctorTreatmentPlanItemDTO
    {
        public int ItemId { get; set; }

        public string ItemType { get; set; }

        public int ItemNumber { get; set; }

        public string Title { get; set; }

        public string? Content { get; set; }

        public string? ExpectedEffect { get; set; }

        // video
        public string? VideoPath { get; set; }

        // sessions
        public DateTime? SessionDate { get; set; }

        public TimeSpan? SessionTime { get; set; }

        public int? DurationMinutes { get; set; }

        // activity
        public string? ActivityInstructions { get; set; }

        public bool IsCompleted { get; set; }
        public bool IsAvailable { get; set; }
    }
}