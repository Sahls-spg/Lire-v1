using System.Text;
using System.Text.Json;
using ProjetoLire.Dominio.Enumeradores;
using ProjetoLire.Services.Interfaces;

namespace ProjetoLire.Services
{
    public class GroqService : IGroqService
    {
        private const string ChaveApiGroq = "";
        private readonly HttpClient _httpClient;

        public GroqService(HttpClient httpClient)
        {
            _httpClient = httpClient;

            if (!string.IsNullOrWhiteSpace(ChaveApiGroq))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ChaveApiGroq);
            }
        }
        string url = "https://api.groq.com/openai/v1/chat/completions";

        public async Task<string?> RecomendarLivrosAsync(DateOnly dataNascimento, Genero genero, int quantidadeLivrosLidos, List<GeneroLiterario> generosFavoritos, TimeOnly tempoDisponivel, int diasDisponiveis)
        {
            var dataDeHoje = DateOnly.FromDateTime(DateTime.Today);

            int idade = dataDeHoje.Year - dataNascimento.Year;

            if (dataNascimento > dataDeHoje.AddYears(-idade))
            {
                idade--;
            }

            var prompt = $"""
                        Você é um especialista em recomendações literárias personalizadas e hábitos de leitura.
                        Analise cuidadosamente o perfil abaixo antes de selecionar os livros.

                        PERFIL DO LEITOR:
                        Idade: {idade}
                        Quantidade de livros lidos: {quantidadeLivrosLidos}
                        Gêneros favoritos: {string.Join(", ", generosFavoritos)}
                        Tempo diário para leitura: {tempoDisponivel}
                        Dias disponíveis para leitura: {diasDisponiveis}

                        SELEÇÃO DOS LIVROS:
                        - Escolha exatamente três obras diferentes, compatíveis com os gêneros favoritos, a experiência e o tempo de leitura do usuário.
                        - Para quem leu menos de 20 livros, priorize obras acessíveis e mais curtas. A partir de 20, considere também obras mais elaboradas.
                        - Recomende obras reais com edição publicada em português. Use o título oficial dessa edição e o nome do autor como aparecem no catálogo.
                        - Escreva apenas o título e o autor, sem edição, editora, ISBN ou observações. Prefira obras com título e autoria fáceis de localizar.
                        - Considere edições, traduções e variações do mesmo título como a mesma obra. Se encontrar uma repetição ou tiver dúvida sobre a existência de uma obra, substitua esse item por outra obra real e mantenha o total de três.

                        FORMATO DA RESPOSTA:
                        - Retorne somente um array JSON na raiz, com exatamente três objetos.
                        - Cada objeto deve conter somente os campos "titulo" e "autor", ambos preenchidos com texto.
                        - Prefira edições com capa e sinopse em catálogos. Se tiver dúvida sobre a edição, escolha outra obra.
                        - Antes de responder, confira o total de três itens e confirme que são três obras distintas.
                        - Não inclua Markdown, explicações ou texto fora do JSON.
                    """;

            if (string.IsNullOrWhiteSpace(_httpClient.DefaultRequestHeaders.Authorization?.Parameter))
            {
                throw new InvalidOperationException("A chave da Groq não está configurada.");
            }

            var payload = new
            {
                model = "openai/gpt-oss-120b",
                messages = new[]
                {
                    new { role = "system", content = prompt },
                }
            };

            string json = JsonSerializer.Serialize(payload);

            var conteudo = new StringContent(json, Encoding.UTF8, "application/json");


            HttpResponseMessage resposta = await _httpClient.PostAsync(url, conteudo);

            string resultado = await resposta.Content.ReadAsStringAsync();

            if (!resposta.IsSuccessStatusCode)
            {
                throw new Exception($"Erro na Groq: {resposta.StatusCode} - {resultado}");
            }

            using (JsonDocument doc = JsonDocument.Parse(resultado))
            {
                var raiz = doc.RootElement;

                var mensagem = raiz.GetProperty("choices")[0]
                                   .GetProperty("message")
                                   .GetProperty("content")
                                   .GetString();

                return mensagem;
            }
        }
    }
}
