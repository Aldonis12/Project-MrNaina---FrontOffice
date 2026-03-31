namespace FrontOffice.Mvc.Models
{
    public class ReservationCreateDto
    {
        public int EventId { get; set; }
        public string Nom { get; set; } = "";
        public string Email { get; set; } = "";
        public string Contact { get; set; } = "";
        public int NombrePlace { get; set; }
    }

}
