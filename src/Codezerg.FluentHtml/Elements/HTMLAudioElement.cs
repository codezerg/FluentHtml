using System;
using System.Collections.Generic;
using System.Text;

namespace Codezerg.FluentHtml;

public class HTMLAudioElement : Element
{
    public HTMLAudioElement() : base("audio")
    {
    }
}

public static class HTMLAudioElementExtensions
{
    public static HTMLAudioElement src(this HTMLAudioElement element, string value) => element.attr("src", value);
    public static HTMLAudioElement controls(this HTMLAudioElement element, bool value = true) => element.attr("controls", value);
    public static HTMLAudioElement autoplay(this HTMLAudioElement element, bool value = true) => element.attr("autoplay", value);
    public static HTMLAudioElement loop(this HTMLAudioElement element, bool value = true) => element.attr("loop", value);
    public static HTMLAudioElement muted(this HTMLAudioElement element, bool value = true) => element.attr("muted", value);
    public static HTMLAudioElement preload(this HTMLAudioElement element, string value) => element.attr("preload", value);
    public static HTMLAudioElement crossorigin(this HTMLAudioElement element, string value) => element.attr("crossorigin", value);
}