using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class PatientTreatmentPlanProgressDTO
    {
        public int SubscriptionId { get; set; }

        public int PlanRequestId { get; set; }

        public string PlanTitle { get; set; } = "";

        public int PatientId { get; set; }

        public string PatientName { get; set; } = "";

        public List<PatientTreatmentPlanStageProgressDTO> Stages { get; set; } = new();
    }

    public class PatientTreatmentPlanStageProgressDTO
    {
        public int StageId { get; set; }

        public int StageNumber { get; set; }

        public string? StageTitle { get; set; }

        public string? ExpectedGoal { get; set; }

        public bool IsUnlocked { get; set; }

        public List<PatientTreatmentPlanItemProgressDTO> Items { get; set; } = new();
    }

    public class PatientTreatmentPlanItemProgressDTO
    {
        public int ItemId { get; set; }

        public string ItemType { get; set; } = "";

        public int ItemNumber { get; set; }

        public string Title { get; set; } = "";

        public string? Content { get; set; }

        public string? ExpectedEffect { get; set; }

        public bool IsUnlocked { get; set; }

        public bool IsCompleted { get; set; }
        public string? VideoPath { get; set; }
    }
}
