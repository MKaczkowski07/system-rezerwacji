using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SystemRezerwacji.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Wybór obiektu noclegowego jest wymagany.")]
        [Display(Name = "Obiekt noclegowy")]
        public int AccommodationUnitId { get; set; }

        public AccommodationUnit? AccommodationUnit { get; set; }

        [Required(ErrorMessage = "Imię jest wymagane.")]
        [StringLength(50, ErrorMessage = "Imię nie może być dłuższe niż 50 znaków.")]
        [Display(Name = "Imię")]
        public string GuestFirstName { get; set; }

        [Required(ErrorMessage = "Nazwisko jest wymagane.")]
        [StringLength(50, ErrorMessage = "Nazwisko nie może być dłuższe niż 50 znaków.")]
        [Display(Name = "Nazwisko")]
        public string GuestLastName { get; set; }

        [Required(ErrorMessage = "Adres e-mail jest wymagany.")]
        [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail (np. jan@kowalski.pl).")]
        [Display(Name = "E-mail")]
        public string GuestEmail { get; set; }

        [Required(ErrorMessage = "Numer telefonu jest wymagany.")]
        [RegularExpression(@"^[0-9]{9}$", ErrorMessage = "Podaj poprawny numer telefonu, składający się z dokładnie 9 cyfr bez spacji (np. 505123123).")]
        [Display(Name = "Telefon kontaktowy")]
        public string GuestPhone { get; set; }

        [Required(ErrorMessage = "Data zameldowania jest wymagana.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data zameldowania")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Data wymeldowania jest wymagana.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data wymeldowania")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Całkowity koszt")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "Status")]
        public ReservationStatus Status { get; set; }

        [Display(Name = "Złożono")]
        public DateTime CreatedAt { get; set; }
    }
}