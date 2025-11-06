using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduBot.Domain.Entities
{
    public class CourseTopic
    {
        public int CourseId { get; set; }
        public Course Course { get; set; } = default!;

        public int TopicId { get; set; }
        public Topic Topic { get; set; } = default!;
    }
}
