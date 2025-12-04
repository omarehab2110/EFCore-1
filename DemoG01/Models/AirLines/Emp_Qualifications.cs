using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models.AirLines
{
    [Table("Emp_Qualifications")]
    internal class Emp_Qualifications
    {
        [Key]
        [Column("Emp_Id")]
        public int EmpId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Qualifications { get; set; }
    }
}
