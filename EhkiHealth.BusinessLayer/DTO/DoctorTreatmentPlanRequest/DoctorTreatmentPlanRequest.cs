using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class DoctorTreatmentPlanRequestDTO
    {
        public int PlanRequestId { get; set; }

        public int RequestId { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        public string? GoalsText { get; set; }

        public decimal? Price { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Status { get; set; }
        public bool DoctorAgreementAccepted { get; set; }

        public string? DoctorAgreementText { get; set; }
        public int DoctorId { get; set; }

        public string? DoctorName { get; set; }

        public string? DoctorSpecialty { get; set; }

        public string? DoctorProfileImage { get; set; }




        public DateTime? DoctorAgreementAcceptedAt { get; set; }

        public List<DoctorTreatmentPlanStageDTO> Stages { get; set; } = new();
    }
}