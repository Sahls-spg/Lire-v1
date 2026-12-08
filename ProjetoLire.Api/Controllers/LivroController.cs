using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoLire.Aplicacao.DTO;
using ProjetoLire.Aplicacao.Interfaces;

namespace ProjetoLire.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
  
    public class LivroController : ControllerBase
    {
        private readonly ILivroAplicacao _livroAplicacao;

        public LivroController(ILivroAplicacao livroAplicacao)
        {
            _livroAplicacao = livroAplicacao;
        }

        [HttpPost]
        [Route("Cadastrar")]
        public async Task<ActionResult> Cadastrar([FromBody] LivroCriar livro)
        {
            try
            {
                await _livroAplicacao.CadastrarAsync(livro);
                return Created();
            }
            catch (Exception excecao)
            {
                return BadRequest(excecao.Message);
            }
        }

        [HttpPut]
        [Route("Atualizar")]
        public async Task<ActionResult> Atualizar([FromBody] LivroAtualizar livro)
        {
            try
            {
                await _livroAplicacao.AtualizarAsync(livro);
                return Ok();
            }
            catch (Exception excecao)
            {
                return BadRequest(excecao.Message);
            }
        }

        [HttpDelete]
        [Route("Deletar/{usuarioId}")]
        public async Task<ActionResult> Deletar([FromBody] int livroId)
        {
            try
            {
                await _livroAplicacao.DeletarAsync(livroId);
                return Ok();
            }
            catch (Exception excecao)
            {
                return BadRequest(excecao.Message);
            }
        }

        [HttpGet]
        [Route("ObterPeloId/{livroId}")]
        public async Task<ActionResult> ObterPeloId([FromRoute] int livroId)
        {
            try
            {
                var livroDominio = await _livroAplicacao.ObterPeloIdAsync(livroId);
                return Ok(livroDominio);
            }
            catch (Exception excecao)
            {
                return BadRequest(excecao.Message);
            }
        }

        [HttpGet]
        [Route("Listar")]
        public async Task<ActionResult> Listar()
        {
            try
            {
                var livrosDominio = await _livroAplicacao.ListarAsync();
                return Ok(livrosDominio);
            }
            catch (Exception excecao)
            {
                return BadRequest(excecao.Message);
            }
        }

        /*
        [HttpGet]
        [Route("BuscarLivrosGoogle")]
        public async Task<IActionResult> BuscarLivrosGoogle([FromQuery] string titulo, string autor)
        {
            try
            {
                var livros = await _livroAplicacao.BuscarLivrosGoogleAsync(titulo, autor);
                return Ok(livros);
            }
            catch (Exception excecao)
            {
                return BadRequest(excecao.Message);
            }
        }
        */
    }
}