namespace FrontOffice.Mvc.Models
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public required int EventId { get; set; }
        public required string Nom { get; set; } = "";
        public required string Email { get; set; } = "";
        public required string Contact { get; set; } = "";
        public required int NombrePlace { get; set; }
    }
}
