using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SystemRezerwacji.Models
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AccommodationUnitId { get; set; }


        [ForeignKey("AccommodationUnitId")]
        [ValidateNever]
        public AccommodationUnit AccommodationUnit { get; set; }

        [Required(ErrorMessage = "Imię jest wymagane.")]
        [Display(Name = "Imię")]
        public string GuestFirstName { get; set; }

        [Required(ErrorMessage = "Nazwisko jest wymagane.")]
        [Display(Name = "Nazwisko")]
        public string GuestLastName { get; set; }

        [Required(ErrorMessage = "Adres e-mail jest wymagany.")]
        [EmailAddress(ErrorMessage = "Niepoprawny format adresu e-mail.")]
        [Display(Name = "E-mail")]
        public string GuestEmail { get; set; }

        [Phone(ErrorMessage = "Niepoprawny format numeru telefonu.")]
        [Display(Name = "Telefon kontaktowy")]
        public string GuestPhone { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Data zameldowania")]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Data wymeldowania")]
        public DateTime EndDate { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [DataType(DataType.Currency)]
        [Display(Name = "Całkowity koszt")]
        public decimal TotalPrice { get; set; }

        [Required]
        [Display(Name = "Status")]
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        [Display(Name = "Data złożenia rezerwacji")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}