using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZooProject.Models;

namespace ZooProject.Controllers
{
    public class TicketsController : Controller
    {
        private readonly ZooDbContext _context;

        public TicketsController(ZooDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Buy()
        {
            var model = new Ticket
            {
                ExcursionDate = DateTime.Now.AddDays(1),
                AdultCount = 0,
                ChildCount = 0
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Buy(Ticket ticket)
        {
            ModelState.Remove("Price");
            ModelState.Remove("TicketType");
            ModelState.Remove("TotalPrice");
            ModelState.Remove("Id");

            // Валидация
            if (ticket.AdultCount == 0 && ticket.ChildCount == 0)
            {
                ModelState.AddModelError("", "Выберите хотя бы один билет");
                return View(ticket);
            }

            if (ticket.ExcursionDate.Date < DateTime.Now.Date)
            {
                ModelState.AddModelError("ExcursionDate", "Дата экскурсии не может быть в прошлом");
                return View(ticket);
            }

            // Валидация карты
            if (string.IsNullOrWhiteSpace(ticket.CardNumber) || ticket.CardNumber.Replace(" ", "").Length != 16)
            {
                ModelState.AddModelError("CardNumber", "Номер карты должен содержать 16 цифр");
            }

            if (string.IsNullOrWhiteSpace(ticket.CardCvv) || ticket.CardCvv.Length != 3)
            {
                ModelState.AddModelError("CardCvv", "CVV код должен содержать 3 цифры");
            }

            if (!ModelState.IsValid)
            {
                return View(ticket);
            }

            try
            {
                ticket.TotalPrice = (ticket.AdultCount * 500) + (ticket.ChildCount * 250);
                ticket.TicketType = "Стандартная экскурсия";

                if (!string.IsNullOrEmpty(ticket.CardNumber))
                {
                    ticket.CardNumber = ticket.CardNumber.Replace(" ", "");
                }

                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Билет успешно приобретен! Общая стоимость: {ticket.TotalPrice} ₽. Номер брони: #{ticket.Id}";
                return RedirectToAction("Success");
            }
            catch (DbUpdateException dbEx)
            {
                var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                ModelState.AddModelError("", $"Ошибка базы данных: {innerMessage}");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Ошибка: {ex.Message}");
            }

            return View(ticket);
        }

        public IActionResult Success()
        {
            if (TempData["SuccessMessage"] == null)
            {
                return RedirectToAction("Buy");
            }
            return View();
        }

        public async Task<IActionResult> AdminBookings()
        {
            var bookings = await _context.Tickets
                .OrderByDescending(t => t.ExcursionDate)
                .ToListAsync();
            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket != null)
            {
                _context.Tickets.Remove(ticket);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Бронирование #{id} удалено";
            }
            return RedirectToAction("AdminBookings");
        }
    }
}