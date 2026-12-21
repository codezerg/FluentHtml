// htmx attributes, both ways: chained (.hx_post("/save")) and up front (_hx_post("/save")).
// Values are strings, as in the htmx docs. The enums are shortcuts for the plain cases.
namespace Codezerg.FluentHtml;

/// <summary>How htmx swaps the response in. Names match htmx exactly.</summary>
public enum HxSwap
{
    innerHTML,
    outerHTML,
    textContent,
    beforebegin,
    afterbegin,
    beforeend,
    afterend,
    delete,
    none,
}

/// <summary>Common events that start an htmx request. For modifiers such as delay, pass a string instead.</summary>
public enum HxTrigger
{
    click,
    change,
    submit,
    input,
    load,
    revealed,
    intersect,
    keyup,
    mouseenter,
    mouseleave,
}

/// <summary>htmx attributes you chain after an element: <c>button("Save").hx_post("/save").hx_target("#form")</c>.</summary>
public static class HtmxExtensions
{
    /// <summary>Issues a GET to the URL.</summary>
    public static T hx_get<T>(this T element, string value) where T : Element => element.attr("hx-get", value);

    /// <summary>Issues a POST to the URL.</summary>
    public static T hx_post<T>(this T element, string value) where T : Element => element.attr("hx-post", value);

    /// <summary>Issues a PUT to the URL.</summary>
    public static T hx_put<T>(this T element, string value) where T : Element => element.attr("hx-put", value);

    /// <summary>Issues a PATCH to the URL.</summary>
    public static T hx_patch<T>(this T element, string value) where T : Element => element.attr("hx-patch", value);

    /// <summary>Issues a DELETE to the URL.</summary>
    public static T hx_delete<T>(this T element, string value) where T : Element => element.attr("hx-delete", value);

    /// <summary>Where the response goes: a CSS selector, or this, closest, find, next, previous.</summary>
    public static T hx_target<T>(this T element, string value) where T : Element => element.attr("hx-target", value);

    /// <summary>How the response is swapped in, with optional modifiers: "outerHTML transition:true".</summary>
    public static T hx_swap<T>(this T element, string value) where T : Element => element.attr("hx-swap", value);
    public static T hx_swap<T>(this T element, HxSwap value) where T : Element => element.attr("hx-swap", value.ToString());

    /// <summary>What starts the request, with optional modifiers: "keyup changed delay:300ms".</summary>
    public static T hx_trigger<T>(this T element, string value) where T : Element => element.attr("hx-trigger", value);
    public static T hx_trigger<T>(this T element, HxTrigger value) where T : Element => element.attr("hx-trigger", value.ToString());

    /// <summary>Picks part of the response by CSS selector.</summary>
    public static T hx_select<T>(this T element, string value) where T : Element => element.attr("hx-select", value);

    /// <summary>Picks parts of the response to swap elsewhere by id.</summary>
    public static T hx_select_oob<T>(this T element, string value) where T : Element => element.attr("hx-select-oob", value);

    /// <summary>Marks this element in a response to be swapped in by id, wherever it is.</summary>
    public static T hx_swap_oob<T>(this T element, string value) where T : Element => element.attr("hx-swap-oob", value);

    /// <summary>Adds the values of other elements to the request.</summary>
    public static T hx_include<T>(this T element, string value) where T : Element => element.attr("hx-include", value);

    /// <summary>Adds values to the request, as JSON.</summary>
    public static T hx_vals<T>(this T element, string value) where T : Element => element.attr("hx-vals", value);

    /// <summary>Adds headers to the request, as JSON.</summary>
    public static T hx_headers<T>(this T element, string value) where T : Element => element.attr("hx-headers", value);

    /// <summary>Filters the parameters sent: *, none, not a,b or a,b.</summary>
    public static T hx_params<T>(this T element, string value) where T : Element => element.attr("hx-params", value);

    /// <summary>Asks the user to confirm first.</summary>
    public static T hx_confirm<T>(this T element, string value) where T : Element => element.attr("hx-confirm", value);

    /// <summary>Asks the user for a value, sent in the HX-Prompt header.</summary>
    public static T hx_prompt<T>(this T element, string value) where T : Element => element.attr("hx-prompt", value);

    /// <summary>Element that gets the htmx-request class while the request runs.</summary>
    public static T hx_indicator<T>(this T element, string value) where T : Element => element.attr("hx-indicator", value);

    /// <summary>Elements disabled while the request runs.</summary>
    public static T hx_disabled_elt<T>(this T element, string value) where T : Element => element.attr("hx-disabled-elt", value);

    /// <summary>How requests from several elements line up: "closest form:abort".</summary>
    public static T hx_sync<T>(this T element, string value) where T : Element => element.attr("hx-sync", value);

