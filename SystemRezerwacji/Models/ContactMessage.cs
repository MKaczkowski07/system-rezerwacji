using System;
using System.ComponentModel.DataAnnotations;

namespace SystemRezerwacji.Models
{
    public class ContactMessage
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Proszę podać swoje imię lub nazwę.")]
        [Display(Name = "Nadawca")]
        public string SenderName { get; set; }

        [Required(ErrorMessage = "Adres e-mail jest niezbędny do udzielenia odpowiedzi.")]
        [EmailAddress(ErrorMessage = "Niepoprawny format adresu e-mail.")]
        [Display(Name = "E-mail nadawcy")]
        public string SenderEmail { get; set; }

        [Required(ErrorMessage = "Wiadomość nie może być pusta.")]
        [Display(Name = "Treść wiadomości")]
        public string MessageBody { get; set; }

        [Display(Name = "Data wysłania")]
        public DateTime SentAt { get; set; } = DateTime.Now;

        [Display(Name = "Przeczytano")]
        public bool IsRead { get; set; } = false;
    }
}