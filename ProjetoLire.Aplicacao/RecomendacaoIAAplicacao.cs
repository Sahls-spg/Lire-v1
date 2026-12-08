using System.Text.Json;
using ProjetoLire.Aplicacao.DTO;
using ProjetoLire.Aplicacao.Interfaces;
using ProjetoLire.Dominio.Entidades;
using ProjetoLire.Repositorio.Interfaces;
using ProjetoLire.Services;
using ProjetoLire.Services.Interfaces;

namespace ProjetoLire.Aplicacao
{
    public class RecomendacaoIAAplicacao : IRecomendacaoIAAplicacao
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ILivroRepositorio _livroRepositorio;
        private readonly IGoogleBooksService _googleBooksService;
        private readonly IGroqService _groqService;
        public RecomendacaoIAAplicacao(IUsuarioRepositorio usuarioRepositorio, IGroqService groqService, IGoogleBooksService googleBooksService, ILivroRepositorio livroRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _groqService = groqService;
            _googleBooksService = googleBooksService;
            _livroRepositorio = livroRepositorio;
        }

        public async Task<List<Livro>> GerarRecomendacoesAsync(int usuarioId)
        {
            var usuario = await _usuarioRepositorio.ObterPeloId(usuarioId);

            if (usuario == null)
            {
                throw new Exception("Usuário não encontrado.");
            }

            var recomendacoesGroq = await _groqService.RecomendarLivrosAsync(DateOnly.FromDateTime(usuario.DataNascimento), usuario.Genero, usuario.QuantidadeDeLivrosLidos, usuario.GenerosLiterariosFavorito, TimeOnly.FromTimeSpan(usuario.TempoDiarioPraLer), usuario.DiasDisponiveisParaLer);

            if (recomendacoesGroq == null)
            {
                throw new Exception("Nenhuma recomendação foi gerada.");
            }

            var livrosRecomendados = new List<Livro>();

            List<LivroRecomendado> recomendacoes = JsonSerializer.Deserialize<List<LivroRecomendado>>(recomendacoesGroq, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (recomendacoes == null)
            {
                throw new Exception("Não foi acessar as recomendações da IA.");
            }

            foreach (var recomendacao in recomendacoes)
            {
                if (string.IsNullOrWhiteSpace(recomendacao.Titulo) || string.IsNullOrWhiteSpace(recomendacao.Autor))
                {
                    continue;
                }

                var livroDominio = await _livroRepositorio.ObterPeloTituloEAutor(recomendacao.Titulo, recomendacao.Autor);

                if (livroDominio != null &&
                    !string.IsNullOrWhiteSpace(livroDominio.Sinopse) &&
                    !string.IsNullOrWhiteSpace(livroDominio.ImagemCapa))
                {
                    livrosRecomendados.Add(livroDominio);
                    continue;
                }

                var livrosGoogle = await _googleBooksService.BuscarLivrosAsync(recomendacao.Titulo, recomendacao.Autor);

                if (livrosGoogle == null || livrosGoogle.Count == 0)
                {
                    continue;
                }

                var volumeInfo = livrosGoogle.Select(livro => livro.VolumeInfo).FirstOrDefault(volume =>
                    volume != null &&
                    !string.IsNullOrWhiteSpace(volume.Title) &&
                    !string.IsNullOrWhiteSpace(volume.Description) &&
                    !string.IsNullOrWhiteSpace(volume.ImageLinks?.Thumbnail));

                if (volumeInfo == null)
                {
                    continue;
                }

                var novoLivro = new Livro
                {
                    Titulo = volumeInfo.Title,
                    Autor = string.Join(", ", volumeInfo.Authors ?? new List<string>()),
                    GeneroLiterario = null,
                    QuantidadeDePaginas = volumeInfo.PageCount ?? 0,
                    Sinopse = volumeInfo.Description ?? "",
                    ImagemCapa = volumeInfo.ImageLinks?.Thumbnail ?? ""
                };

                if (livroDominio == null)
                {
                    await _livroRepositorio.Cadastrar(novoLivro);
                }
                else
                {
                    novoLivro.Id = livroDominio.Id;
                }

                livrosRecomendados.Add(novoLivro);
            }

            return livrosRecomendados;
        }
    }
}