using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace ProgressHub.Models
{

    public class Achiever
    {

        [Key]
        public int AchieverId { get; set; }

        public int PersonId { get; set; }

        public Person Person { get; set; }

        public List<Goal>? Goals { get; set; }

    }

}
