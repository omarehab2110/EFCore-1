using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models.AirLines
{
    [Table("Employees")]
    internal class AirlineEmployee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(250)]
        public string Address { get; set; }

        [MaxLength(10)]
        public string Gender { get; set; }

        [MaxLength(50)]
        public string Position { get; set; }

        [Column("BD_Year")]
        public int BDYear { get; set; }

        [Column("BD_Month")]
        public int BDMonth { get; set; }

        [Column("BD_Day")]
        public int BDDay { get; set; }

        [Column("AL_Id")]
        public int ALId { get; set; }
    }
}
