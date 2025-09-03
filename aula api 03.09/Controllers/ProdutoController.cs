using aula_api_03._09.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace aula_api_03
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>()
        {
            new Produto { Id = 1, Nome = "NoteBook", Preco = 3500 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 150 }
        };

        // Requisição do tipo GET para listar todos os itens como respota da API
        [HttpGet("ObterTodosOsProdutos")]
        public ActionResult<IEnumerable<Produto>> GetTodos()
        {
            return Ok(produtos);
        }
        [HttpGet("{Id}")]
        public ActionResult<Produto> GetPorId(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
            {
                return NotFound();
            }
            return Ok(produto);
        }
    }
}
