using System.Net.Http.Headers;

namespace ServiceTemplate
{
    /// <inheritdoc/>
    /// <remarks>
    /// All calls to <see cref="HttpClient"/> should be made through this class."/>
    /// </remarks>
    public class WebRequestManager : IWebRequestManager
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WebRequestManager> _logger;

        /// <summary>
        /// Initializes a new instance of <see cref="WebRequestManager"/>.
        /// </summary>
        public WebRequestManager(HttpClient httpClient, ILogger<WebRequestManager> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc/>
        public HttpClient HttpClient => _httpClient;

        /// <inheritdoc/>
        public async Task<HttpResponseMessage> GetAsync(string requestUri, AuthenticationHeaderValue? authenticationHeader = null, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(requestUri);


            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
            request.Headers.Authorization = authenticationHeader;
            HttpResponseMessage responseMessage = await _httpClient.SendAsync(request, cancellationToken);

            return responseMessage;
        }

        /// <inheritdoc/>
        public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, AuthenticationHeaderValue? authenticationHeader = null, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(requestUri);
            ArgumentNullException.ThrowIfNull(content);

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, requestUri)
            {
                Content = content
            };
            request.Headers.Authorization = authenticationHeader;

            HttpResponseMessage responseMessage = await _httpClient.SendAsync(request, cancellationToken);

            return responseMessage;
        }
    }
}
