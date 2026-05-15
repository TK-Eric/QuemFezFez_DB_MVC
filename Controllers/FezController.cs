using Microsoft.AspNetCore.Mvc;
using FeitoDosFez.Models;
using FeitoDosFez.Repositories;

namespace FeitoDosFez.Controllers
{
    public class FezController : Controller
    {
        private readonly FezRepository _repository;

        public FezController(FezRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            List<Fez> feitos = _repository.ObterFeitos();
            return View(feitos);
        }

        [HttpGet]
        public IActionResult Cadastro()
        {
            ViewData["Title"] = "Cadastro";
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(Fez f)
        {
            // Garante que vírgula e ponto sejam aceitos como separador decimal
            string esforcoStr = Request.Form["EsforçoEmHoras"].ToString().Replace(".", ",");

            if (decimal.TryParse(esforcoStr, out var esforcoConvertido))
            {
                f.EsforçoEmHoras = esforcoConvertido;
            }

            _repository.Adicionar(f);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Deletar(int id)
        {
            _repository.Remover(id);
            return RedirectToAction("Index");
        }
    }
}
