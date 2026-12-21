using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Codezerg.FluentHtml;

/// <summary>
/// JSON contracts for nodes. At startup, ASP.NET Core asks for a JSON contract for the return type of every endpoint,
/// even when <c>RendersHtml()</c> turns the node into HTML before anything is written. Apps without reflection-based JSON,
/// such as Native AOT apps and one-file apps run with <c>dotnet run app.cs</c>, have no contract for nodes, so their
/// endpoints fail. <c>RendersHtml()</c> adds <see cref="Resolver"/> for you.
/// A node written as JSON is its HTML, as a string.
/// </summary>
public static class HtmlJson
{
    /// <summary>
    /// Resolves a JSON contract for every node type. Add it yourself only if <c>RendersHtml()</c> asks you to:
    /// <c>builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.TypeInfoResolverChain.Insert(0, HtmlJson.Resolver));</c>
    /// </summary>
    public static IJsonTypeInfoResolver Resolver { get; } = new NodeResolver();

    internal static void EnsureRegistered(IServiceProvider services)
    {
        var options = services.GetService<IOptions<JsonOptions>>()?.Value.SerializerOptions;
        if (options == null || options.TypeInfoResolverChain.Contains(Resolver))
            return;

        if (!options.IsReadOnly)
        {
            options.TypeInfoResolverChain.Insert(0, Resolver);
            return;
        }

        if (!options.TryGetTypeInfo(typeof(Element), out _))
        {
            throw new InvalidOperationException(
                "RendersHtml() needs a JSON contract for nodes, because this app has no reflection-based JSON (Native AOT, or dotnet run app.cs), " +
                "but the app's JSON options were already in use. Add this before builder.Build(): " +
                "builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.TypeInfoResolverChain.Insert(0, HtmlJson.Resolver));");
        }
    }

