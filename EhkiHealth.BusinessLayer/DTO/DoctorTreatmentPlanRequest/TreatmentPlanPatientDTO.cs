using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class TreatmentPlanPatientDTO
    {
        public int SubscriptionId { get; set; }

        public int PatientId { get; set; }

        public string? PatientName { get; set; }

        public DateTime SubscribedAt { get; set; }

        public string Status { get; set; } = "";

        public int CurrentStageNumber { get; set; }

        public int ProgressPercentage { get; set; }
    }
}