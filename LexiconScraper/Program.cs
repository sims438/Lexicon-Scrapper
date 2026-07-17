using LexiconScraper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using HtmlAgilityPack;
using LexiconScraper.Entities;

var builder = Host.CreateApplicationBuilder(args); 
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    HttpClient client = new HttpClient();
    client.DefaultRequestHeaders.Add("User-Agent",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

    try
    {
        string url = "https://en.wikipedia.org/wiki/Software_engineering";
        var response = await client.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var html = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Received HTML! Length: {html.Length}");

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var titleNode = doc.DocumentNode.SelectSingleNode("//h1[@id='firstHeading']");
            string title = titleNode?.InnerText.Trim() ?? "No title found";

            var contentDiv = doc.DocumentNode.SelectSingleNode("//div[@id='mw-content-text']");
            var paragraphNodes = contentDiv?.SelectNodes(".//p");
            var bodyText = new StringBuilder();
            List<string> fullLinks = new List<string>();

            if (paragraphNodes != null)
            {
                foreach (var p in paragraphNodes)
                {
                    bodyText.Append(p.InnerText);
                }
            }
            

            var linkNodes = contentDiv?.SelectNodes(".//a[@href]");

            if (linkNodes != null)
            {
                foreach (var linkNode in linkNodes)
                {
                    string href = linkNode.GetAttributeValue("href", "");
                    if (href.StartsWith("//"))
                    {
                        href = "https:" + href;
                    }
                    else if (href.StartsWith("/wiki/"))
                    {
                        href = "https://en.wikipedia.org" + href;
                    }
                    fullLinks.Add(href);
                }
            }
            var page = new Page
            {
                Title = title,
                Url = url,
                BodyText = bodyText.ToString(),
                CrawledAt = DateTime.UtcNow,
                Links = new List<PageLink>()
            };
            foreach (var link in fullLinks)
            {
                page.Links.Add(new PageLink { TargetUrl=link});
            }
            dbContext.Pages.Add(page);
            await dbContext.SaveChangesAsync();
            Console.WriteLine($"Saved in Db!");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Content: {bodyText.ToString().Substring(0, Math.Min(50, bodyText.Length))}");
            Console.WriteLine($"Total Links: {fullLinks.Count}");
        }
        else
        {
            Console.WriteLine($"Error: {response.StatusCode}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}