using System;
using System.ComponentModel.DataAnnotations;

namespace StudentmanagementsystemFunctionapp.Model
{
    public class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required (ErrorMessage =" First Name is Required")]
        public string FirstName { get; set; }


        [Required(ErrorMessage = " Last Name is Required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = " Age is Required")]
        [Range(1, 100, ErrorMessage = " Age must be between 1 and 100")]
        public int Age { get; set; }

        [Required(ErrorMessage = " Address is Required")]
        [MaxLength(100, ErrorMessage = " Address should not exceed 100 characters")]
        public string Address { get; set; }

        [Required(ErrorMessage = " Email is Required")]
        [EmailAddress(ErrorMessage = " Invalid Email Address")]
        public string Email { get; set; }

        public string CurrentClass { get; set; } = String.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
