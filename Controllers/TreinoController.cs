using Microsoft.AspNetCore.Mvc;
using AcademiaApi;
namespace AcademiaApi.Controllers;

[ApiController]
[Route("api/treino")]
public class TreinoController : ControllerBase {

    private static List<Exercicio> ListaDeTreino = new();
    [HttpPost]
    public IActionResult AdicionarExercicio([FromBody] Exercicio Novo) 
    {
        ListaDeTreino.Add(Novo);
        return Ok("Exercicio adicionado com sucesso");
    }
    
    [HttpGet]
    public IActionResult ListarFicha()    
    {
        return Ok(ListaDeTreino);
    }
}