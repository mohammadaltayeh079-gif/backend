using EhkiHealth.BusinessLayer.Interfaces;
using EhkiHealth.DataAccessLayer.Interfaces;
using EhkiHealth.DataAccessLayer.Repositories;
using EhkiHealth.DataAccessLayer.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace EhkiHealth.DataAccessLayer
{
    public static class DataAccessDependencies
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services)
        {
            services.AddScoped<ITreatmentPlanRepository, TreatmentPlanRepository>();
            services.AddScoped<ISessionRepository, SessionRepository>();
            services.AddScoped<IExerciseRepository, ExerciseRepository>();
            services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<IChatRepository, ChatRepository>();
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IAdminRepository, AdminRepository>();
            services.AddScoped<ICourseVideoRepository, CourseVideoRepository>();
            services.AddScoped<IDoctorRegistrationRequestRepository, DoctorRegistrationRequestRepository>();
            services.AddScoped<IDoctorRepository,DoctorRepository>();
            services.AddScoped<IDoctorReviewRepository,DoctorReviewRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            
           
            services.AddScoped<IDoctorCourseRequestRepository, DoctorCourseRequestRepository>();
            services.AddScoped<IDoctorSubmissionRequestRepository, DoctorSubmissionRequestRepository>();
            services.AddScoped<IDoctorTreatmentPlanRequestRepository, DoctorTreatmentPlanRequestRepository>();
            services.AddScoped<ISpecialtyRepository, SpecialtyRepository>();

            return services;
        }
    }
}