using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace ProgressHub.Models
{
    public class SystemUser : Person
    {
        [Key]
        public int UserId { get; set; }
        public string Role { get; set; }  // I'll implement later on!
        public bool IsActive { get; set; }
    }

}