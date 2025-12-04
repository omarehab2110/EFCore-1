using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{
	[Table("Departments")]
	internal class Department
	{
		[Key]
		public int DepartmentId { get; set; }

		[Required]
		[MaxLength(100)]
		public string Name { get; set; }

		[MaxLength(50)]
		public string HiringDate { get; set; }

		public int InstId { get; set; }
	}
}
