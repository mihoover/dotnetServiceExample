using System.Net.Http.Headers;

namespace ServiceTemplate
{
    /// <summary>
    /// Manager for making web requests.
    /// </summary>
    public interface IWebRequestManager
    {
        /// <summary>
        /// Gets the <see cref="HttpClient"/> instance used for making web requests.
        /// </summary>
        HttpClient HttpClient { get; }

        /// <summary>
        /// Sends a GET request to the specified URI.
        /// </summary>
        Task<HttpResponseMessage> GetAsync(string requestUri, AuthenticationHeaderValue? authenticationHeader = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Sends a POST request to the specified URI with the provided content.
        /// </summary>
        Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, AuthenticationHeaderValue? authenticationHeader = null, CancellationToken cancellationToken = default);
    }
}