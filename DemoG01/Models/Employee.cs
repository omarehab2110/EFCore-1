using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models
{//poco class 
	[Table("Employeetable")]
	internal class Employee
	{
		[Key]
		public int EmpId { get; set; }

		[Column(name:"EmployeeName",TypeName ="varchar")]
		[MaxLength(50, ErrorMessage ="Name cant be over 50 char") ]//application validation
		[MinLength(3, ErrorMessage = "Name cant be less than 3 char")]
		//[StringLength(50,MinimumLength =3, ErrorMessage = "Name should be 3 to 50 char")]
		//[Length(3,50)]

		public string? EmpName { get; set; }

		[Column(TypeName = "decimal(10,2)")]
		//[Precision(10, 2)]
		public decimal Salary { get; set; }
		[Range(22,40)]//application validation
		//[AllowedValues(24,25,26, 27, 28, 29, 30)]//custom validation
		//[DeniedValues(33, 34)]//custom validation

		public int Age { get; set; }

		[Required]
		[EmailAddress]//application validation
		[DataType(DataType.EmailAddress)]//UI Hint Frontend

		public string Email { get; set; }

		[DataType(DataType.Password)]//UI Hint Fronend

		public string Password { get; set; }
		[Required]
		[Phone]

		public string Phonenumber { get; set; }

		[NotMapped]
		public string Username => Email.Split('@')[0];//computed column


	}
}
