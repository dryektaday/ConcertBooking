using System.ComponentModel.DataAnnotations;

namespace ConcertBooking.Web.ViewModels
{
    public class CreateVenueViewModelcs
    {
        public required string Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public int SeatCapacity { get; set; }
    }
}