    /// <summary>Pushes a URL into the browser history.</summary>
    public static T hx_push_url<T>(this T element, string url) where T : Element => element.attr("hx-push-url", url);
    public static T hx_push_url<T>(this T element, bool on = true) where T : Element => element.attr("hx-push-url", on ? "true" : "false");

    /// <summary>Replaces the current URL in the browser history.</summary>
    public static T hx_replace_url<T>(this T element, string url) where T : Element => element.attr("hx-replace-url", url);
    public static T hx_replace_url<T>(this T element, bool on = true) where T : Element => element.attr("hx-replace-url", on ? "true" : "false");

    /// <summary>Turns normal links and forms inside into htmx requests.</summary>
    public static T hx_boost<T>(this T element, bool on = true) where T : Element => element.attr("hx-boost", on ? "true" : "false");

    /// <summary>Validates the form before the request.</summary>
    public static T hx_validate<T>(this T element, bool on = true) where T : Element => element.attr("hx-validate", on ? "true" : "false");

    /// <summary>false keeps this page out of the history cache.</summary>
    public static T hx_history<T>(this T element, bool on = true) where T : Element => element.attr("hx-history", on ? "true" : "false");

    /// <summary>Request encoding, such as multipart/form-data for file uploads.</summary>
    public static T hx_encoding<T>(this T element, string value) where T : Element => element.attr("hx-encoding", value);

    /// <summary>Turns on htmx extensions.</summary>
    public static T hx_ext<T>(this T element, string value) where T : Element => element.attr("hx-ext", value);

    /// <summary>Attributes children do not inherit.</summary>
    public static T hx_disinherit<T>(this T element, string value) where T : Element => element.attr("hx-disinherit", value);

    /// <summary>Request settings, as JSON: timeout, credentials, noHeaders.</summary>
    public static T hx_request<T>(this T element, string value) where T : Element => element.attr("hx-request", value);

    /// <summary>Keeps this element as it is when its parent is swapped. Needs an id.</summary>
    public static T hx_preserve<T>(this T element, bool on = true) where T : Element => element.attr("hx-preserve", on);

    /// <summary>Turns htmx off for this element and its children.</summary>
    public static T hx_disable<T>(this T element, bool on = true) where T : Element => element.attr("hx-disable", on);

    /// <summary>The element saved in the history cache.</summary>
    public static T hx_history_elt<T>(this T element, bool on = true) where T : Element => element.attr("hx-history-elt", on);

    /// <summary>Runs JavaScript on an event: <c>hx_on("click", "alert(1)")</c> gives <c>hx-on:click</c>. htmx events work as the htmx docs write them: "::after-request" or "htmx:after-request".</summary>
    public static T hx_on<T>(this T element, string eventName, string script) where T : Element => element.attr(Html.HxOnName(eventName), script);
}

/// <summary>htmx attributes you pass up front: <c>button(_hx_post("/save"), _hx_target("#form"), "Save")</c>.</summary>
public static partial class Html
{
    /// <summary>Issues a GET to the URL.</summary>
    public static HtmlAttribute _hx_get(string value) => Attr("hx-get", value);

    /// <summary>Issues a POST to the URL.</summary>
    public static HtmlAttribute _hx_post(string value) => Attr("hx-post", value);

    /// <summary>Issues a PUT to the URL.</summary>
    public static HtmlAttribute _hx_put(string value) => Attr("hx-put", value);

    /// <summary>Issues a PATCH to the URL.</summary>
    public static HtmlAttribute _hx_patch(string value) => Attr("hx-patch", value);

    /// <summary>Issues a DELETE to the URL.</summary>
    public static HtmlAttribute _hx_delete(string value) => Attr("hx-delete", value);

    /// <summary>Where the response goes: a CSS selector, or this, closest, find, next, previous.</summary>
    public static HtmlAttribute _hx_target(string value) => Attr("hx-target", value);

    /// <summary>How the response is swapped in, with optional modifiers: "outerHTML transition:true".</summary>
    public static HtmlAttribute _hx_swap(string value) => Attr("hx-swap", value);
    public static HtmlAttribute _hx_swap(HxSwap value) => Attr("hx-swap", value.ToString());

    /// <summary>What starts the request, with optional modifiers: "keyup changed delay:300ms".</summary>
    public static HtmlAttribute _hx_trigger(string value) => Attr("hx-trigger", value);
    public static HtmlAttribute _hx_trigger(HxTrigger value) => Attr("hx-trigger", value.ToString());

    /// <summary>Picks part of the response by CSS selector.</summary>
    public static HtmlAttribute _hx_select(string value) => Attr("hx-select", value);

