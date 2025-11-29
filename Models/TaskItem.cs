using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ProgressHub.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        /*
        This will catch: " " (one space)  
        " " (any number of spaces)
        "\t" (tabs)
        "\r\n" (line breaks)
        */

        [Required(ErrorMessage = "Task Title cannot be empty")]
        [MaxLength(50, ErrorMessage = "Task Title cannot exceed 50 characters.")]
        [RegularExpression(@"^(?!\s*$).+", ErrorMessage = "Task Title cannot be empty or whitespace.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Task Description cannot be empty")]
        [MaxLength(50, ErrorMessage = "Task Description cannot exceed 50 characters.")]
        [RegularExpression(@"^(?!\s*$).+", ErrorMessage = "Task Description cannot be empty or whitespace.")]
        public string Description { get; set; }
        public bool IsCompleted { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int? RecurrenceId { get; set; }     // Optional FK
        public Recurrence? Recurrence { get; set; }     // Optional, per task


        public int GoalId { get; set; }
        public Goal goal { get; set; }

    }


}