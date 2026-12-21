using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;

namespace Codezerg.FluentHtml;

/// <summary>An ASP.NET Core result that renders a node as <c>text/html</c>.</summary>
public sealed class HtmlResult : IResult, IStatusCodeHttpResult, IContentTypeHttpResult
{
    public HtmlResult(Node node, int statusCode = StatusCodes.Status200OK)
    {
        Node = node;
        StatusCode = statusCode;
    }

    public Node Node { get; }

    public int StatusCode { get; }

    int? IStatusCodeHttpResult.StatusCode => StatusCode;

    public string ContentType => "text/html; charset=utf-8";

    public Task ExecuteAsync(HttpContext httpContext)
    {
        httpContext.Response.StatusCode = StatusCode;
        httpContext.Response.ContentType = ContentType;
        return httpContext.Response.WriteAsync(Node?.Render() ?? string.Empty, httpContext.RequestAborted);
    }
}

public static class HtmlResultExtensions
{
    /// <summary>
    /// Wraps a node in a result: <c>app.MapGet("/", () => Pages.Home().ToResult())</c>.
    /// Works from controllers too.
    /// </summary>
    public static HtmlResult ToResult(this Node node, int statusCode = StatusCodes.Status200OK) => new HtmlResult(node, statusCode);

    /// <summary>
    /// Endpoints here render the nodes they return as HTML, so handlers just return the page:
    /// <code>
    /// var pages = app.MapGroup("").RendersHtml();
    /// pages.MapGet("/", () => Pages.Home());
    /// </code>
    /// Anything that is not a node, such as <c>Results.Redirect(...)</c>, passes through unchanged.
    /// </summary>
    public static TBuilder RendersHtml<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
    {
        // Runs before ASP.NET Core builds each endpoint, which is when it asks for a JSON contract for the return type.
        builder.Add(endpoint => HtmlJson.EnsureRegistered(endpoint.ApplicationServices));

        builder.AddEndpointFilter(async (context, next) =>
        {
            var result = await next(context);
            return result is Node node ? new HtmlResult(node) : result;
        });

        builder.WithMetadata(new ProducesHtmlMetadata());
        return builder;
    }

    private sealed class ProducesHtmlMetadata : IProducesResponseTypeMetadata
    {
        public Type? Type => null;

        public int StatusCode => StatusCodes.Status200OK;

        public IEnumerable<string> ContentTypes { get; } = new[] { "text/html" };
    }
}
