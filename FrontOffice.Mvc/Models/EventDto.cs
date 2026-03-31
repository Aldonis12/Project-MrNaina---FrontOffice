namespace FrontOffice.Mvc.Models
{
    public class EventDto
    {
        public int Id { get; set; }
        public string Titre { get; set; } = "";
        public DateTime Date { get; set; }
        public int Place { get; set; }
        public string Lieu { get; set; } = "";
        public int PlaceDisponible { get; set; }

    }

}
