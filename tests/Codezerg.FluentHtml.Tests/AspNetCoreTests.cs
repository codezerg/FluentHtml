using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization.Metadata;
using Xunit;
using static Codezerg.FluentHtml.Html;

namespace Codezerg.FluentHtml.Tests;

public class AspNetCoreTests
{
    private static Node Page(HttpRequest request, params Node[] content) =>
        request.IsHtmx() ? group(content) : html(body(content));

    private static async Task<WebApplication> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        var app = builder.Build();

        var pages = app.MapGroup("").RendersHtml();
        pages.MapGet("/", () => html(body(h1("Hi"))));
        pages.MapGet("/list", (HttpRequest request) => Page(request, p("Fruit")));
        pages.MapGet("/old", () => Results.Redirect("/"));
        app.MapGet("/result", () => p("x").ToResult(StatusCodes.Status404NotFound));

        await app.StartAsync();
        return app;
    }

    [Fact]
    public async Task A_handler_returns_a_page()
    {
        await using var app = await StartAsync();
        var response = await app.GetTestClient().GetAsync("/");

        Assert.Equal("text/html; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        Assert.Equal("<!DOCTYPE html>\n<html><body><h1>Hi</h1></body></html>", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Htmx_requests_get_the_fragment()
    {
        await using var app = await StartAsync();
        var client = app.GetTestClient();

        var full = await client.GetStringAsync("/list");
        var request = new HttpRequestMessage(HttpMethod.Get, "/list");
        request.Headers.Add("HX-Request", "true");
        var fragment = await (await client.SendAsync(request)).Content.ReadAsStringAsync();

        Assert.Equal("<!DOCTYPE html>\n<html><body><p>Fruit</p></body></html>", full);
        Assert.Equal("<p>Fruit</p>", fragment);
    }

    [Fact]
    public async Task Other_results_pass_through()
    {
        await using var app = await StartAsync();
        var response = await app.GetTestClient().GetAsync("/old");

        Assert.Equal(System.Net.HttpStatusCode.Redirect, response.StatusCode);
    }

    [Fact]
    public async Task ToResult_sets_the_status_code()
    {
        await using var app = await StartAsync();
        var response = await app.GetTestClient().GetAsync("/result");

        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("<p>x</p>", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public void Htmx_request_headers()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers["HX-Request"] = "true";
        context.Request.Headers["HX-Target"] = "cart";

        Assert.True(context.Request.IsHtmx());
        Assert.False(context.Request.IsBoosted());
        Assert.Equal("cart", context.Request.HtmxTarget());
        Assert.Null(context.Request.HtmxTrigger());
    }

    [Fact]
    public void Htmx_response_headers_chain()
    {
        var context = new DefaultHttpContext();
        context.Response.HxTrigger("cart-changed").HxReswap(HxSwap.outerHTML).HxPushUrl("/cart");

        Assert.Equal("cart-changed", context.Response.Headers["HX-Trigger"].ToString());
        Assert.Equal("outerHTML", context.Response.Headers["HX-Reswap"].ToString());
        Assert.Equal("/cart", context.Response.Headers["HX-Push-Url"].ToString());
    }
    // Native AOT apps, and one-file apps run with `dotnet run app.cs`, have no reflection-based JSON.
    // An empty resolver chain is the same situation.
    [Fact]
    public async Task Pages_work_without_reflection_based_json()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.TypeInfoResolver = JsonTypeInfoResolver.Combine());
        await using var app = builder.Build();

        app.MapGroup("").RendersHtml().MapGet("/", () => p("Hi"));
        app.MapGet("/one", () => div("One")).RendersHtml();
        await app.StartAsync();
        var client = app.GetTestClient();

        Assert.Equal("<p>Hi</p>", await client.GetStringAsync("/"));
        Assert.Equal("<div>One</div>", await client.GetStringAsync("/one"));
    }

    [Fact]
    public void Every_node_type_has_a_json_contract_without_reflection()
    {
        var nodeTypes = typeof(Node).Assembly.GetExportedTypes().Where(t => typeof(Node).IsAssignableFrom(t));

        Assert.All(nodeTypes, t => Assert.True(HtmlJson.KnownTypes.ContainsKey(t), $"{t.Name} is missing from HtmlJson.KnownTypes"));
    }

    [Fact]
    public void A_node_written_as_json_is_its_html()
    {
        var options = new System.Text.Json.JsonSerializerOptions { TypeInfoResolver = HtmlJson.Resolver };

        Assert.Equal("\"\\u003Cp\\u003EA \\u0026amp; B\\u003C/p\\u003E\"", System.Text.Json.JsonSerializer.Serialize(p("A & B"), options));
    }
}
