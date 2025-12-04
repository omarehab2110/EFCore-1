using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoG01.Models.AirLines
{
    [Table("Aircraft_Routes")]
    internal class Aircraft_Routes
    {
        [Key]
        [Column("AC_Id")]
        public int ACId { get; set; }

        [Column("Route_Id")]
        public int RouteId { get; set; }

        public DateTime Departure { get; set; }

        [Column("Num_Of_Pass")]
        public int NumOfPass { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public DateTime Arrival { get; set; }
    }
}
