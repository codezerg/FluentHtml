using System.Globalization;
using System.Text;
using static Codezerg.FluentHtml.Html;

namespace Codezerg.FluentHtml.Perf;

public record Order(int Id, string Customer, string Status, decimal Total, DateTime Placed);

// A realistic page: layout, filter links, and a table with one row per order.
public static class Pages
{
    public static List<Order> Orders(int count) =>
        Enumerable.Range(1, count)
            .Select(i => new Order(i, i % 7 == 0 ? $"Bo & Co {i}" : $"Customer {i}", i % 3 == 0 ? "paid" : "open", i * 1.25m, new DateTime(2026, 1, 1).AddDays(i % 365)))
            .ToList();

    public static Element Card(Order order) =>
        article(_class("card"), _class("paid", order.Status == "paid"),
            h2(order.Customer),
            p(_class("price"), "$" + order.Total.ToString("0.00", CultureInfo.InvariantCulture)),
            a("Details").href($"/orders/{order.Id}"));

    public static Node OrdersPage(IReadOnlyList<Order> orders, string? status) =>
        html(_lang("en"),
            head(
                meta(_charset("utf-8")),
                meta(_name("viewport"), _content("width=device-width, initial-scale=1")),
                title("Orders"),
                link(_rel("stylesheet"), _href("/app.css")),
                htmx("2.0.4")),
            body(
                header(nav(_class("filter"),
                    FilterLink("/orders", "All", status == null),
                    FilterLink("/orders?status=open", "Open", status == "open"),
                    FilterLink("/orders?status=paid", "Paid", status == "paid"))),
                main(
                    h1("Orders"),
                    table(_id("orders"),
                        thead(tr(th("#"), th("Customer"), th("Placed"), th("Total"), th(""))),
                        tbody(orders.Select(Row)))),
                footer(p("© 2026"))));

    private static Element FilterLink(string href, string text, bool current) =>
        a(_href(href), _class("current", current), _aria("current", current ? "page" : null), text);

    private static Element Row(Order o) =>
        tr(_id($"order-{o.Id}"), _class(o.Status),
            td(o.Id.ToString(CultureInfo.InvariantCulture)),
            td(o.Customer),
            td(time(_datetime(o.Placed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)), o.Placed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))),
            td(o.Total.ToString("0.00", CultureInfo.InvariantCulture)),
            td(button(_hx_post($"/orders/{o.Id}/pay"), _hx_target("closest tr"), _hx_swap("outerHTML"), _disabled(o.Status == "paid"), "Mark paid")));

    // The same page written by hand with a StringBuilder: the fastest a C# string can be built. Used as the yardstick.
    public static string OrdersPageByHand(IReadOnlyList<Order> orders, string? status)
    {
        var sb = new StringBuilder(64 * 1024);
        sb.Append("<!DOCTYPE html>\n<html lang=\"en\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width, initial-scale=1\"><title>Orders</title><link rel=\"stylesheet\" href=\"/app.css\"><script src=\"https://unpkg.com/htmx.org@2.0.4\"></script></head><body><header><nav class=\"filter\">");
        Link(sb, "/orders", "All", status == null);
        Link(sb, "/orders?status=open", "Open", status == "open");
        Link(sb, "/orders?status=paid", "Paid", status == "paid");
        sb.Append("</nav></header><main><h1>Orders</h1><table id=\"orders\"><thead><tr><th>#</th><th>Customer</th><th>Placed</th><th>Total</th><th></th></tr></thead><tbody>");
        foreach (var o in orders)
        {
            var date = o.Placed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            sb.Append("<tr id=\"order-").Append(o.Id).Append("\" class=\"").Append(o.Status).Append("\"><td>").Append(o.Id).Append("</td><td>");
            Escape(sb, o.Customer);
            sb.Append("</td><td><time datetime=\"").Append(date).Append("\">").Append(date).Append("</time></td><td>")
              .Append(o.Total.ToString("0.00", CultureInfo.InvariantCulture))
              .Append("</td><td><button hx-post=\"/orders/").Append(o.Id).Append("/pay\" hx-target=\"closest tr\" hx-swap=\"outerHTML\"")
              .Append(o.Status == "paid" ? " disabled" : "").Append(">Mark paid</button></td></tr>");
        }
        sb.Append("</tbody></table></main><footer><p>© 2026</p></footer></body></html>");
        return sb.ToString();
    }

    private static void Link(StringBuilder sb, string href, string text, bool current)
    {
        sb.Append("<a href=\"").Append(href).Append('"');
        if (current)
            sb.Append(" class=\"current\" aria-current=\"page\"");
        sb.Append('>').Append(text).Append("</a>");
    }

    private static void Escape(StringBuilder sb, string text)
    {
        foreach (var c in text)
        {
            switch (c)
            {
                case '&': sb.Append("&amp;"); break;
                case '<': sb.Append("&lt;"); break;
                case '>': sb.Append("&gt;"); break;
                default: sb.Append(c); break;
            }
        }
    }
}
