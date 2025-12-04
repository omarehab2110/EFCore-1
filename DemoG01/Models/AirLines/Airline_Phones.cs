using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models.AirLines
{
    [Table("Airline_Phones")]
    internal class Airline_Phones
    {
        [Key]
        [Column("AL_Id")]
        public int ALId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Phones { get; set; }
    }
}
