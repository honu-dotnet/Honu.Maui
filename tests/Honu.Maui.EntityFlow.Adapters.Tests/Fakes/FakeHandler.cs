using System.Net;
using System.Text;

namespace Honu.Maui.Tests;

/// <summary>
/// Answers OData requests from a delegate.
/// </summary>
internal sealed class FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
{
    public Func<HttpRequestMessage, HttpResponseMessage> Respond { get; set; } = respond;

    /// <summary>
    /// Number of requests received.
    /// </summary>
    public int Requests { get; private set; }

    /// <summary>
    /// When set, requests never answer (a service that accepts connections but does not respond).
    /// </summary>
    public bool Hang { get; set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests++;
        if (Hang)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }

        return Respond(request);
    }

    public static HttpResponseMessage Json(string json, HttpStatusCode status = HttpStatusCode.OK)
        => new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
}
