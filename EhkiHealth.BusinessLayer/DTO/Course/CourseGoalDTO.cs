using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Course
{
    public class CourseGoalDTO
    {
        public int GoalId { get; set; }

        public string GoalText { get; set; }

        public int? OrderIndex { get; set; }
    }
}
