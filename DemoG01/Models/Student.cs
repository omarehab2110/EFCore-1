using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{
    internal class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Fname { get; set; }

        [Required]
        [MaxLength(20)]
        public string Lname { get; set; }

        public double Age { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }
         public int departmentId { get; set; }


    }
}
