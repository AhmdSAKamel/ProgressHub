using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ProgressHub.Models
{
    public class Person
    {

        [Key]
        public int PersonId { get; set; }

        [Required(ErrorMessage = "Username cannot be empty")]
        [MaxLength(20, ErrorMessage = "Username cannot exceed 20 characters.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password cannot be empty!")]
        [MaxLength(100, ErrorMessage = "Password cannot exceed 35 characters.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "First Name cannot be empty")]
        [MaxLength(15, ErrorMessage = "First name cannot exceed 15 characters.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name cannot be empty")]
        [MaxLength(15, ErrorMessage = "Last name cannot exceed 15 characters.")]
        public string LastName { get; set; }


        [Required(ErrorMessage = "Email Address can't be empty!")]
        [MaxLength(50, ErrorMessage = "Email Address cannot exceed 50 characters.")]
        public string Email { get; set; }

        public Achiever? Achiever { get; set; }

    }

}