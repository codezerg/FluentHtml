#:sdk Microsoft.NET.Sdk.Web
#:package Codezerg.FluentHtml.AspNetCore@1.0.0
using Codezerg.FluentHtml;
using static Codezerg.FluentHtml.Html;

// Click to edit: a contact turns into a form, and back. The same pattern as https://htmx.org/examples/click-to-edit/
var contact = new Contact("Ada", "Lovelace", "ada@example.com");

var app = WebApplication.Create(args);
var pages = app.MapGroup("").RendersHtml();

pages.MapGet("/", () =>
    html(head(title("Click to edit"), htmx("2.0.4"), style(Css)),
        body(h1("Contact"), Show(contact))));

pages.MapGet("/contact", () => Show(contact));
pages.MapGet("/contact/edit", () => Edit(contact));
pages.MapPut("/contact", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    contact = new Contact(form["first"].ToString(), form["last"].ToString(), form["email"].ToString());
    return Show(contact);
});

app.Run();

// Both views replace themselves: hx-target="this" with hx-swap="outerHTML".
static Element Show(Contact c) =>
    div(_class("card"), _hx_target("this"), _hx_swap("outerHTML"),
        p(strong("Name: "), $"{c.First} {c.Last}"),
        p(strong("Email: "), c.Email),
        button(_hx_get("/contact/edit"), "Edit"));

static Element Edit(Contact c) =>
    form(_class("card"), _hx_put("/contact"), _hx_target("this"), _hx_swap("outerHTML"),
        Field("First name", "first", c.First),
        Field("Last name", "last", c.Last),
        Field("Email", "email", c.Email, type: "email"),
        button("Save"),
        button(_type("button"), _hx_get("/contact"), "Cancel"));

static Element Field(string caption, string name, string value, string type = "text") =>
    label(caption, input(_type(type), _name(name), _value(value), _required()));

record Contact(string First, string Last, string Email);

partial class Program
{
    const string Css = """
        body { font: 16px/1.5 system-ui, sans-serif; max-width: 30rem; margin: 3rem auto; padding: 0 1rem; }
        .card { border: 1px solid #ddd; border-radius: .5rem; padding: 1rem; }
        label { display: block; margin-bottom: .75rem; }
        input { display: block; font: inherit; width: 100%; padding: .4rem; box-sizing: border-box; }
        button { font: inherit; padding: .4rem .8rem; margin-right: .5rem; }
        """;
}
