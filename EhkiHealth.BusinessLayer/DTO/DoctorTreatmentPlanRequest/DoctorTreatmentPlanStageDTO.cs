using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class DoctorTreatmentPlanStageDTO
    {
        public int StageId { get; set; }

        public int StageNumber { get; set; }

        public string? StageTitle { get; set; }

        public string? ExpectedGoal { get; set; }

        public int IndividualSessionsCount { get; set; }

        

        public int VideosCount { get; set; }
        public bool IsUnlockedByDefault { get; set; }

        public int ActivitiesCount { get; set; }

        public List<DoctorTreatmentPlanItemDTO>IndividualSessions{ get; set; } = new();

        


        public List<DoctorTreatmentPlanItemDTO> Videos { get; set; } = new();

        public List<DoctorTreatmentPlanItemDTO>Activities{ get; set; } = new();
    }
}