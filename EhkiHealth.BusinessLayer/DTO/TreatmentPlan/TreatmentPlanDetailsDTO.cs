using EhkiHealth.BusinessLayer.Enums;

namespace EhkiHealth.BusinessLayer.DTO.TreatmentPlan
{
    public class TreatmentPlanDetailsDTO
    {
        public int PlanId { get; set; }
        public int DoctorId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string PhasesJson { get; set; }
        public string GoalsJson { get; set; }
        public string FaqJson { get; set; }
        public string SpecialistsJson { get; set; }
        public string CoverImage { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int PhasesCount { get; set; }
        public int SessionsCount { get; set; }
        public int MeditationCount { get; set; }
        public TreatmentPlanStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}