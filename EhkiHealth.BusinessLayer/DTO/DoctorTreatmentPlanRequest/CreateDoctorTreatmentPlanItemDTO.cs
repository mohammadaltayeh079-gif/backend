using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class CreateDoctorTreatmentPlanItemDTO
    {
        public string ItemType { get; set; }

        public int ItemNumber { get; set; }

        public string Title { get; set; }

        public string? Content { get; set; }

        public string? ExpectedGoal { get; set; }

        public string? ExpectedEffect { get; set; }
    }
}