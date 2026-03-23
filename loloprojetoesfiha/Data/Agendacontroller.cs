// CORRETO
using loloprojetoesfiha.Data;
using loloprojetoesfiha.Models;
using Microsoft.AspNetCore.Mvc;

namespace loloprojetoesfiha.Controllers  // <- namespace correto
{
    public class AgendaController : Controller
    {
        private readonly AppDbContext _db;

        public AgendaController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            IEnumerable<Agenda> listaDoBanco = _db.Agendas.ToList();
            return View(listaDoBanco);
        }

        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(Agenda objetoAgenda)
        {
            if (ModelState.IsValid)
            {
                _db.Agendas.Add(objetoAgenda); // <- Agendas
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(objetoAgenda);
        }
    }
}