using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;



namespace ProgressHub.Models
{
    public class Recurrence
    {
        public int Id { get; set; }
        public RecurrenceType Type { get; set; }

        [Column(TypeName = "tinyint")]
        [Range(1, 50, ErrorMessage = "Interval must be between 1 and 50.")]

        public byte Interval { get; set; }

    }

}
