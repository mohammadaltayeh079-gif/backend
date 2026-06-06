using EhkiHealth.BusinessLayer.DTO.Course;
using EhkiHealth.BusinessLayer.DTO.Enrollment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface IEnrollmentRepository
    {
        Task<int> EnrollAsync(EnrollCourseDTO enrollCourseDTO);

        Task<bool> IsUserEnrolledAsync(int courseId, int patientId);

        Task<IEnumerable<CourseResponseDTO>> GetUserCoursesAsync(int patientId);
    }
}
