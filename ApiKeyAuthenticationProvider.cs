using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;

namespace KiotaDemo
{
    public class ApiKeyAuthenticationProvider : IAuthenticationProvider
    {
        private readonly string _apiKey;
        private readonly string _parameterName;

        public ApiKeyAuthenticationProvider(string apiKey, string parameterName = "appid")
        {
            _apiKey = apiKey;
            _parameterName = parameterName;
        }

        public Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object>? additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
        {
            request.QueryParameters[_parameterName] = _apiKey;
            return Task.CompletedTask;
        }

        public string? GetAuthorizationToken(Uri uri, Dictionary<string, object>? additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
        {
            return null; // Not used for query parameter authentication
        }
    }
}