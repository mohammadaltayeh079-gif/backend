using EhkiHealth.BusinessLayer.Enums;

namespace EhkiHealth.BusinessLayer.DTO.TreatmentPlan
{
    public class TreatmentPlanSubscriptionResponseDTO
    {
        public int SubscriptionId { get; set; }
        public int PlanId { get; set; }
        public int PatientId { get; set; }
        public DateTime SubscribedAt { get; set; }
        public SubscriptionStatus Status { get; set; }
    }
}