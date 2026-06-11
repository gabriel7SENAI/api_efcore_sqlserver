using aula_11_06.Context;
using aula_11_06.Models;
using Microsoft.AspNetCore.Mvc;

namespace aula_11_06.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContatoController : ControllerBase
{
    private readonly AgendaContext _context;
    public ContatoController(AgendaContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Adicionar(Contato novoContato)
    {
        _context.Contatos.Add(novoContato);

        _context.SaveChanges();

        return CreatedAtAction(
            nameof(BuscarPorId),
            new { id = novoContato.Id },
            novoContato
        );
    }

    [HttpGet]
    public IActionResult BuscarTodos()
    {
        return Ok(_context.Contatos.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult BuscarPorId(int id)
    {
        var contato = _context.Contatos.Find(id);

        if (contato == null)
            return NotFound();

        return Ok(contato);
    }

    [HttpGet("ObterPorNome/{nome}")]
    public IActionResult BuscarPorNome(string nome)
    {
        var contato = _context.Contatos.Where(c => c.Nome.Contains(nome));

        return Ok(contato);
    }

    [HttpPut("{id}")]
    public IActionResult AtualizarContato(int id, Contato contatoAtualizado)
    {
        var contato = _context.Contatos.Find(id);

        if (contato == null)
            return NotFound();

        contato.Nome = contatoAtualizado.Nome;
        contato.Telefone = contatoAtualizado.Telefone;
        contato.Ativo = contatoAtualizado.Ativo;

        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete]
    public IActionResult ExcluirTodos()
    {
        var contatos = _context.Contatos.ToList();

        _context.Contatos.RemoveRange(contatos);

        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult ExcluirPorId(int id)
    {
        var contato = _context.Contatos.Find(id);

        if (contato == null)
            return NotFound();

        _context.Contatos.Remove(contato);
        _context.SaveChanges();

        return NoContent();
    }
}
