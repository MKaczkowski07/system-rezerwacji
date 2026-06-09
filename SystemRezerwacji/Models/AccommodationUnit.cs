using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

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

        [ValidateNever]
        [Display(Name = "Opis")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Typ obiektu")]
        public UnitType Type { get; set; }

        [Range(1, 20, ErrorMessage = "Pojemność musi wynosić od 1 do 20 osób.")]
        [Display(Name = "Max. ilość osób")]
        public int Capacity { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Required]
        [DataType(DataType.Currency)]
        [Display(Name = "Cena za noc")]
        public decimal PricePerNight { get; set; }

        [ValidateNever]
        [Display(Name = "Zdjęcie główne (URL)")]
        public string MainImageUrl { get; set; }

        [Display(Name = "Dostępny w ofercie")]
        public bool IsActive { get; set; } = true;

        [ValidateNever]
        [Display(Name = "Rezerwacje")]
        public ICollection<Reservation> Reservations { get; set; }
    }
}
