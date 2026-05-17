using ConcertBooking.Application.Services.Interfaces;

using ConcertBooking.Domain.Models;
using ConcertBooking.Web.ViewModels;


using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.Web.Controllers
{
    public class VenuesController : Controller
    {
        private IVenueService _venueService;

        public VenuesController(IVenueService venueService)
        {
            _venueService = venueService;
        }

        public IActionResult Index()
        {
            List<VenueViewModelcs>  vm=new List<VenueViewModelcs>();
            var venues=_venueService.GetAllVenuesAsync();
            foreach (var item in venues)
            {
                vm.Add(new VenueViewModelcs { Id = item.Id, Name = item.Name, Address = item.Address, SeatCapacity = item.SeatCapacity });
            }
            return View(vm);
        }

        [HttpGet]
         public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateVenueViewModelcs vm) 
        {
            Venue venue = new()
            { Name = vm.Name, Address = vm.Address, SeatCapacity = vm.SeatCapacity };
            _venueService.SaveVenue(venue);

             return RedirectToAction("Index");  
        
        }
        [HttpGet]
         public IActionResult Edit(int id)
        {
            var venue=_venueService.GetVenue(id);
            var vm=new VenueViewModelcs
            { Id=venue.Id, Address=venue.Address, Name=venue.Name, SeatCapacity=venue.SeatCapacity };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(VenueViewModelcs vm) 
        {
            var venue=_venueService.GetVenue(vm.Id);
            _venueService.UpdateVenue(venue);

             return RedirectToAction("Index");  
        
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var venue = _venueService.GetVenue(id);
            _venueService.DeleteVenue(venue);
            return RedirectToAction("Index");
        }
    }
}
