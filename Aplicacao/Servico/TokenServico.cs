using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Modelo.Aplicacao.DTOs.Resposta.Autenticacao;
using Modelo.Dominio.Entidade;
using Modelo.Aplicacao.Interfaces;
using Modelo.Aplicacao.DTOs.Resultado;
using Modelo.Dominio.Interfaces;

namespace Modelo.Aplicacao.Servico
{
    public class TokenServico : ITokenServico
    {
        private readonly IUnidadeDeTrabalho _unitOfWork;
        private readonly IConfiguration _configuracao;
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly ITokenRepositorio _configuracaoTokenRepositorio;

        public TokenServico(IUnidadeDeTrabalho unitOfWork, IConfiguration configuracao, IUsuarioRepositorio usuarioRepositorio, ITokenRepositorio configuracaoTokenRepositorio)
        {
            _unitOfWork = unitOfWork;
            _configuracao = configuracao;
            _configuracaoTokenRepositorio = configuracaoTokenRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
        }

        /// <summary>
        /// Gera um JWT token para o usuário especificado.
        /// </summary>
        /// <param name="usuario">Usuário para o qual gerar o token</param>
        /// <returns>JWT token gerado</returns>
        private string GerarJwtToken(Dominio.Entidade.Usuario usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var chave = Encoding.ASCII.GetBytes(_configuracao["JWT:Secret"] ?? throw new ArgumentNullException("JWT:Secret não configurado"));

            var expiraMinuto = _configuracao.GetValue<int>("JWT:ExpirationInMinutes");
            if (expiraMinuto == 0)
            {
                throw new InvalidOperationException("Configuração 'JWT:ExpirationInMinutes' não encontrada no appsettings.json");
            }

            var tokenDecriptacao = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Email, usuario?.NomEmail ?? string.Empty),
                    new Claim(ClaimTypes.NameIdentifier, usuario?.NomUsuario ?? string.Empty),
                    new Claim("scope", "api"),
                    new Claim("nome", usuario?.NomUsuario ?? string.Empty),
                    new Claim("telefone", usuario?.CodTelefone ?? string.Empty),
                    new Claim("codCliente", usuario?.CodCliente.ToString() ?? string.Empty),
                    new Claim("codUsuario", usuario?.CodUsuario.ToString() ?? string.Empty)
                }),
                Expires = DateTime.UtcNow.AddMinutes(expiraMinuto),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(chave),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var tokenAcesso = tokenHandler.CreateToken(tokenDecriptacao);
            return tokenHandler.WriteToken(tokenAcesso);
        }

        private string GerarTokenAtualizacao()
        {
            var numeroRadomico = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(numeroRadomico);
            return Convert.ToBase64String(numeroRadomico);
        }

        public (bool sucesso, string mensagem, AutenticacaoResposta? resultado) Autenticar(Login login)
        {
            _unitOfWork.IniciarTansacao();
            try
            {
                login.Validar();

                var usuarios = _usuarioRepositorio.ListarUsuario(login);

                var usuario = usuarios.Where(x => x?.CodCliente != null).FirstOrDefault();

                usuario?.Validar();

                var tokenAtualizacao = GerarTokenAtualizacao();

                var tokenExistente = _configuracaoTokenRepositorio.Listar(new ConfiguracaoToken { CodUsuario = usuario.CodUsuario, VlrRefreshToken = tokenAtualizacao });

                var refreshTokenExpirationInDays = _configuracao.GetValue<int>("JWT:RefreshTokenExpirationInDays");
                if (refreshTokenExpirationInDays == 0)
                {
                    _unitOfWork.Reverter();
                    return (false, "Configuração 'JWT:RefreshTokenExpirationInDays' não encontrada", null);
                }

                var configuracaoToken = new ConfiguracaoToken
                {
                    CodUsuario = usuario.CodUsuario,
                    VlrRefreshToken = tokenAtualizacao,
                    DatExpiraRefreshToken = DateTime.UtcNow.AddDays(refreshTokenExpirationInDays)
                };

                if (tokenExistente.Count() > 0)
                {
                    configuracaoToken.CodConfTokenApiCadastro = tokenExistente?.FirstOrDefault()?.CodConfTokenApiCadastro ?? null;
                    _configuracaoTokenRepositorio.Editar(configuracaoToken);
                }
                else
                {
                    _configuracaoTokenRepositorio.Cadastrar(configuracaoToken);
                }

                _unitOfWork.ConfirmarTransacao();

                var tempoExpiraSegundos = _configuracao.GetValue<int>("JWT:OAuthExpirationInSeconds");
                if (tempoExpiraSegundos == 0)
                    return (false, "Configuração 'JWT:OAuthExpirationInSeconds' não encontrada", null);

                var autenticacaoResposta = new AutenticacaoResposta
                {
                    access_token = GerarJwtToken(usuario),
                    refresh_token = tokenAtualizacao,
                    token_type = "Bearer",
                    expires_in = tempoExpiraSegundos,
                    scope = "api",
                    usuarioInfo = new DTOs.Resultado.Usuario
                    {
                        NomUsuario = usuario.NomUsuario,
                        NomEmail = usuario.NomEmail
                    }
                };

                return (true, "Autenticação realizada com sucesso", autenticacaoResposta);
            }
            catch (Exception execao)
            {
                _unitOfWork.Reverter();
                return (false, $"Erro interno na autenticação: {execao.Message}", null);
            }
        }

        public (bool sucesso, string mensagem, AutenticacaoResposta? resultado) AtualizarToken(string tokenAtualizacao)
        {
            _unitOfWork.IniciarTansacao();

            try
            {
                if (string.IsNullOrEmpty(tokenAtualizacao))
                    return (false, "Refresh token é obrigatório", null);

                var configuracaoToken = _configuracaoTokenRepositorio.ConsultarPorTokenAtualizado(tokenAtualizacao);

                if (configuracaoToken == null || configuracaoToken?.CodUsuario == null)
                {
                    _unitOfWork.Reverter();
                    return (false, "Refresh token inválido ou expirado", null);
                }

                if (configuracaoToken.DatExpiraRefreshToken <= DateTime.UtcNow)
                {
                    _configuracaoTokenRepositorio.Excluir(configuracaoToken);
                    _unitOfWork.ConfirmarTransacao();
                    return (false, "Refresh token inválido ou expirado. Faça a autenticação no endpoint: /api/Auth/Token com Usuário e Senha.", null);
                }

                var newAccessToken = GerarJwtToken(configuracaoToken.Usuario);

                _unitOfWork.ConfirmarTransacao();

                var tempoSegundosExpiraTokenAtualizacao = _configuracao.GetValue<int>("JWT:OAuthExpirationInSeconds");
                if (tempoSegundosExpiraTokenAtualizacao == 0)
                    return (false, "Configuração 'JWT:OAuthExpirationInSeconds' não encontrada", null);

                var autenticacaoResposta = new AutenticacaoResposta
                {
                    access_token = newAccessToken,
                    refresh_token = tokenAtualizacao,
                    token_type = "Bearer",
                    expires_in = tempoSegundosExpiraTokenAtualizacao,
                    scope = "api"
                };

                return (true, "Token atualizado com sucesso", autenticacaoResposta);

            }
            catch (Exception execao)
            {
                return (false, $"Erro interno na atualização do token: {execao.Message}", null);
            }
        }
    }
}