using Microsoft.AspNetCore.Http;

namespace Modelo.Aplicacao.Utilitario.Helpers
{
    public interface IIpHelper
    {
        string? ObterIpCliente();
    }

    public class IpHelper : IIpHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IpHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? ObterIpCliente()
        {
            var context = _httpContextAccessor.HttpContext;

            if (context == null) return null;

            var ip = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(ip))
            {
                ip = context.Connection.RemoteIpAddress?.MapToIPv4().ToString();
            }

            return ip;
        }
    }
}