    // Every node type in Codezerg.FluentHtml, listed so that no reflection is needed (Native AOT).
    internal static readonly Dictionary<Type, Func<JsonSerializerOptions, JsonTypeInfo>> KnownTypes = new()
    {
        [typeof(CommentNode)] = Create<CommentNode>,
        [typeof(Element)] = Create<Element>,
        [typeof(Group)] = Create<Group>,
        [typeof(HTMLAddressElement)] = Create<HTMLAddressElement>,
        [typeof(HTMLAnchorElement)] = Create<HTMLAnchorElement>,
        [typeof(HTMLArticleElement)] = Create<HTMLArticleElement>,
        [typeof(HTMLAsideElement)] = Create<HTMLAsideElement>,
        [typeof(HTMLAudioElement)] = Create<HTMLAudioElement>,
        [typeof(HTMLBlockQuoteElement)] = Create<HTMLBlockQuoteElement>,
        [typeof(HTMLButtonElement)] = Create<HTMLButtonElement>,
        [typeof(HTMLCodeElement)] = Create<HTMLCodeElement>,
        [typeof(HTMLDataElement)] = Create<HTMLDataElement>,
        [typeof(HTMLDelElement)] = Create<HTMLDelElement>,
        [typeof(HTMLDetailsElement)] = Create<HTMLDetailsElement>,
        [typeof(HTMLDialogElement)] = Create<HTMLDialogElement>,
        [typeof(HTMLDivElement)] = Create<HTMLDivElement>,
        [typeof(HTMLEmElement)] = Create<HTMLEmElement>,
        [typeof(HTMLEmbedElement)] = Create<HTMLEmbedElement>,
        [typeof(HTMLFieldSetElement)] = Create<HTMLFieldSetElement>,
        [typeof(HTMLFigCaptionElement)] = Create<HTMLFigCaptionElement>,
        [typeof(HTMLFigureElement)] = Create<HTMLFigureElement>,
        [typeof(HTMLFooterElement)] = Create<HTMLFooterElement>,
        [typeof(HTMLFormElement)] = Create<HTMLFormElement>,
        [typeof(HTMLHeaderElement)] = Create<HTMLHeaderElement>,
        [typeof(HTMLHeadingElement)] = Create<HTMLHeadingElement>,
        [typeof(HTMLHtmlElement)] = Create<HTMLHtmlElement>,
        [typeof(HTMLIFrameElement)] = Create<HTMLIFrameElement>,
        [typeof(HTMLImageElement)] = Create<HTMLImageElement>,
        [typeof(HTMLInputElement)] = Create<HTMLInputElement>,
        [typeof(HTMLInsElement)] = Create<HTMLInsElement>,
        [typeof(HTMLKbdElement)] = Create<HTMLKbdElement>,
        [typeof(HTMLLabelElement)] = Create<HTMLLabelElement>,
        [typeof(HTMLLegendElement)] = Create<HTMLLegendElement>,
        [typeof(HTMLLinkElement)] = Create<HTMLLinkElement>,
        [typeof(HTMLMarkElement)] = Create<HTMLMarkElement>,
        [typeof(HTMLMetaElement)] = Create<HTMLMetaElement>,
        [typeof(HTMLMeterElement)] = Create<HTMLMeterElement>,
        [typeof(HTMLNavElement)] = Create<HTMLNavElement>,
        [typeof(HTMLObjectElement)] = Create<HTMLObjectElement>,
        [typeof(HTMLOptGroupElement)] = Create<HTMLOptGroupElement>,
        [typeof(HTMLOptionElement)] = Create<HTMLOptionElement>,
        [typeof(HTMLParagraphElement)] = Create<HTMLParagraphElement>,
        [typeof(HTMLParamElement)] = Create<HTMLParamElement>,
        [typeof(HTMLPreElement)] = Create<HTMLPreElement>,
        [typeof(HTMLProgressElement)] = Create<HTMLProgressElement>,
        [typeof(HTMLSampElement)] = Create<HTMLSampElement>,
        [typeof(HTMLScriptElement)] = Create<HTMLScriptElement>,
        [typeof(HTMLSectionElement)] = Create<HTMLSectionElement>,
        [typeof(HTMLSelectElement)] = Create<HTMLSelectElement>,
        [typeof(HTMLSmallElement)] = Create<HTMLSmallElement>,
        [typeof(HTMLSourceElement)] = Create<HTMLSourceElement>,
        [typeof(HTMLSpanElement)] = Create<HTMLSpanElement>,
        [typeof(HTMLStrongElement)] = Create<HTMLStrongElement>,
        [typeof(HTMLSubElement)] = Create<HTMLSubElement>,
        [typeof(HTMLSupElement)] = Create<HTMLSupElement>,
        [typeof(HTMLTableCaptionElement)] = Create<HTMLTableCaptionElement>,
        [typeof(HTMLTableCellElement)] = Create<HTMLTableCellElement>,
        [typeof(HTMLTableColElement)] = Create<HTMLTableColElement>,
        [typeof(HTMLTableColGroupElement)] = Create<HTMLTableColGroupElement>,
        [typeof(HTMLTableElement)] = Create<HTMLTableElement>,
        [typeof(HTMLTableRowElement)] = Create<HTMLTableRowElement>,
        [typeof(HTMLTableSectionElement)] = Create<HTMLTableSectionElement>,
        [typeof(HTMLTextAreaElement)] = Create<HTMLTextAreaElement>,
        [typeof(HTMLTimeElement)] = Create<HTMLTimeElement>,
        [typeof(HTMLTrackElement)] = Create<HTMLTrackElement>,
        [typeof(HTMLVarElement)] = Create<HTMLVarElement>,
        [typeof(HTMLVideoElement)] = Create<HTMLVideoElement>,
        [typeof(HtmlAttribute)] = Create<HtmlAttribute>,
        [typeof(Node)] = Create<Node>,
        [typeof(RawNode)] = Create<RawNode>,
        [typeof(TextNode)] = Create<TextNode>,
    };

    private static JsonTypeInfo Create<T>(JsonSerializerOptions options) where T : Node =>
        JsonMetadataServices.CreateValueInfo<T>(options, new NodeConverter<T>());

    private sealed class NodeResolver : IJsonTypeInfoResolver
    {
        public JsonTypeInfo? GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (!typeof(Node).IsAssignableFrom(type))
                return null;
            if (KnownTypes.TryGetValue(type, out var create))
                return create(options);

            // A node type of the app's own, such as a class derived from Element.
            return RuntimeFeature.IsDynamicCodeSupported ? CreateByReflection(type, options) : null;
        }

        [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Called only when dynamic code is supported.")]
        private static JsonTypeInfo CreateByReflection(Type type, JsonSerializerOptions options) =>
            (JsonTypeInfo)typeof(HtmlJson).GetMethod(nameof(Create), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(type)
                .Invoke(null, new object[] { options })!;
    }

    private sealed class NodeConverter<T> : JsonConverter<T> where T : Node
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            throw new NotSupportedException("A node can be written as JSON, as its HTML, but not read from JSON.");

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value.Render());
    }
}
