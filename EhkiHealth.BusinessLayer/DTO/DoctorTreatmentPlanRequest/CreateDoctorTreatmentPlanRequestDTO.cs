using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class CreateDoctorTreatmentPlanRequestDTO
    {
        public int DoctorId { get; set; }

        public string Title { get; set; }

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        public string? GoalsText { get; set; }

        public decimal? Price { get; set; }

        public bool IncludeIndividualSessions { get; set; }

        

        public bool IncludeVideos { get; set; }

        public bool IncludeActivities { get; set; }

        public int TotalIndividualSessions { get; set; }

        

        public int TotalVideos { get; set; }

        public int TotalActivities { get; set; }
        public bool DoctorAgreementAccepted { get; set; }

        public string? DoctorAgreementText { get; set; }
        

        public List<CreateDoctorTreatmentPlanStageDTO> Stages
        { get; set; } = new();
    }
}
