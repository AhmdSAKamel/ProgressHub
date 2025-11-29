
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace ProgressHub.Models
{

    public class Goal
    {
        // [key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Goal Title cannot be empty")]
        [MaxLength(40, ErrorMessage = "Goal Title cannot exceed 40 characters.")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Goal Description is required.")]
        [MaxLength(400, ErrorMessage = "Goal Decription cannot exceed 400 characters.")]
        public string? Description { get; set; }

        public List<TaskItem>? Tasks { get; set; }

        public bool hasAchieved { get; set; }

        public bool isContinuous { get; set; }


        // Each Goal MUST belong to an Achiever or a visitor
        public int? AchieverId { get; set; }       // Required foreign key
        public Achiever achiever { get; set; }    // Required navigation

        public string? VisitorId { get; set; }
        public Visitor visitor { get; set; }

    }

}

