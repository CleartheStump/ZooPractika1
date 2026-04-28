using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZooProject.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        public string TicketType { get; set; }

        [Display(Name = "Цена")]
        public decimal Price { get; set; }

        [Display(Name = "Количество взрослых")]
        [Range(0, 100, ErrorMessage = "Количество должно быть от 0 до 100")]
        public int AdultCount { get; set; }

        [Display(Name = "Количество детей")]
        [Range(0, 100, ErrorMessage = "Количество должно быть от 0 до 100")]
        public int ChildCount { get; set; }

        [Display(Name = "Дата экскурсии")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Выберите дату")]
        public DateTime ExcursionDate { get; set; }

        [Display(Name = "Ваше имя")]
        [Required(ErrorMessage = "Введите ваше имя")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 200 символов")]
        public string VisitorName { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        public string VisitorEmail { get; set; }

        [Display(Name = "Телефон")]
        [Required(ErrorMessage = "Введите номер телефона")]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        public string VisitorPhone { get; set; }

        public decimal TotalPrice { get; set; }

        [Display(Name = "Номер карты")]
        [Required(ErrorMessage = "Введите номер карты")]
        public string CardNumber { get; set; }

        [Display(Name = "Срок действия")]
        [Required(ErrorMessage = "Введите срок действия")]
        public string CardExpiry { get; set; }

        [Display(Name = "CVV код")]
        [Required(ErrorMessage = "Введите CVV код")]
        public string CardCvv { get; set; }
    }
}