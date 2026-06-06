using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class CreateDoctorTreatmentPlanStageDTO
    {
        public int StageNumber { get; set; }

        public string? StageTitle { get; set; }

        public string? ExpectedGoal { get; set; }

        public int IndividualSessionsCount { get; set; }

        

        public int VideosCount { get; set; }

        public int ActivitiesCount { get; set; }

        public List<CreateDoctorTreatmentPlanItemDTO> IndividualSessions { get; set; } = new();

        

        public List<CreateDoctorTreatmentPlanItemDTO> Videos { get; set; } = new();

        public List<CreateDoctorTreatmentPlanItemDTO> Activities { get; set; } = new();
    }
}