using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace SystemRezerwacji.Models
{
    public class AccommodationUnit
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa obiektu jest wymagana.")]
        [StringLength(100, ErrorMessage = "Nazwa nie może być dłuższa niż 100 znaków.")]
        [Display(Name = "Nazwa obiektu")]
        public string Name { get; set; }

        [Display(Name = "Opis")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Typ obiektu")]
        public UnitType Type { get; set; }

        [Range(1, 20, ErrorMessage = "Pojemność musi wynosić od 1 do 20 osób.")]
        [Display(Name = "Max. ilość osób")]
        public int Capacity { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Display(Name = "Cena za noc")]
        public decimal PricePerNight { get; set; }

        [Display(Name = "Zdjęcie główne (URL)")]
        public string MainImageUrl { get; set; }

        [Display(Name = "Dostępny w ofercie")]
        public bool IsActive { get; set; } = true;

        public ICollection<Reservation> Reservations { get; set; }
    }
}
