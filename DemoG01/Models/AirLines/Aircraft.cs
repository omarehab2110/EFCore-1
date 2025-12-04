using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models.AirLines
{
    [Table("Aircrafts")]
    internal class Aircraft
    {
        [Key]
        public int Id { get; set; }

        public int Capacity { get; set; }

        [MaxLength(50)]
        public string Model { get; set; }

        [MaxLength(100)]
        [Column("Maj_pilot")]
        public string MajPilot { get; set; }

        [MaxLength(100)]
        public string Assistant { get; set; }

        [MaxLength(100)]
        public string Host1 { get; set; }

        [MaxLength(100)]
        public string Host2 { get; set; }

        [Column("AL_Id")]
        public int ALId { get; set; }
    }
}
