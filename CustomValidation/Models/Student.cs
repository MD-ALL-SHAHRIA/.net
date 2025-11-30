using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CustomValidation.Models
{
    public class Student
    {
        [Required(ErrorMessage ="Name is Required")]
        [RegularExpression(@"^[A-Za-z\s._-]+$", ErrorMessage = "Name can contain only letters and symbols")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Id is Required")]
        [RegularExpression(@"^\d{2}-\d{5}-[1-3]$", ErrorMessage ="Id must follow xx-xxxxx-x pattarn")]
        public string Id { get; set; }

        [Required(ErrorMessage = "Cgpa is Required")]
        [Range(0.0, 4.0)]
        public double Cgpa { get; set; }

        [Required(ErrorMessage = "Date of Birth is Required")]
        [CustomValidation(typeof(Student),nameof(ValidateAge))]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage ="Email is Required")]
        [CustomValidation(typeof(Student), nameof(ValidateEmail))]
        public string Email { get; set; }



        // custom validation start

        public static ValidationResult ValidateAge(DateTime dob,ValidationContext context)
        {
            int age = DateTime.Today.Year - dob.Year;

            if (dob.Date > DateTime.Today.AddYears(-age)) age--;
            return age >= 18
                ? ValidationResult.Success
                : new ValidationResult("Age must be at least 18 as of today");
        }


        public static ValidationResult ValidateEmail(string email,ValidationContext context)
        {
            var instance = context.ObjectInstance as Student;

            if (instance == null || string.IsNullOrEmpty(instance.Id))
                return new ValidationResult("Id must be enterd before Email");  
            string expectedEmail = instance.Id + "@student.aiub.edu";
            


            return email.Equals(expectedEmail, StringComparison.OrdinalIgnoreCase)
                ? ValidationResult.Success
                : new ValidationResult($"Email must be: {expectedEmail}");


        }

    }
}