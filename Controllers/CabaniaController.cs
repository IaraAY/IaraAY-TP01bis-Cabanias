using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP01bis.Models;

namespace TP01bis.Controllers;

public class CabaniaController : Controller{
    public IActionResult Detalle(int idCabania)
        {
            Complejo complejo = new Complejo();
            Cabania cabania = complejo.ListaCabaniass()[idCabania];
            ViewBag.Cabania = cabania;
            return View();
        }
}