using EhkiHealth.BusinessLayer.Interfaces;
using EhkiHealth.BusinessLayer.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EhkiHealth.BusinessLayer
{
    public static class BusinessDependencies
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<ITreatmentPlanService, TreatmentPlanService>();
            services.AddScoped<ISessionService, SessionService>();
            services.AddScoped<IExerciseService, ExerciseService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IChatService, ChatService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<DoctorService>();
            services.AddScoped<AdminService>();
            services.AddScoped<CourseVideoService>();
            services.AddScoped<JwtService>();

            services.AddScoped<DoctorCourseRequestService>();
            services.AddScoped<DoctorSubmissionRequestService>();
            services.AddScoped<DoctorTreatmentPlanRequestService>();
            services.AddScoped<NotificationService>();
            services.AddScoped<EmailService>();


            return services;
        }
    }
}