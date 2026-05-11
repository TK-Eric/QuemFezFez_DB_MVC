using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FeitoDosFez.Models;
using FeitoDosFez.Repositories;

namespace FeitoDosFez.Controllers;


[Route("[controller]")]
public class FezController : Controller
{
        private readonly FezRepository _repository;

    public FezController(FezRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        List <Fez> Fez = _repository.ObterFeitos();
        return View(Fez);
    }
}