    /// <summary>Picks parts of the response to swap elsewhere by id.</summary>
    public static HtmlAttribute _hx_select_oob(string value) => Attr("hx-select-oob", value);

    /// <summary>Marks this element in a response to be swapped in by id, wherever it is.</summary>
    public static HtmlAttribute _hx_swap_oob(string value) => Attr("hx-swap-oob", value);

    /// <summary>Adds the values of other elements to the request.</summary>
    public static HtmlAttribute _hx_include(string value) => Attr("hx-include", value);

    /// <summary>Adds values to the request, as JSON.</summary>
    public static HtmlAttribute _hx_vals(string value) => Attr("hx-vals", value);

    /// <summary>Adds headers to the request, as JSON.</summary>
    public static HtmlAttribute _hx_headers(string value) => Attr("hx-headers", value);

    /// <summary>Filters the parameters sent: *, none, not a,b or a,b.</summary>
    public static HtmlAttribute _hx_params(string value) => Attr("hx-params", value);

    /// <summary>Asks the user to confirm first.</summary>
    public static HtmlAttribute _hx_confirm(string value) => Attr("hx-confirm", value);

    /// <summary>Asks the user for a value, sent in the HX-Prompt header.</summary>
    public static HtmlAttribute _hx_prompt(string value) => Attr("hx-prompt", value);

    /// <summary>Element that gets the htmx-request class while the request runs.</summary>
    public static HtmlAttribute _hx_indicator(string value) => Attr("hx-indicator", value);

    /// <summary>Elements disabled while the request runs.</summary>
    public static HtmlAttribute _hx_disabled_elt(string value) => Attr("hx-disabled-elt", value);

    /// <summary>How requests from several elements line up: "closest form:abort".</summary>
    public static HtmlAttribute _hx_sync(string value) => Attr("hx-sync", value);

    /// <summary>Pushes a URL into the browser history.</summary>
    public static HtmlAttribute _hx_push_url(string url) => Attr("hx-push-url", url);
    public static HtmlAttribute _hx_push_url(bool on = true) => Attr("hx-push-url", on ? "true" : "false");

    /// <summary>Replaces the current URL in the browser history.</summary>
    public static HtmlAttribute _hx_replace_url(string url) => Attr("hx-replace-url", url);
    public static HtmlAttribute _hx_replace_url(bool on = true) => Attr("hx-replace-url", on ? "true" : "false");

    /// <summary>Turns normal links and forms inside into htmx requests.</summary>
    public static HtmlAttribute _hx_boost(bool on = true) => Attr("hx-boost", on ? "true" : "false");

    /// <summary>Validates the form before the request.</summary>
    public static HtmlAttribute _hx_validate(bool on = true) => Attr("hx-validate", on ? "true" : "false");

    /// <summary>false keeps this page out of the history cache.</summary>
    public static HtmlAttribute _hx_history(bool on = true) => Attr("hx-history", on ? "true" : "false");

    /// <summary>Request encoding, such as multipart/form-data for file uploads.</summary>
    public static HtmlAttribute _hx_encoding(string value) => Attr("hx-encoding", value);

    /// <summary>Turns on htmx extensions.</summary>
    public static HtmlAttribute _hx_ext(string value) => Attr("hx-ext", value);

    /// <summary>Attributes children do not inherit.</summary>
    public static HtmlAttribute _hx_disinherit(string value) => Attr("hx-disinherit", value);

    /// <summary>Request settings, as JSON: timeout, credentials, noHeaders.</summary>
    public static HtmlAttribute _hx_request(string value) => Attr("hx-request", value);

    /// <summary>Keeps this element as it is when its parent is swapped. Needs an id.</summary>
    public static HtmlAttribute _hx_preserve(bool on = true) => Flag("hx-preserve", on);

    /// <summary>Turns htmx off for this element and its children.</summary>
    public static HtmlAttribute _hx_disable(bool on = true) => Flag("hx-disable", on);

    /// <summary>The element saved in the history cache.</summary>
    public static HtmlAttribute _hx_history_elt(bool on = true) => Flag("hx-history-elt", on);

    /// <summary>Runs JavaScript on an event: <c>_hx_on("click", "alert(1)")</c> gives <c>hx-on:click</c>. htmx events work as the htmx docs write them: "::after-request" or "htmx:after-request".</summary>
    public static HtmlAttribute _hx_on(string eventName, string script) => Attr(HxOnName(eventName), script);

    // "click" -> hx-on:click, "::after-request" or ":after-request" -> hx-on::after-request.
    internal static string HxOnName(string eventName) =>
        "hx-on:" + (eventName != null && eventName.StartsWith("::", System.StringComparison.Ordinal) ? eventName.Substring(1) : eventName);
}
