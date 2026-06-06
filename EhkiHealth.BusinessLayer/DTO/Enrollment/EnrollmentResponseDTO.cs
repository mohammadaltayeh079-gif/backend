using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Enrollment
{
    public class EnrollmentResponseDTO
    {
        public int EnrollmentId { get; set; }

        public int CourseId { get; set; }

        public DateTime? EnrolledAt { get; set; }
    }
}
