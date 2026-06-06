using EhkiHealth.BusinessLayer.Enums;

namespace EhkiHealth.BusinessLayer.DTO.TreatmentPlan
{
    public class TreatmentPlanResponseDTO
    {
        public int PlanId { get; set; }
        public string Title { get; set; }
        public string CoverImage { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int PhasesCount { get; set; }
        public int SessionsCount { get; set; }
        public int MeditationCount { get; set; }
        public TreatmentPlanStatus Status { get; set; }
    }
}