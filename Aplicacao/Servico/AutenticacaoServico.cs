using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Modelo.Dominio.Entidade;
using Modelo.Aplicacao.DTOs.Resposta.Autenticacao;
using Modelo.Aplicacao.Interfaces;
using Modelo.Dominio.Interfaces;

namespace Modelo.Aplicacao.Servico
{
    /// <summary>
    /// Serviço genérico para autenticação usando o padrão Unit of Work genérico.
    /// </summary>
    
    
    
    
    public class AutenticacaoServico : IAutenticacaoServico
    {
        private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
        private readonly IConfiguration _configuracao;
        private readonly ITokenRepositorio _tokenRepositorio;
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public AutenticacaoServico(IUnidadeDeTrabalho unidadeDeTrabalho, IConfiguration configuracao, ITokenRepositorio tokenRepositorio, IUsuarioRepositorio usuarioRepositorio)
        {
            _unidadeDeTrabalho = unidadeDeTrabalho;
            _configuracao = configuracao;
            _tokenRepositorio = tokenRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
        }


        private string GerarJwtToken(Usuario usuario)
        {

            var manipuladorDeToken = new JwtSecurityTokenHandler();
            var chaveSecreta = Encoding.ASCII.GetBytes(_configuracao["JWT:Secret"] ?? throw new ArgumentNullException("JWT:Secret não configurado"));

            var expiraMinuto = _configuracao.GetValue<int>("JWT:ExpirationInMinutes");
            if (expiraMinuto == 0)
            {
                throw new InvalidOperationException("Configuração 'JWT:ExpirationInMinutes' não encontrada no appsettings.json");
            }

            var descritorDoToken = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Email, usuario?.NomEmail ?? string.Empty),
                    new Claim(ClaimTypes.NameIdentifier, usuario?.NomUsuario ?? string.Empty),
                    new Claim("name", usuario?.NomUsuario ?? string.Empty),
                    new Claim("phone", usuario?.CodTelefone ?? string.Empty),
                    new Claim("codCliente", usuario?.CodCliente.ToString() ?? string.Empty),
                    new Claim("codUsuario", usuario?.CodUsuario.ToString() ?? string.Empty)
                }),
                Expires = DateTime.UtcNow.AddMinutes(expiraMinuto),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(chaveSecreta),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var tokenAcesso = manipuladorDeToken.CreateToken(descritorDoToken);
            return manipuladorDeToken.WriteToken(tokenAcesso);
        }

        private string GerarTokenAtualizado()
        {
            try
            {
                var numeroRandomico = new byte[32];
                using var rng = RandomNumberGenerator.Create();
                rng.GetBytes(numeroRandomico);
                return Convert.ToBase64String(numeroRandomico);
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public (bool sucesso, string mensagem, AutenticacaoRespostaDto resultado) Autenticar(Login login)
        {
            _unidadeDeTrabalho.IniciarTansacao();

            try
            {
                login.Validar();

                var usuarios = _usuarioRepositorio.ListarPorLogin(login);

                //Regra interna da procedure da global5. Desconsiderar/alterar.
                var usuario = usuarios.Where(x => x?.CodCliente != null).First();

                usuario.Validar();

                var tokenAtualizado = GerarTokenAtualizado();

                var usuarioTokenExiste = _tokenRepositorio.ConsultarPorUsuario(usuario.CodUsuario);

                if (_configuracao.GetValue<int>("JWT:RefreshTokenExpirationInDays") == 0)
                {
                    _unidadeDeTrabalho.Reverter();
                    return (false, "Configuração 'JWT:RefreshTokenExpirationInDays' não encontrada", new AutenticacaoRespostaDto { });
                }

                var configuracaoToken = new ConfiguracaoToken
                {
                    CodUsuario = usuario.CodUsuario,
                    VlrRefreshToken = tokenAtualizado,
                    DatExpiraRefreshToken = DateTime.UtcNow.AddDays(_configuracao.GetValue<int>("JWT:RefreshTokenExpirationInDays"))
                };

                if (usuarioTokenExiste.CodConfTokenApiCadastro > 0)
                {
                    configuracaoToken.CodConfTokenApiCadastro = usuarioTokenExiste.CodConfTokenApiCadastro;
                    _tokenRepositorio.Editar(configuracaoToken);
                }
                else
                    _tokenRepositorio.Cadastrar(configuracaoToken);

                _unidadeDeTrabalho.ConfirmarTransacao();

                if (_configuracao.GetValue<int>("JWT:OAuthExpirationInSeconds") == 0)
                    return (false, "Configuração 'JWT:OAuthExpirationInSeconds' não encontrada", new AutenticacaoRespostaDto { });

                var autenticacaoResposta = new AutenticacaoRespostaDto
                {
                    access_token = GerarJwtToken(usuario),
                    refresh_token = tokenAtualizado,
                    token_type = "Bearer",
                    expires_in = _configuracao.GetValue<int>("JWT:OAuthExpirationInSeconds"),
                    scope = "api",
                    usuarioInfo = new DTOs.Resultado.UsuarioDto
                    {
                        NomUsuario = usuario?.NomUsuario ?? string.Empty,
                        NomEmail = usuario?.NomEmail ?? string.Empty
                    }
                };

                return (true, "Autenticação realizada com sucesso", autenticacaoResposta);
            }
            catch (Exception excecao)
            {
                _unidadeDeTrabalho.Reverter();
                return (false, $"Erro interno na autenticação - {excecao.Message}", new AutenticacaoRespostaDto { });
            }
        }


        public (bool sucesso, string mensagem, AutenticacaoRespostaDto resultado) AtualizarToken(ConfiguracaoToken configuracaoToken)
        {
            _unidadeDeTrabalho.IniciarTansacao();

            try
            {
                configuracaoToken.ValidaRefreshToken();

                configuracaoToken = _tokenRepositorio.ConsultarPorRefreshToken(configuracaoToken?.VlrRefreshToken ?? string.Empty);

                configuracaoToken.ValidaAutenticacao(configuracaoToken);

                if (configuracaoToken.ValidaSeExpirou())
                {
                    _tokenRepositorio.Excluir(configuracaoToken);
                    _unidadeDeTrabalho.ConfirmarTransacao();
                    return (false, "Refresh token expirado. Realize novamente a autenticação com Login/Senha no endpoint /api/Autenticar/Token", new AutenticacaoRespostaDto { });
                }

                var novoTokenJwt = GerarJwtToken(configuracaoToken?.Usuario ?? new Dominio.Entidade.Usuario { });

                _unidadeDeTrabalho.ConfirmarTransacao();

                var tempoExpiraAutenticacao = _configuracao.GetValue<int>("JWT:OAuthExpirationInSeconds");
                if (tempoExpiraAutenticacao == 0)
                    return (false, "Configuração 'JWT:OAuthExpirationInSeconds' não encontrada", new AutenticacaoRespostaDto { });

                var autenticacaoResposta = new AutenticacaoRespostaDto
                {
                    access_token = novoTokenJwt,
                    refresh_token = configuracaoToken?.VlrRefreshToken,
                    token_type = "Bearer",
                    expires_in = tempoExpiraAutenticacao,
                    scope = "api"
                };

                return (true, "Token atualizado com sucesso", autenticacaoResposta);
            }
            catch (Exception excecao)
            {
                _unidadeDeTrabalho.Reverter();
                return (false, $"Erro interno na atualização do token: {excecao.Message}", new AutenticacaoRespostaDto { });
            }
        }


    }
}
