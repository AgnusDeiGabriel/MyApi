using Microsoft.AspNetCore.Mvc;
using MyApi.Models;

[ApiController]
[Route("Kliyan")]
public class KliyanController : ControllerBase
{
    private static List<Kliyan> Kliyans = new List<Kliyan>
    {
        new Kliyan {Id = 24340000, Nom = "Agnus Dei Louis", Birth = "10/21/2002", Phone = "(509 3773-7626)"},
        new Kliyan {Id = 54730000, Nom = "Keno Lee", Birth = "12/03/2008", Phone = "(509 4368-9539)"}
    };
    [HttpGet]
    public ActionResult<List<Kliyan>> GetAll()
    {
        return Kliyans;
    }
    [HttpGet("{id}")]
    public ActionResult<Kliyan> GetById(int id)
    {
        var kliyan = Kliyans.FirstOrDefault(k => k.Id == id);
        if (kliyan == null)
            return NotFound("Kliyan sa pa la");
        return kliyan;
    }
    [HttpPost]
    public ActionResult AddKliyan(Kliyan newKliyan)
    {
        newKliyan.Id = Kliyans.Max(k => k.Id) + 1;
        Kliyans.Add(newKliyan);
        return Ok($"Kliiyan {newKliyan.Nom} ajoute");
    }
}