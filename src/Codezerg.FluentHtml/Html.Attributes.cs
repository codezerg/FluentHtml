// Generated once from a list of HTML attributes; edit by hand from now on.
namespace Codezerg.FluentHtml;

// Attributes you pass up front in the children list: div(_class("card"), h2("Title")).
// Rule: an attribute is its HTML name with _ in front. A null value, or false for a flag, leaves the attribute out.
public static partial class Html
{
    // Global
    public static HtmlAttribute _id(string value) => Attr("id", value);
    public static HtmlAttribute _style(string value) => Attr("style", value);
    public static HtmlAttribute _title(string value) => Attr("title", value);
    public static HtmlAttribute _lang(string value) => Attr("lang", value);
    public static HtmlAttribute _dir(string value) => Attr("dir", value);
    public static HtmlAttribute _role(string value) => Attr("role", value);
    public static HtmlAttribute _tabindex(string value) => Attr("tabindex", value);
    public static HtmlAttribute _tabindex(int value) => Attr("tabindex", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _hidden(bool on = true) => Flag("hidden", on);
    public static HtmlAttribute _inert(bool on = true) => Flag("inert", on);
    public static HtmlAttribute _autofocus(bool on = true) => Flag("autofocus", on);
    public static HtmlAttribute _accesskey(string value) => Attr("accesskey", value);
    public static HtmlAttribute _translate(string value) => Attr("translate", value);
    public static HtmlAttribute _contenteditable(bool value = true) => Attr("contenteditable", value ? "true" : "false");
    public static HtmlAttribute _draggable(bool value = true) => Attr("draggable", value ? "true" : "false");
    public static HtmlAttribute _spellcheck(bool value = true) => Attr("spellcheck", value ? "true" : "false");
    public static HtmlAttribute _popover(string value) => Attr("popover", value);
    public static HtmlAttribute _popovertarget(string value) => Attr("popovertarget", value);
    public static HtmlAttribute _popovertargetaction(string value) => Attr("popovertargetaction", value);
    public static HtmlAttribute _inputmode(string value) => Attr("inputmode", value);
    public static HtmlAttribute _enterkeyhint(string value) => Attr("enterkeyhint", value);
    public static HtmlAttribute _nonce(string value) => Attr("nonce", value);
    public static HtmlAttribute _slot(string value) => Attr("slot", value);
    public static HtmlAttribute _itemprop(string value) => Attr("itemprop", value);
    public static HtmlAttribute _itemscope(bool on = true) => Flag("itemscope", on);
    public static HtmlAttribute _itemtype(string value) => Attr("itemtype", value);

    // Links
    public static HtmlAttribute _href(string value) => Attr("href", value);
    public static HtmlAttribute _target(string value) => Attr("target", value);
    public static HtmlAttribute _rel(string value) => Attr("rel", value);
    public static HtmlAttribute _download(string value) => Attr("download", value);
    public static HtmlAttribute _hreflang(string value) => Attr("hreflang", value);
    public static HtmlAttribute _referrerpolicy(string value) => Attr("referrerpolicy", value);
    public static HtmlAttribute _ping(string value) => Attr("ping", value);
    public static HtmlAttribute _media(string value) => Attr("media", value);
    public static HtmlAttribute _integrity(string value) => Attr("integrity", value);
    public static HtmlAttribute _crossorigin(string value) => Attr("crossorigin", value);
    public static HtmlAttribute _as(string value) => Attr("as", value);
    public static HtmlAttribute _sizes(string value) => Attr("sizes", value);

    // Media
    public static HtmlAttribute _src(string value) => Attr("src", value);
    public static HtmlAttribute _srcset(string value) => Attr("srcset", value);
    public static HtmlAttribute _alt(string value) => Attr("alt", value);
    public static HtmlAttribute _width(string value) => Attr("width", value);
    public static HtmlAttribute _width(int value) => Attr("width", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _height(string value) => Attr("height", value);
    public static HtmlAttribute _height(int value) => Attr("height", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _loading(string value) => Attr("loading", value);
    public static HtmlAttribute _decoding(string value) => Attr("decoding", value);
    public static HtmlAttribute _poster(string value) => Attr("poster", value);
    public static HtmlAttribute _preload(string value) => Attr("preload", value);
    public static HtmlAttribute _controls(bool on = true) => Flag("controls", on);
    public static HtmlAttribute _autoplay(bool on = true) => Flag("autoplay", on);
    public static HtmlAttribute _loop(bool on = true) => Flag("loop", on);
    public static HtmlAttribute _muted(bool on = true) => Flag("muted", on);
    public static HtmlAttribute _playsinline(bool on = true) => Flag("playsinline", on);
    public static HtmlAttribute _kind(string value) => Attr("kind", value);
    public static HtmlAttribute _srclang(string value) => Attr("srclang", value);
    public static HtmlAttribute _label(string value) => Attr("label", value);
    public static HtmlAttribute _default(bool on = true) => Flag("default", on);
    public static HtmlAttribute _usemap(string value) => Attr("usemap", value);
    public static HtmlAttribute _ismap(bool on = true) => Flag("ismap", on);
    public static HtmlAttribute _allow(string value) => Attr("allow", value);
    public static HtmlAttribute _allowfullscreen(bool on = true) => Flag("allowfullscreen", on);
    public static HtmlAttribute _sandbox(string value) => Attr("sandbox", value);
    public static HtmlAttribute _srcdoc(string value) => Attr("srcdoc", value);

    // Forms
    public static HtmlAttribute _action(string value) => Attr("action", value);
    public static HtmlAttribute _method(string value) => Attr("method", value);
    public static HtmlAttribute _enctype(string value) => Attr("enctype", value);
    public static HtmlAttribute _novalidate(bool on = true) => Flag("novalidate", on);
    public static HtmlAttribute _accept(string value) => Attr("accept", value);
    public static HtmlAttribute _acceptcharset(string value) => Attr("accept-charset", value);
    public static HtmlAttribute _name(string value) => Attr("name", value);
    public static HtmlAttribute _value(string value) => Attr("value", value);
    public static HtmlAttribute _type(string value) => Attr("type", value);
    public static HtmlAttribute _placeholder(string value) => Attr("placeholder", value);
    public static HtmlAttribute _for(string value) => Attr("for", value);
    public static HtmlAttribute _form(string value) => Attr("form", value);
    public static HtmlAttribute _required(bool on = true) => Flag("required", on);
    public static HtmlAttribute _disabled(bool on = true) => Flag("disabled", on);
    public static HtmlAttribute _readonly(bool on = true) => Flag("readonly", on);
    public static HtmlAttribute _checked(bool on = true) => Flag("checked", on);
    public static HtmlAttribute _selected(bool on = true) => Flag("selected", on);
    public static HtmlAttribute _multiple(bool on = true) => Flag("multiple", on);
    public static HtmlAttribute _min(string value) => Attr("min", value);
    public static HtmlAttribute _max(string value) => Attr("max", value);
    public static HtmlAttribute _step(string value) => Attr("step", value);
    public static HtmlAttribute _pattern(string value) => Attr("pattern", value);
    public static HtmlAttribute _minlength(string value) => Attr("minlength", value);
    public static HtmlAttribute _minlength(int value) => Attr("minlength", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _maxlength(string value) => Attr("maxlength", value);
    public static HtmlAttribute _maxlength(int value) => Attr("maxlength", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _size(string value) => Attr("size", value);
    public static HtmlAttribute _size(int value) => Attr("size", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _rows(string value) => Attr("rows", value);
    public static HtmlAttribute _rows(int value) => Attr("rows", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _cols(string value) => Attr("cols", value);
    public static HtmlAttribute _cols(int value) => Attr("cols", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _wrap(string value) => Attr("wrap", value);
    public static HtmlAttribute _autocomplete(string value) => Attr("autocomplete", value);
    public static HtmlAttribute _list(string value) => Attr("list", value);
    public static HtmlAttribute _dirname(string value) => Attr("dirname", value);
    public static HtmlAttribute _capture(string value) => Attr("capture", value);
    public static HtmlAttribute _formaction(string value) => Attr("formaction", value);
    public static HtmlAttribute _formmethod(string value) => Attr("formmethod", value);
    public static HtmlAttribute _formenctype(string value) => Attr("formenctype", value);
    public static HtmlAttribute _formtarget(string value) => Attr("formtarget", value);
    public static HtmlAttribute _formnovalidate(bool on = true) => Flag("formnovalidate", on);
    public static HtmlAttribute _low(string value) => Attr("low", value);
    public static HtmlAttribute _high(string value) => Attr("high", value);
    public static HtmlAttribute _optimum(string value) => Attr("optimum", value);

    // Tables
    public static HtmlAttribute _colspan(string value) => Attr("colspan", value);
    public static HtmlAttribute _colspan(int value) => Attr("colspan", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _rowspan(string value) => Attr("rowspan", value);
    public static HtmlAttribute _rowspan(int value) => Attr("rowspan", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _headers(string value) => Attr("headers", value);
    public static HtmlAttribute _scope(string value) => Attr("scope", value);
    public static HtmlAttribute _span(string value) => Attr("span", value);
    public static HtmlAttribute _span(int value) => Attr("span", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _abbr(string value) => Attr("abbr", value);

    // Lists, dates and details
    public static HtmlAttribute _start(string value) => Attr("start", value);
    public static HtmlAttribute _start(int value) => Attr("start", value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    public static HtmlAttribute _reversed(bool on = true) => Flag("reversed", on);
    public static HtmlAttribute _datetime(string value) => Attr("datetime", value);
    public static HtmlAttribute _cite(string value) => Attr("cite", value);
    public static HtmlAttribute _open(bool on = true) => Flag("open", on);

    // Scripts and meta
    public static HtmlAttribute _async(bool on = true) => Flag("async", on);
    public static HtmlAttribute _defer(bool on = true) => Flag("defer", on);
    public static HtmlAttribute _nomodule(bool on = true) => Flag("nomodule", on);
    public static HtmlAttribute _charset(string value) => Attr("charset", value);
    public static HtmlAttribute _content(string value) => Attr("content", value);
    public static HtmlAttribute _httpequiv(string value) => Attr("http-equiv", value);

    // Events (inline JavaScript)
    public static HtmlAttribute _onclick(string value) => Attr("onclick", value);
    public static HtmlAttribute _onchange(string value) => Attr("onchange", value);
    public static HtmlAttribute _oninput(string value) => Attr("oninput", value);
    public static HtmlAttribute _onsubmit(string value) => Attr("onsubmit", value);
    public static HtmlAttribute _onkeydown(string value) => Attr("onkeydown", value);
    public static HtmlAttribute _onkeyup(string value) => Attr("onkeyup", value);
    public static HtmlAttribute _onfocus(string value) => Attr("onfocus", value);
    public static HtmlAttribute _onblur(string value) => Attr("onblur", value);
    public static HtmlAttribute _onload(string value) => Attr("onload", value);
}
