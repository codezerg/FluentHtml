using Microsoft.AspNetCore.Http;

namespace Codezerg.FluentHtml;

/// <summary>
/// Read the headers htmx sends with a request.
/// A common use: return just the fragment when <c>Request.IsHtmx()</c>, the full page otherwise.
/// </summary>
public static class HtmxRequestExtensions
{
    /// <summary>True when htmx made the request (HX-Request).</summary>
    public static bool IsHtmx(this HttpRequest request) => IsTrue(request, "HX-Request");

    /// <summary>True when the request came from an element with hx-boost (HX-Boosted). A boosted request wants the full page.</summary>
    public static bool IsBoosted(this HttpRequest request) => IsTrue(request, "HX-Boosted");

    /// <summary>True when htmx is restoring a page that was not in its history cache (HX-History-Restore-Request). It wants the full page.</summary>
    public static bool IsHistoryRestore(this HttpRequest request) => IsTrue(request, "HX-History-Restore-Request");

    /// <summary>The URL of the page the request came from (HX-Current-URL).</summary>
    public static string? HtmxCurrentUrl(this HttpRequest request) => Header(request, "HX-Current-URL");

    /// <summary>The id of the element the response will go into (HX-Target).</summary>
    public static string? HtmxTarget(this HttpRequest request) => Header(request, "HX-Target");

    /// <summary>The id of the element that started the request (HX-Trigger).</summary>
    public static string? HtmxTrigger(this HttpRequest request) => Header(request, "HX-Trigger");

    /// <summary>The name of the element that started the request (HX-Trigger-Name).</summary>
    public static string? HtmxTriggerName(this HttpRequest request) => Header(request, "HX-Trigger-Name");

    /// <summary>What the user typed into an hx-prompt (HX-Prompt).</summary>
    public static string? HtmxPrompt(this HttpRequest request) => Header(request, "HX-Prompt");

    private static string? Header(HttpRequest request, string name)
    {
        var value = request.Headers[name].ToString();
        return value.Length == 0 ? null : value;
    }

    private static bool IsTrue(HttpRequest request, string name) =>
        string.Equals(request.Headers[name].ToString(), "true", StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Tell htmx what to do next through response headers. Each returns the response, so calls chain:
/// <c>Response.HxTrigger("cart-changed").HxReswap("none")</c>.
/// </summary>
public static class HtmxResponseExtensions
{
    /// <summary>Sends the browser to a URL with a full page load (HX-Redirect).</summary>
    public static HttpResponse HxRedirect(this HttpResponse response, string url) => Set(response, "HX-Redirect", url);

    /// <summary>Goes to a URL without a full page load, like a boosted link (HX-Location).</summary>
    public static HttpResponse HxLocation(this HttpResponse response, string url) => Set(response, "HX-Location", url);

    /// <summary>Reloads the whole page (HX-Refresh).</summary>
    public static HttpResponse HxRefresh(this HttpResponse response) => Set(response, "HX-Refresh", "true");

    /// <summary>Pushes a URL into the browser history (HX-Push-Url).</summary>
    public static HttpResponse HxPushUrl(this HttpResponse response, string url) => Set(response, "HX-Push-Url", url);

    /// <summary>Replaces the current URL in the browser history (HX-Replace-Url).</summary>
    public static HttpResponse HxReplaceUrl(this HttpResponse response, string url) => Set(response, "HX-Replace-Url", url);

    /// <summary>Puts the response somewhere else: a CSS selector (HX-Retarget).</summary>
    public static HttpResponse HxRetarget(this HttpResponse response, string selector) => Set(response, "HX-Retarget", selector);

    /// <summary>Swaps the response in another way (HX-Reswap).</summary>
    public static HttpResponse HxReswap(this HttpResponse response, string swap) => Set(response, "HX-Reswap", swap);

    /// <summary>Swaps the response in another way (HX-Reswap).</summary>
    public static HttpResponse HxReswap(this HttpResponse response, HxSwap swap) => Set(response, "HX-Reswap", swap.ToString());

    /// <summary>Uses only part of the response: a CSS selector (HX-Reselect).</summary>
    public static HttpResponse HxReselect(this HttpResponse response, string selector) => Set(response, "HX-Reselect", selector);

    /// <summary>Fires an event in the browser as soon as the response arrives (HX-Trigger). Several events: "a, b". With data: JSON.</summary>
    public static HttpResponse HxTrigger(this HttpResponse response, string events) => Set(response, "HX-Trigger", events);

    /// <summary>Fires an event after the swap (HX-Trigger-After-Swap).</summary>
    public static HttpResponse HxTriggerAfterSwap(this HttpResponse response, string events) => Set(response, "HX-Trigger-After-Swap", events);

    /// <summary>Fires an event after the settle step (HX-Trigger-After-Settle).</summary>
    public static HttpResponse HxTriggerAfterSettle(this HttpResponse response, string events) => Set(response, "HX-Trigger-After-Settle", events);

    private static HttpResponse Set(HttpResponse response, string name, string value)
    {
        response.Headers[name] = value;
        return response;
    }
}
