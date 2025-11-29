using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace ProgressHub.Models
{
    public class Visitor
    {
        [Key]
        public string Id { get; set; }  // unique identifier
        public List<Goal> Goals { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
    }

}