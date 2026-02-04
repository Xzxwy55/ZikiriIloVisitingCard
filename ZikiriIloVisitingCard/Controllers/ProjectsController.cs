using Microsoft.AspNetCore.Mvc;

namespace ZikirilloVisitingCard.Controllers
{
    public class ProjectsController : Controller
    {
        // Страница со списком всех проектов
        public IActionResult Index()
        {
            return View();
        }

        // Методы для каждого проекта
        public IActionResult Wresnling()
        {
            ViewData["Title"] = "Wresnling - Спортивный портал";
            return View();
        }

        public IActionResult BootstrapLayout()
        {
            ViewData["Title"] = "Bootstrap Layout - Адаптивная верстка";
            return View();
        }

        public IActionResult LoremIpsum()
        {
            ViewData["Title"] = "LoremIpsum - Генератор текста";
            return View();
        }

        public IActionResult Aviasales()
        {
            ViewData["Title"] = "Aviasales - Поиск авиабилетов";
            return View();
        }

        public IActionResult MathematicalFormulas()
        {
            ViewData["Title"] = "Math Formulas - Математические формулы";
            return View();
        }

        public IActionResult Seasons()
        {
            ViewData["Title"] = "Seasons - Времена года";
            return View();
        }

        public IActionResult Contents()
        {
            ViewData["Title"] = "Contents - Управление контентом";
            return View();
        }

        public IActionResult ContactForm()
        {
            ViewData["Title"] = "Contact Form - Контактная форма";
            return View();
        }
        public IActionResult WhatsInMyFridge()
        {
            ViewData["Title"] = "What's in my fridge";
            return View();
        }
        public IActionResult MenuFooter()
        {
            ViewData["Title"] = "Menu & Footer";
            return View();
        }
    }
}