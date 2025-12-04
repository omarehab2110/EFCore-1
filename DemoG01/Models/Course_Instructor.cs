using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{
    internal class Course_Instructor
    {
        [Key]
        public int CourseId { get; set; }
        public int InstId { get; set; }
        public double evaluation { get; set; }

    }
}
