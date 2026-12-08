using ProjetoLire.Aplicacao.DTO;
using ProjetoLire.Aplicacao.Interfaces;
using ProjetoLire.Aplicacao.JWT;
using ProjetoLire.Repositorio.Interfaces;

namespace ProjetoLire.Aplicacao
{
    public class LoginAplicacao : ILoginAplicacao
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly TokenService _tokenservice;

        public LoginAplicacao(IUsuarioRepositorio usuarioRepositorio, TokenService tokenService)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _tokenservice = tokenService;
        }

        public async Task<LoginResposta> LoginAsync(LoginRequisicao loginRequisicao)
        {
            var usuario = await _usuarioRepositorio.ObterPeloEmail(loginRequisicao.Email);

            if (usuario == null || usuario.Senha != loginRequisicao.Senha)
            {
                return null;
            }

            var tokenGerado = _tokenservice.GerarToken(usuario);

            var token = new LoginResposta()
            {
                Token = tokenGerado
            };

            return token;
        }
    }
}