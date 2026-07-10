using System.Net.Http;
using System.Text;
// See https://aka.ms/new-console-template for more information
HttpClient client = new HttpClient();
client.DefaultRequestHeaders.Add("User-Agent",
    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
try
{
    string url = "https://en.wikipedia.org/wiki/Software_engineering";
    var response= await client.GetAsync(url);

    if(response.IsSuccessStatusCode)
    {
        var html = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Recived HTML! it's length is :{html.Length}");
        //we add the html doc here in a structured manner
        var doc = new HtmlAgilityPack.HtmlDocument();   
        doc.LoadHtml(html);
        //we choose var here bcs title node could be empty
        var titleNode = doc.DocumentNode.SelectSingleNode("//h1[@id='firstHeading']");
        string title = titleNode?.InnerText.Trim()??"No title found";

        var contentDiv = doc.DocumentNode.SelectSingleNode("//div[@id='mw-content-text']");
        var paragraphNodes = contentDiv?.SelectNodes(".//p");

        var bodyText = new StringBuilder();
        if(paragraphNodes != null)
        {
            foreach( var paragraphNode in paragraphNodes )
            {
                bodyText.Append(paragraphNode.InnerText);
            }
        }
        //for links
        var linkNodes = contentDiv?.SelectNodes(".//a[@href]");
        List<string> links = new List<string>();
        List<string> fullLinks = new List<string>();
        if(linkNodes != null)
        {
            foreach(var linkNode in linkNodes )
            {
                string href = linkNode.GetAttributeValue("href", "");
                if(href.StartsWith("/wiki/") && !href.Contains(":"))
                {
                    string temp = $"https://en.wikipedia.org{href}";
                    fullLinks.Add(href);
                }               
            }
        }

        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Content: {bodyText.ToString().Substring(0, 50)}");
        Console.WriteLine($"Total Links = {links.Count}");



    }
    else
    {
        Console.WriteLine("Error retrieving html");
    }

}
catch(Exception ex)
{
    Console.WriteLine($"Error!{ex.Message}");
}