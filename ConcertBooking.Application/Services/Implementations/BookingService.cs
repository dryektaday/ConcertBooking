using ConcertBooking.Application.Common;
using ConcertBooking.Application.Services.Interfaces;
using ConcertBooking.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConcertBooking.Application.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddBooking(Booking booking)
        {
            ArgumentNullException.ThrowIfNull(booking);
            await _unitOfWork.BookingRepository.AddAsync(booking);
        }

        public IEnumerable<Booking> GetAllBooking(int concertId)
        {
            //WHERE ConcertId = @concertId
            //برای هر Booking، Ticketهای مربوط به آن را هم بارگذاری کن.
            //            SELECT*
            //FROM Bookings b
            //LEFT JOIN Tickets t ON b.Id = t.BookingId
            //LEFT JOIN Concerts c ON b.ConcertId = c.Id
            //LEFT JOIN AspNetUsers u ON b.ApplicationUserId = u.Id
            //WHERE b.ConcertId = @concertId

//            این متد:

//Bookingهای یک کنسرت خاص را پیدا می‌کند
//Ticketهای آن Booking را می‌آورد
//اطلاعات Concert را می‌آورد
//اطلاعات User را می‌آورد
//همه را به صورت IEnumerable<Booking> برمی‌گرداند
            var bookings =_unitOfWork.BookingRepository.GetAll(filter:x=>x.ConcertId==concertId,
                include:b=>b.Include(a=>a.Tickets).Include(c=>c.Concert).Include(u=>u.ApplicationUser));
            return bookings;
        }
    }
}
