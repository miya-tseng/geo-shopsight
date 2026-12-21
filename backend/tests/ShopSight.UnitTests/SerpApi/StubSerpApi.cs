using System.Net;
using System.Web;

namespace ShopSight.UnitTests.SerpApi;

public class StubSerpApi(Dictionary<string, (HttpStatusCode Status, string Body)> responses) : HttpMessageHandler
{
    public List<Uri> Requests { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request.RequestUri!);
        var engine = HttpUtility.ParseQueryString(request.RequestUri!.Query)["engine"]!;
        var (status, body) = responses.TryGetValue(engine, out var response) ? response : (HttpStatusCode.NotFound, "{}");
        return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
    }
}
