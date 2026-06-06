using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class UnlockTreatmentPlanStageForPatientDTO
    {
        public int SubscriptionId { get; set; }

        public int StageId { get; set; }
    }
}
