namespace SystemRezerwacji.Models
{
    public enum UnitType
    {
        Room,    // Pokój
        Cottage  // Domek
    }

    public enum ReservationStatus
    {
        Pending,   // Oczekująca
        Confirmed, // Zatwierdzona
        Cancelled  // Anulowana
    }
}
