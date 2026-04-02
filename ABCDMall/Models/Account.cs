using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ABCDMall.Models;

public partial class Account
{
    public int AccountId { get; set; }

    [Required(ErrorMessage = "The Email field is required")]
    [EmailAddress(ErrorMessage = "The Email field must be a valid email address")]
    public string AccountEmail { get; set; } = null!;

    [Required(ErrorMessage = "The Password field is required")]
    [RegularExpression("((?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%]).{6,20})",
            ErrorMessage = "Password must contain at least 1 number, 1 lower case letter, 1 uppercase letter, 1 special character and must have a length from 6 to 30 characters.")]
    public string AccountPassword { get; set; } = null!;

    public int AccountRole { get; set; }

    public string? AccountCode { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    [NotMapped]
    [Required(ErrorMessage = "Please confirm your password.")]
    [Compare("AccountPassword", ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = null!;
}
