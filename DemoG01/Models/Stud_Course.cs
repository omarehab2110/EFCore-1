using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{
    internal class Stud_Course
    {
        [Key]
        public int StudID { get; set; }
        public int CourseId { get; set; }

        [MaxLength(10)]
        public string Grade { get; set; }


    }
}
